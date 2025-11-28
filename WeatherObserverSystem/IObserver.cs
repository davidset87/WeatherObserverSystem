using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherObserverSystem
{
    public interface IObserver
    {
        void Update(float temp, float humi, float press);
    }
}