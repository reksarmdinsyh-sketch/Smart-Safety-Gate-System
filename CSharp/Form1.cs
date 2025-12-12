using System;
using System.Drawing;
using System.Windows.Forms;

namespace FSM_Simulator_SafetyGate
{
    public partial class Form1 : Form
    {
        private SafetyGateController controller = new SafetyGateController();

        public Form1()
        {
            InitializeComponent();
            UpdateUI(controller.GetOutput());
        }

        // ========================================================
        // TOGGLE SENSOR (TOMBOL ON/OFF)
        // ========================================================
        private void ToggleSensor(int index, Button btn)
        {
            var output = controller.ToggleSensorByIndex(index);

            // Update text tombol
            string name = GetSensorName(index);
            bool active = controller.Sensors[index];

            btn.Text = active ? $"{name} (NYALA)" : $"{name} (MATI)";
            btn.BackColor = active ?
                Color.FromArgb(200, 80, 60) :   // active (merah-oranye)
                Color.FromArgb(60, 60, 60);     // dark mode default

            Log($"{name} → {(active ? "BAHAYA" : "AMAN")}");
            Log($"STATE → {controller.CurrentState}");

            UpdateUI(output);
        }

        // ========================================================
        // EVENT BUTTON SENSOR
        // ========================================================
        private void btnVLC_Click(object sender, EventArgs e)
            => ToggleSensor(0, btnVLC);

        private void btnPIR_Click(object sender, EventArgs e)
            => ToggleSensor(1, btnPIR);

        private void btnUltrasonic_Click(object sender, EventArgs e)
            => ToggleSensor(2, btnUltrasonic);

        private void btnTemp_Click(object sender, EventArgs e)
            => ToggleSensor(3, btnTemp);

        private void btnGas_Click(object sender, EventArgs e)
            => ToggleSensor(4, btnGas);

        private void btnVibration_Click(object sender, EventArgs e)
            => ToggleSensor(5, btnVibration);

        // ========================================================
        // NAMA SENSOR (untuk log dan tombol)
        // ========================================================
        private string GetSensorName(int i)
        {
            return i switch
            {
                0 => "VLC Receiver",
                1 => "PIR",
                2 => "Ultrasonic",
                3 => "Temperature",
                4 => "Gas / Smoke",
                5 => "Vibration",
                _ => "Unknown"
            };
        }

        // ========================================================
        // UPDATE UI AKTUATOR (6 AKTUATOR SESUAI LAPORAN)
        // ========================================================
        private void UpdateUI(ActuatorOutput a)
        {
            // PANEL STATE COLOR
            labelState.Text = $"STATE: {controller.CurrentState}";
            panelState.BackColor = controller.CurrentState switch
            {
                SystemState.NORMAL => Color.LightGreen,
                SystemState.WARNING => Color.Khaki,
                SystemState.CRITICAL => Color.Orange,
                SystemState.FATAL => Color.Red,
                _ => Color.Gray
            };

            // ACTUATOR 1 — Relay
            lblRelay.Text = a.Relay ? "Relay: ON (Shutdown)" : "Relay: OFF";
            lblRelay.BackColor = a.Relay ? Color.DarkRed : Color.Transparent;

            // ACTUATOR 2 — Solenoid Lock
            lblSolenoid.Text = a.Solenoid ? "Solenoid: LOCK" : "Solenoid: UNLOCK";
            lblSolenoid.BackColor = a.Solenoid ? Color.MediumPurple : Color.Transparent;

            // ACTUATOR 3 — Buzzer
            lblBuzzer.Text = a.Buzzer ? "Buzzer: ON" : "Buzzer: OFF";
            lblBuzzer.BackColor = a.Buzzer ? Color.OrangeRed : Color.Transparent;

            // ACTUATOR 4 — Indicator Light
            lblLight.Text = $"Light: {a.Light}";
            lblLight.BackColor = a.Light switch
            {
                "GREEN" => Color.Green,
                "YELLOW" => Color.Gold,
                "ORANGE" => Color.Orange,
                "RED" => Color.Red,
                _ => Color.Transparent
            };

            // ACTUATOR 5 — Cooling Fan
            lblFan.Text = a.Fan ? "Fan: ON" : "Fan: OFF";
            lblFan.BackColor = a.Fan ? Color.SkyBlue : Color.Transparent;

            // ACTUATOR 6 — Servo Gate / Motorized Gate
            lblGate.Text = a.GateLocked ? "Gate: LOCKED 🔒" : "Gate: OPEN 🔓";
            lblGate.BackColor = a.GateLocked ? Color.Pink : Color.LightGreen;
        }

        // ========================================================
        // LOG
        // ========================================================
        private void Log(string text)
        {
            txtLog.AppendText(text + Environment.NewLine);
        }
    }
}
