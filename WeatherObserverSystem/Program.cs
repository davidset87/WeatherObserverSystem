using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherObserverSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== WEATHER OBSERVER SYSTEM ===");
            Console.WriteLine("Starting system...\n");

            
            WeatherStation station = new WeatherStation();

            
            Console.WriteLine("Creating display screens...");
            MobileDisplay mobile = new MobileDisplay(station, "Samsung");
            DesktopDisplay desktop = new DesktopDisplay(station, "Main Desktop");

            Console.WriteLine("\n" + new string('=', 50));

            
            Console.WriteLine("\n🌤️  First weather reading:");
            station.UpdateMeasurements(25.5f, 60.0f, 1013.2f);

            Console.WriteLine("\n" + new string('=', 50));

           
            Console.WriteLine("\n🌧️  Second weather reading:");
            station.UpdateMeasurements(18.0f, 85.0f, 1005.5f);

            Console.WriteLine("\n" + new string('=', 50));

           
            Console.WriteLine("\n❌ Removing mobile display...");
            station.UnregisterObserver(mobile);

            Console.WriteLine("\n" + new string('=', 50));

           
            Console.WriteLine("\n🌞 Third weather reading:");
            station.UpdateMeasurements(30.0f, 45.0f, 1018.0f);

            Console.WriteLine("\n" + new string('=', 50));

            
            Console.WriteLine("\n🔄 Re-registering mobile display...");
            station.RegisterObserver(mobile);

            Console.WriteLine("\n🌡️  Final weather reading:");
            station.UpdateMeasurements(15.0f, 90.0f, 1002.0f);

            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("Test completed! Press any key to exit...");
            Console.ReadKey();
        }
    }
}