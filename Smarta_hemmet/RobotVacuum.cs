namespace Smarta_hemmet
{
    internal class RobotVacuum
    {
        private string brand;
        private int batteryLevel;
        private decimal energyConsumption = 0.4m;

        public RobotVacuum(string brand, int batteryLevel)
        {
            this.brand = brand;
            this.batteryLevel = batteryLevel;
        }

        public void PrintCleaningEnergy()
        {
            Console.WriteLine("RobotVacuum: PrintCleaningEnergy");
        }

        public void StartCleaning()
        {
            Console.WriteLine("RobotVacuum: StartCleaning");
        }

        public void StopCleaning()
        {
            Console.WriteLine("RobotVacuum: StopCleaning");
        }
    }
}