namespace FSM_Simulator_SafetyGate
{
    public class ActuatorOutput
    {
        public bool Relay { get; set; }
        public bool Solenoid { get; set; }
        public bool Buzzer { get; set; }
        public string Light { get; set; } = "GREEN";  // <-- FIX
        public bool Fan { get; set; }
        public bool GateLocked { get; set; }
    }
}
