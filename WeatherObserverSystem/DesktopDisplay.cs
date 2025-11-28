using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherObserverSystem
{
    public class DesktopDisplay : IObserver
    {
        private float _temperature;
        private float _humidity;
        private float _pressure;
        private string _name;

        public DesktopDisplay(WeatherStation station, string name = "Desktop")
        {
            _name = name;
            station.RegisterObserver(this);
            Console.WriteLine($"{_name} Display created and registered!");
        }

        public void Update(float temp, float humi, float press)
        {
            _temperature = temp;
            _humidity = humi;
            _pressure = press;
            Display();
        }

        public void Display()
        {
            Console.WriteLine($"🖥️ {_name} Display: {_temperature}°C, {_humidity}%, {_pressure}hPa");
        }
    }
}