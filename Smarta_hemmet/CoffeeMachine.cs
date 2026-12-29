namespace Smarta_hemmet
{
    internal class CoffeeMachine : Appliance
    {
        public decimal CapacityKg { get; }
        public CoffeeMachine(string brand, string room, decimal capacityKg)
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
            Console.WriteLine($"{Brand} CoffeeMachine starts a brewing program.");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"{Brand} CoffeeMachine Stopped brewing program");
        }
    }
}