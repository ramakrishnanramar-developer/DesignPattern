using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Creational
{
    public sealed class Singleton
    {
        private Singleton()
        {

        }        
        private static readonly Lazy<Singleton> singleton = new Lazy<Singleton>(() => new Singleton());
        public static Singleton instance = singleton.Value;
        public Task Log(string message)
        {
            Console.WriteLine($"Message:{message}");
            return Task.CompletedTask;
        }
    }
}
