using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    public interface IOrderState
    {
        void Handle();
    }

    public class NewOrderState : IOrderState
    {
        public void Handle() => Console.WriteLine("Order is created.");
    }

    public class ShippedOrderState : IOrderState
    {
        public void Handle() => Console.WriteLine("Order is shipped.");
    }

    public class Order
    {
        public IOrderState State { get; set; }

        public void Process()
        {
            State.Handle();
        }
    }

}
