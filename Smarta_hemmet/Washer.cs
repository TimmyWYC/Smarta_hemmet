namespace Smarta_hemmet
{
    internal class Washer
    {
        private string brand;
        private int capacityKg;
        private decimal energyConsumption = 1.2m;

        public Washer(string brand, int capacityKg)
        {
            this.brand = brand;
            this.capacityKg = capacityKg;
        }

        public void PrintWashEnergy()
        {
            Console.WriteLine("Washer: PrintWashEnergy");
        }

        public void StartWash()
        {
            Console.WriteLine("Washer: StartWash");
        }

        public void StopWash()
        {
            Console.WriteLine("Washer: StopWash");
        }
    }
}