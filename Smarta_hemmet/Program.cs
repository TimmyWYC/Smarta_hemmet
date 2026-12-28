namespace Smarta_hemmet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<object> devices = new List<object>();
            // TODO: Skapa en av varje apparat och lägg dem i devices.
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
            }
        }
        static void ReportAllEnergy(List<object> devices)
        {
            foreach (object device in devices)
            {
                // TODO: Kontrollera typen och casta.
                // Anropa rätt metod för att skriva ut energiförbrukningen.
            }
        }
    }
}
