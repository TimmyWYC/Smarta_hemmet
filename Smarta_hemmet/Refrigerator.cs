namespace Smarta_hemmet
{
    internal class Refrigerator : Appliance
    {
        public decimal CapacityKg { get; }
        public Refrigerator(string brand, string room, decimal capacityKg)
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
            return (double)CapacityKg;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} Refrigerator starts a cooling program.");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} Refrigerator Stopped cooling program");
        }
    }
}