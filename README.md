# Smart Safety Gate and Machine Shutdown System using Multi-Sensor & VLC

Repository ini berisi implementasi desain digital **Sistem Keamanan Pintu Cerdas (Smart Safety Gate)** dan **Shutdown Mesin Otomatis** untuk otomatisasi manufaktur. Sistem ini dirancang untuk menangani kondisi bahaya di lingkungan industri menggunakan logika *Finite State Machine* (FSM) yang merespons input dari *Multi-Sensor* dan komunikasi cahaya tampak (*Visible Light Communication* / VLC).

Proyek ini mencakup dua implementasi utama:

1.  **Hardware Description Language (HDL):** Menggunakan **Verilog** untuk mensimulasikan logika FSM pada level *hardware* (FPGA) yang deterministik dan *real-time*.
2.  **Human-Machine Interface (HMI):** Menggunakan **C# (.NET WinForms)** untuk simulasi visual, monitoring status sensor (SCADA level), dan kontrol aktuator secara visual.

## Fitur Utama
Sistem ini mengintegrasikan logika keamanan berdasarkan prioritas bahaya:

* **Logika FSM 4-State:** Mengelola transisi status antara **NORMAL**, **WARNING**, **CRITICAL**, dan **FATAL (SHUTDOWN)** untuk respons yang presisi.
* **Multi-Sensor Input:**
    * *VLC Receiver* (Deteksi interupsi cahaya/barrier).
    * *PIR Sensor* (Deteksi keberadaan manusia).
    * *Ultrasonic Sensor* (Deteksi jarak objek berbahaya).
    * *Temperature Sensor* (Deteksi overheat mesin).
    * *Gas/Smoke Sensor* (Deteksi kebocoran gas).
    * *Vibration Sensor* (Deteksi anomali getaran mesin).
* **Safety Actuators:** Mengontrol Relay Shutdown, Solenoid Lock, Alarm/Buzzer, Lampu Indikator, Cooling Fan, dan Servo Gate.

## Struktur Direktori
* `/Hardware_Verilog`: Berisi source code modul FSM (`fsm_safety_gate.v`) dan Testbench (`tb_fsm_safety_gate.v`) untuk simulasi ModelSim.
* `/Software_CSharp`: Berisi source code aplikasi C# (Visual Studio) untuk antarmuka HMI (`SafetyGateController.cs`, `ActuatorOutput.cs`, dll).

---
*Proyek ini disusun sebagai implementasi dari jurnal "Smart Safety Gate and Machine Shutdown System Using Multi-Sensor and VLC-Based Industrial Interlock".*