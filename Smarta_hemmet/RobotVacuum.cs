namespace Smarta_hemmet
{
    internal class RobotVacuum : Appliance
    {
        public decimal CapacityKg { get; }
        public RobotVacuum(string brand, string room, decimal capacityKg)
            : base(brand, room)
        {
            CapacityKg = capacityKg;
        }
        public override double GetDailyEnergyUsage()
        {
            return (double)CapacityKg;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} RobotVacuum starts a cleaning program.");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} RobotVacuum Stopped cleaning program");
        }
    }
}