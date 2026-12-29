namespace Smarta_hemmet
{
    internal class Refrigerator
    {
        private string brand;
        private int temperature;
        private decimal energyConsumption = 3.6m;

        public Refrigerator(string brand, int temperature)
        {
            this.brand = brand;
            this.temperature = temperature;
        }

        public void PrintCoolingEnergy()
        {
            Console.WriteLine("Refrigerator: PrintCoolingEnergy");
        }

        public void StartCooling()
        {
            Console.WriteLine("Refrigerator: StartCooling");
        }

        public void StopCooling()
        {
            Console.WriteLine("Refrigerator: StopCooling");
        }
    }
}