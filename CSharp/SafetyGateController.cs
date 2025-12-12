using System;
using System.Linq;

namespace FSM_Simulator_SafetyGate
{
    public enum SystemState { NORMAL, WARNING, CRITICAL, FATAL }

    public class SensorReading
    {
        // order: 0=VLC(ADC/volt),1=PIR(V),2=Ultrasonic(cm),3=Temp(C),4=Gas(ADC),5=Vibration(RMS g)
        public double[] Values = new double[6];
    }

    public class SafetyGateController
    {
        // sensor boolean hasil threshold
        public bool[] Sensors = new bool[6];

        public SystemState CurrentState { get; private set; } = SystemState.NORMAL;

        // ambang default sesuai tabelmu (bisa diedit dari UI nanti)
        // Note: ThresholdLow/High used per-sensor interpretation below
        public double[] ThresholdLow = new double[6] { 2.5, 0.5, 20.0, 60.0, 250.0, 0.10 };
        public double[] ThresholdHigh = new double[6] { 1.5, 2.5, 20.0, 80.0, 300.0, 0.20 };

        // Interpret sensor raw values into boolean isDanger, based on table:
        // Values order same as SensorReading.Values
        public void UpdateFromReadings(double[] values)
        {
            if (values == null || values.Length < 6) throw new ArgumentException("Need 6 sensor values.");

            // VLC Receiver: danger when Vldr <= 1.5 (we use ThresholdHigh[0] = 1.5)
            Sensors[0] = values[0] <= ThresholdHigh[0];

            // PIR: danger when Vout >= 2.5
            Sensors[1] = values[1] >= ThresholdHigh[1];

            // Ultrasonic: danger when distance <= 20 cm
            Sensors[2] = values[2] <= ThresholdLow[2];

            // Temperature: danger when Temp >= 80
            Sensors[3] = values[3] >= ThresholdHigh[3];

            // Gas: danger when ADC >= 300
            Sensors[4] = values[4] >= ThresholdHigh[4];

            // Vibration: danger when RMS >= 0.20 g
            Sensors[5] = values[5] >= ThresholdHigh[5];

            UpdateStateFromSensorBooleans();
        }

        // toggle manual via UI
        public ActuatorOutput ToggleSensorByIndex(int idx)
        {
            if (idx < 0 || idx >= Sensors.Length) throw new ArgumentOutOfRangeException();
            Sensors[idx] = !Sensors[idx];
            UpdateStateFromSensorBooleans();
            return GetOutput();
        }

        private void UpdateStateFromSensorBooleans()
        {
            int active = Sensors.Count(s => s);
            if (active == 0) CurrentState = SystemState.NORMAL;
            else if (active <= 2) CurrentState = SystemState.WARNING;
            else if (active <= 4) CurrentState = SystemState.CRITICAL;
            else CurrentState = SystemState.FATAL;
        }

        public ActuatorOutput GetOutput()
        {
            // mapping state -> actuators (sesuaikan tabelmu)
            return CurrentState switch
            {
                SystemState.NORMAL => new ActuatorOutput
                {
                    Relay = false,
                    Solenoid = false,
                    Buzzer = false,
                    Light = "GREEN",
                    Fan = false,
                    GateLocked = false
                },
                SystemState.WARNING => new ActuatorOutput
                {
                    Relay = false,
                    Solenoid = true,
                    Buzzer = false,
                    Light = "YELLOW",
                    Fan = true,
                    GateLocked = true
                },
                SystemState.CRITICAL => new ActuatorOutput
                {
                    Relay = true,
                    Solenoid = true,
                    Buzzer = true,
                    Light = "ORANGE",
                    Fan = true,
                    GateLocked = true
                },
                SystemState.FATAL => new ActuatorOutput
                {
                    Relay = true,
                    Solenoid = true,
                    Buzzer = true,
                    Light = "RED",
                    Fan = true,
                    GateLocked = true
                },
                _ => new ActuatorOutput()
            };
        }
    }
}
