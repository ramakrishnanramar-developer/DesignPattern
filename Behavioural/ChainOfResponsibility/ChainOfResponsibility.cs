using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    public abstract class PaymentHandler
    {
        protected PaymentHandler _next;

        public PaymentHandler SetNext(PaymentHandler next)
        {
            _next = next;
            return next;
        }

        public abstract void HandlePayment(int amount);
    }
    public class WalletHandler : PaymentHandler
    {
        private int walletBalance = 100; // example

        public override void HandlePayment(int amount)
        {
            if (amount <= walletBalance)
            {
                Console.WriteLine("Paid using Wallet");
            }
            else
            {
                Console.WriteLine("Wallet failed → trying UPI...");
                _next?.HandlePayment(amount);
            }
        }
    }
    public class UPIHandler : PaymentHandler
    {
        private bool upiAvailable = false; // simulate failure

        public override void HandlePayment(int amount)
        {
            if (upiAvailable)
            {
                Console.WriteLine("Paid using UPI");
            }
            else
            {
                Console.WriteLine("UPI failed → trying Credit Card...");
                _next?.HandlePayment(amount);
            }
        }
    }
    public class CardHandler : PaymentHandler
    {
        private bool cardValid = true;

        public override void HandlePayment(int amount)
        {
            if (cardValid)
            {
                Console.WriteLine("Paid using Credit Card");
            }
            else
            {
                Console.WriteLine("Payment Failed. No method could process it.");
            }
        }
    }

}
