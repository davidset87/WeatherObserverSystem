using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherObserverSystem
{
    public class WeatherStation : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();
        private float _temperature;
        private float _humidity;
        private float _pressure;

        public void RegisterObserver(IObserver obs)
        {
            if (!_observers.Contains(obs))
            {
                _observers.Add(obs);
                Console.WriteLine($"Observer registered. Total: {_observers.Count}");
            }
        }

        public void UnregisterObserver(IObserver obs)
        {
            if (_observers.Contains(obs))
            {
                _observers.Remove(obs);
                Console.WriteLine($"Observer unregistered. Total: {_observers.Count}");
            }
        }

        public void NotifyObservers()
        {
            Console.WriteLine($"Notifying {_observers.Count} observers...");
            foreach (var observer in _observers)
            {
                observer.Update(_temperature, _humidity, _pressure);
            }
        }

        public void UpdateMeasurements(float temp, float humi, float press)
        {
            _temperature = temp;
            _humidity = humi;
            _pressure = press;

            Console.WriteLine($"\n=== Measurements Updated ===");
            Console.WriteLine($"Temperature: {temp}°C, Humidity: {humi}%, Pressure: {press}hPa");

            NotifyObservers(); 
        }
    }
}