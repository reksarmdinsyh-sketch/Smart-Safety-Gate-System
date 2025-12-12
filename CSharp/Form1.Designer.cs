#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace FSM_Simulator_SafetyGate
{
    partial class Form1
    {
        private Panel panelState;
        private Label labelState;

        private GroupBox groupActuator;
        private Label lblRelay;
        private Label lblSolenoid;
        private Label lblBuzzer;
        private Label lblLight;
        private Label lblFan;
        private Label lblGate;

        private Button btnVLC;
        private Button btnPIR;
        private Button btnUltrasonic;
        private Button btnTemp;
        private Button btnGas;
        private Button btnVibration;

        private TextBox txtLog;

        private void InitializeComponent()
        {
            // INIT
            this.panelState = new Panel();
            this.labelState = new Label();
            this.groupActuator = new GroupBox();

            this.lblRelay = new Label();
            this.lblSolenoid = new Label();
            this.lblBuzzer = new Label();
            this.lblLight = new Label();
            this.lblFan = new Label();
            this.lblGate = new Label();

            this.btnVLC = new Button();
            this.btnPIR = new Button();
            this.btnUltrasonic = new Button();
            this.btnTemp = new Button();
            this.btnGas = new Button();
            this.btnVibration = new Button();

            this.txtLog = new TextBox();

            this.SuspendLayout();

            // ============================================
            // HEADER STATE
            // ============================================
            this.panelState.BackColor = Color.FromArgb(45, 45, 48);
            this.panelState.Location = new Point(20, 20);
            this.panelState.Size = new Size(860, 70);
            this.panelState.Controls.Add(this.labelState);

            this.labelState.Text = "STATE: NORMAL";
            this.labelState.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.labelState.ForeColor = Color.White;
            this.labelState.AutoSize = true;
            this.labelState.Location = new Point(20, 18);

            // ============================================
            // ACTUATOR PANEL (2×3 GRID)
            // ============================================
            this.groupActuator.BackColor = Color.FromArgb(45, 45, 48);
            this.groupActuator.ForeColor = Color.White;
            this.groupActuator.Text = "Actuator Output";
            this.groupActuator.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.groupActuator.Location = new Point(20, 110);
            this.groupActuator.Size = new Size(860, 180);

            int ax = 30;
            int ay = 45;
            int aw = 250;
            int ah = 45;
            int pad = 35;

            // Row 1
            lblRelay.Location = new Point(ax, ay);
            lblSolenoid.Location = new Point(ax + aw + pad, ay);
            lblBuzzer.Location = new Point(ax + (aw + pad) * 2, ay);

            // Row 2
            lblLight.Location = new Point(ax, ay + ah);
            lblFan.Location = new Point(ax + aw + pad, ay + ah);
            lblGate.Location = new Point(ax + (aw + pad) * 2, ay + ah);

            lblRelay.Text = "Relay: OFF";
            lblSolenoid.Text = "Solenoid: UNLOCK";
            lblBuzzer.Text = "Buzzer: OFF";
            lblLight.Text = "Indicator: GREEN";
            lblFan.Text = "Fan: OFF";
            lblGate.Text = "Gate: OPEN";

            foreach (var lbl in new[]
            { lblRelay, lblSolenoid, lblBuzzer, lblLight, lblFan, lblGate })
            {
                lbl.ForeColor = Color.White;
                lbl.Font = new Font("Segoe UI", 11F);
                lbl.AutoSize = true;
            }

            this.groupActuator.Controls.Add(lblRelay);
            this.groupActuator.Controls.Add(lblSolenoid);
            this.groupActuator.Controls.Add(lblBuzzer);
            this.groupActuator.Controls.Add(lblLight);
            this.groupActuator.Controls.Add(lblFan);
            this.groupActuator.Controls.Add(lblGate);

            // ============================================
            // SENSOR GRID (3 × 2)
            // ============================================
            Button[] btns =
            {
        btnVLC, btnPIR, btnUltrasonic,
        btnTemp, btnGas, btnVibration
    };

            string[] names =
            {
        "VLC", "PIR", "Ultrasonic",
        "Temperature", "Gas", "Vibration"
    };

            int sx = 20;
            int sy = 310;
            int bw = 270;
            int bh = 70;
            int sp = 25;

            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;

                btns[i].Text = names[i] + " (MATI)";
                btns[i].Size = new Size(bw, bh);
                btns[i].Location = new Point(
                    sx + col * (bw + sp),
                    sy + row * (bh + sp)
                );

                btns[i].BackColor = Color.FromArgb(60, 60, 60);
                btns[i].ForeColor = Color.White;
                btns[i].Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                btns[i].FlatStyle = FlatStyle.Flat;
            }

            btnVLC.Click += btnVLC_Click;
            btnPIR.Click += btnPIR_Click;
            btnUltrasonic.Click += btnUltrasonic_Click;
            btnTemp.Click += btnTemp_Click;
            btnGas.Click += btnGas_Click;
            btnVibration.Click += btnVibration_Click;

            foreach (var b in btns)
                this.Controls.Add(b);

            // ============================================
            // LOG BOX
            // ============================================
            this.txtLog.Location = new Point(20, 500);
            this.txtLog.Size = new Size(860, 200);
            this.txtLog.Multiline = true;
            this.txtLog.ScrollBars = ScrollBars.Vertical;
            this.txtLog.BackColor = Color.FromArgb(25, 25, 25);
            this.txtLog.ForeColor = Color.White;
            this.txtLog.Font = new Font("Consolas", 11F);

            // ============================================
            // FORM
            // ============================================
            this.ClientSize = new Size(900, 740);
            this.Text = "Smart Safety Gate – FSM Simulator";
            this.BackColor = Color.FromArgb(30, 30, 30);

            this.Controls.Add(panelState);
            this.Controls.Add(groupActuator);
            this.Controls.Add(txtLog);

            this.Controls.Add(panelState);
            this.Controls.Add(groupActuator);
            this.Controls.Add(txtLog);

            this.ResumeLayout(false);
        }

    } // <––– Tambahkan INI

} // <––– Tambahkan INI
