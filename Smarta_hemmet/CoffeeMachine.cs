namespace Smarta_hemmet
{
    internal class CoffeeMachine
    {
        private string brand;
        private int cupsPerBrew;
        private decimal energyConsumption = 0.3m;

        public CoffeeMachine(string brand, int cupsPerBrew)
        {
            this.brand = brand;
            this.cupsPerBrew = cupsPerBrew;
        }
        public void PrintBrewingEnergy()
        {
            Console.WriteLine("CoffeeMachine: PrintBrewingEnergy");
        }

        public void StartBrewing()
        {
            Console.WriteLine("CoffeeMachine: StartBrewing");
        }

        public void StopBrewing()
        {
            Console.WriteLine("CoffeeMachine: StopBrewing");
        }
    }
}