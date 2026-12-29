namespace Smarta_hemmet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<object> devices = new List<object>();
            // TODO: Skapa en av varje apparat och lägg dem i devices.
            devices.Add(new Washer("LG", "Laundry room", 1.2m));
            devices.Add(new Refrigerator("Samsung", "Kitchen", 3.6m));
            devices.Add(new Oven("Electrolux", "Kitchen", 2.5m));
            devices.Add(new RobotVacuum("Xiaomi", "Hallway", 0.4m));
            devices.Add(new CoffeeMachine("Moccamaster", "Kitchen", 0.3m));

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
                //if (device is Washer)
                //{
                //    Washer washer = (Washer)device;
                //    washer.StartWash();
                //    washer.StopWash();
                //}

                //if (device is Refrigerator)
                //{
                //    Refrigerator refrigerator = (Refrigerator)device;
                //    refrigerator.StartCooling();
                //    refrigerator.StopCooling();
                //}

                //if (device is Oven)
                //{
                //    Oven oven = (Oven)device;
                //    oven.StartHeating();
                //    oven.StopHeating();
                //}

                //if (device is RobotVacuum)
                //{
                //    RobotVacuum robotVacuum = (RobotVacuum)device;
                //    robotVacuum.StartCleaning();
                //    robotVacuum.StopCleaning();
                //}

                //if (device is CoffeeMachine)
                //{
                //    CoffeeMachine coffeeMachine = (CoffeeMachine)device;
                //    coffeeMachine.StartBrewing();
                //    coffeeMachine.StopBrewing();
                //}

                //foreach (object device in devices)
                //{
                //    device.TurnOn();
                //    device.TurnOff();
                //}
            }
        }
        static void ReportAllEnergy(List<object> devices)
        {
            foreach (object device in devices)
            {
                // TODO: Kontrollera typen och casta.
                // Anropa rätt metod för att skriva ut energiförbrukningen.

                if (device is Washer washer)
                {
                    washer.PrintWashEnergy();
                }

                if (device is Refrigerator refrigerator)
                {
                    refrigerator.PrintCoolingEnergy();
                }

                if (device is Oven oven)
                {
                    oven.PrintHeatingEnergy();
                }

                if (device is RobotVacuum robotVacuum)
                {
                    robotVacuum.PrintCleaningEnergy();
                }

                if (device is CoffeeMachine coffeeMachine)
                {
                    coffeeMachine.PrintBrewingEnergy();
                }
            }
        }
    }
}
