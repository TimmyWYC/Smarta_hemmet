namespace Smarta_hemmet
{
    internal class Oven
    {
        private string brand;
        private int maxTemperature;
        private decimal energyConsumption = 2.5m;

        public Oven(string brand, int maxTemperature)
        {
            this.brand = brand;
            this.maxTemperature = maxTemperature;
        }

        public void PrintHeatingEnergy()
        {
            Console.WriteLine("Oven: PrintHeatingEnergy");
        }

        public void StartHeating()
        {
            Console.WriteLine("Oven: StartHeating");
        }

        public void StopHeating()
        {
            Console.WriteLine("Oven: StopHeating");
        }
    }
}