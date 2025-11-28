using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherObserverSystem
{
    public interface ISubject
    {
        void RegisterObserver(IObserver obs);
        void UnregisterObserver(IObserver obs);
        void NotifyObservers();
    }
}