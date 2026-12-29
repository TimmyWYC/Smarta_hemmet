namespace Smarta_hemmet
{
    internal class Washer : Appliance
    {
        public decimal CapacityKg { get; }
        public Washer(string brand, string room, decimal capacityKg)
            : base(brand, room)
        {
            CapacityKg = capacityKg;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, capacity: {CapacityKg} kg";
        }

        public override double GetDailyEnergyUsage()
        {
            return (double) CapacityKg;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} washer starts a washing program.");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} Washer Stopped washing program");
        }
    }
}