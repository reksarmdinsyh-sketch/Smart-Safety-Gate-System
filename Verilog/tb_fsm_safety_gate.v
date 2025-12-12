`timescale 1ns / 1ps

module tb_fsm_safety_gate();

    // Input (reg) - sinyal yang kita mainkan
    reg clk;
    reg rst;
    reg T0;
    reg T1;
    reg T2;

    // Output (wire) - sinyal yang kita pantau
    wire GateLock;
    wire RelayShutdown;
    wire Alarm;
    wire IndicatorLight;
    wire CoolingFan;
    wire ServoGate;
    wire [1:0] current_state;

    // Menghubungkan Testbench dengan Modul Utama (UUT)
    fsm_safety_gate uut (
        .clk(clk), 
        .rst(rst), 
        .T0(T0), 
        .T1(T1), 
        .T2(T2), 
        .GateLock(GateLock), 
        .RelayShutdown(RelayShutdown), 
        .Alarm(Alarm), 
        .IndicatorLight(IndicatorLight), 
        .CoolingFan(CoolingFan), 
        .ServoGate(ServoGate),
        .current_state(current_state)
    );

    // Membuat Clock (berdenyut setiap 10ns)
    initial begin
        clk = 0;
        forever #5 clk = ~clk; 
    end

    // Skenario Pengujian (Cerita Simulasi)
    initial begin
        // 1. Kondisi Awal: Reset ditekan
        rst = 1; T0 = 0; T1 = 0; T2 = 0;
        #10; // Tunggu 10ns
        rst = 0; // Lepas reset
        #10;

        // 2. Simulasi: Orang mendekat (Sensor T1 Aktif) -> Harusnya masuk WARNING
        T1 = 1; 
        #20;
        
        // 3. Simulasi: Orang pergi, Aman (Sensor T0 Aktif) -> Harusnya kembali NORMAL
        T1 = 0; T0 = 1;
        #20;

        // 4. Simulasi: Bahaya Fatal (Sensor T2 Aktif - Gas/VLC putus) -> Harusnya FATAL/SHUTDOWN
        T0 = 0; T2 = 1;
        #20;

        // 5. Simulasi: Coba kembali normal saat Fatal (T2 mati, T0 nyala)
        // Harusnya TIDAK BISA (tetap terkunci di FATAL)
        T2 = 0; T0 = 1; 
        #20;

        // Selesai
        $stop;
    end

endmodule