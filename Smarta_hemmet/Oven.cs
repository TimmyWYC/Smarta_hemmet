namespace Smarta_hemmet
{
    internal class Oven : Appliance
    {
        public decimal CapacityKg { get; }
        public Oven(string brand, string room, decimal capacityKg)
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
            Console.WriteLine($"{Brand} Oven starts a heating program.");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} Oven Stopped heatinf program");
        }
    }
}