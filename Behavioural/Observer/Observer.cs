using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    public interface IObserver
    {
        void Update(float temperature);
    }
    public class WeatherStation
    {
        private readonly List<IObserver> observers = new();
        public void Add(IObserver observer) => observers.Add(observer);

        public void SetTemperature(float temp)
        {
            foreach (var obs in observers)
                obs.Update(temp);
        }
    }
    public class MobileApp : IObserver
    {
        public void Update(float temperature)
            => Console.WriteLine($"Mobile App: Temp changed to {temperature}");
    }
}
