module fsm_safety_gate (
    input clk,          // Clock sistem
    input rst,          // Reset (Active High)
    input T0,           // Input Trigger AMAN (Normal)
    input T1,           // Input Trigger WARNING (PIR/Ultrasonic)
    input T2,           // Input Trigger FATAL (Gas/VLC Loss)
    
    // Output ke Aktuator (1 = Aktif, 0 = Mati)
    output reg GateLock,
    output reg RelayShutdown,
    output reg Alarm,
    output reg IndicatorLight, // 0=Hijau, 1=Merah/Kuning
    output reg CoolingFan,
    output reg ServoGate,      // 0=Open, 1=Close
    
    // Output State (untuk debugging di waveform)
    output reg [1:0] current_state
);

    // Definisi State (S0 - S3)
    parameter S0_NORMAL   = 2'b00;
    parameter S1_WARNING  = 2'b01;
    parameter S2_CRITICAL = 2'b10;
    parameter S3_FATAL    = 2'b11;

    reg [1:0] next_state;

    // 1. Logika Transisi State (Sequential Logic)
    always @(posedge clk or posedge rst) begin
        if (rst) 
            current_state <= S0_NORMAL;
        else 
            current_state <= next_state;
    end

    // 2. Logika Next State (Combinational Logic)
    always @(*) begin
        case (current_state)
            S0_NORMAL: begin
                if (T2) next_state = S3_FATAL;
                else if (T1) next_state = S1_WARNING;
                else next_state = S0_NORMAL;
            end

            S1_WARNING: begin
                if (T2) next_state = S3_FATAL;
                else if (T0) next_state = S0_NORMAL; // Kembali normal jika aman
                else next_state = S1_WARNING;
            end

            S2_CRITICAL: begin
                if (T2) next_state = S3_FATAL;
                else if (T0) next_state = S0_NORMAL;
                else next_state = S2_CRITICAL;
            end

            S3_FATAL: begin
                next_state = S3_FATAL; // TERKUNCI (LOCKED)
            end
            
            default: next_state = S0_NORMAL;
        endcase
    end

    // 3. Logika Output Aktuator (Moore Machine)
    always @(*) begin
        // Reset semua output dulu
        GateLock = 0; RelayShutdown = 0; Alarm = 0; 
        IndicatorLight = 0; CoolingFan = 0; ServoGate = 0;

        case (current_state)
            S0_NORMAL: begin
                // Semua aman, Gate OPEN
                IndicatorLight = 0; // Hijau
                ServoGate = 0;      // OPEN
            end

            S1_WARNING: begin
                // Peringatan ringan
                GateLock = 1;
                Alarm = 1;
                IndicatorLight = 1; // Kuning/Merah
                ServoGate = 1;      // CLOSE
            end

            S2_CRITICAL: begin
                // Peringatan berat (Suhu/Getaran)
                GateLock = 1;
                Alarm = 1;
                IndicatorLight = 1;
                CoolingFan = 1;     // Fan Nyala
                ServoGate = 1;
            end

            S3_FATAL: begin
                // Bahaya Fatal (VLC Loss / Gas) -> SHUTDOWN
                GateLock = 1;
                RelayShutdown = 1;  // MESIN MATI
                Alarm = 1;
                IndicatorLight = 1;
                CoolingFan = 1;
                ServoGate = 1;
            end
        endcase
    end

endmodule