namespace Smarta_hemmet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<object> devices = new List<object>();
            // TODO: Skapa en av varje apparat och lägg dem i devices.
            devices.Add(new Washer("LG", 8));
            devices.Add(new Refrigerator("Samsung", 4));
            devices.Add(new Oven("Electrolux", 250));
            devices.Add(new RobotVacuum("Xiaomi", 80));


            RunMorningRoutine(devices);
            Console.WriteLine();
            ReportAllEnergy(devices);
        }
        static void RunMorningRoutine(List<object> devices)
        {
            foreach (object device in devices)
            {
                // TODO: Kontrollera typen med is.
                // Casta till rätt typ och anropa start- och stoppmetoden.
                if (device is Washer)
                {
                    Washer washer = (Washer)device;
                    washer.StartWash();
                    washer.StopWash();
                }

                if (device is Refrigerator)
                {
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.StartCooling();
                    refrigerator.StopCooling();
                }

                if (device is Oven)
                {
                    Oven washer = (Oven)device;
                    washer.StartHeating();
                    washer.StopHeating();
                }

                if (device is RobotVacuum)
                {
                    RobotVacuum washer = (RobotVacuum)device;
                    washer.StartCleaning();
                    washer.StopCleaning();
                }
            }
        }
        static void ReportAllEnergy(List<object> devices)
        {
            foreach (object device in devices)
            {
                // TODO: Kontrollera typen och casta.
                // Anropa rätt metod för att skriva ut energiförbrukningen.

                if (device is Washer)
                {
                    Washer washer = (Washer)device;
                    washer.PrintWashEnergy();
                }

                if (device is Refrigerator)
                {
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.PrintCoolingEnergy();
                }

                if (device is Oven)
                {
                    Oven washer = (Oven)device;
                    washer.PrintHeatingEnergy();
                }

                if (device is RobotVacuum)
                {
                    RobotVacuum washer = (RobotVacuum)device;
                    washer.PrintCleaningEnergy();
                }
            }
        }
    }
}
