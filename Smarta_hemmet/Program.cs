namespace Smarta_hemmet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Washer washerMachine = new Washer(brand: "LG", capacityKg: 8);
            Refrigerator refrigeratorMachine = new Refrigerator(brand: "Samsung", temperature: 4);
            Oven OvenMachine = new Oven(brand: "Electrolux", maxTemperature: 250);
            RobotVacuum RobotVacuumMachine = new RobotVacuum(brand: "Xiaomi", batteryLevel: 80);

            washerMachine.StartWash();
            washerMachine.StopWash();
            washerMachine.PrintWashEnergy();

            Refrigerator.StartCooling();
            Refrigerator.StopCooling();
            Refrigerator.PrintCoolingEnergy();

            OvenMachine.StartHeating();
            OvenMachine.StopHeating();
            OvenMachine.PrintHeatingEnergy();

            RobotVacuumMachine.StartCleaning();
            RobotVacuumMachine.StopCleaning();
            RobotVacuumMachine.PrintCleaningEnergy();
        }
    }
}
