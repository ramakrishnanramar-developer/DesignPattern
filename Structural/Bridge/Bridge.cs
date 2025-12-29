using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Structural
{
    public class StripeGateway : IPaymentSystem
    {
        public void Payment()
        {
            Console.WriteLine("Stripe Gateway loading!");
        }
    }
    public class RazorPayGatway : IPaymentSystem
    {
        public void Payment()
        {
            Console.WriteLine("Razor pay gateway loading!");
        }
    }
    public abstract class PaymentMethod
    {
        protected IPaymentSystem _paymentSystem;
        public PaymentMethod(IPaymentSystem paymentSystem)
        {
            _paymentSystem = paymentSystem;
        }
        public abstract void Payment(decimal amount);
    }
    public class UPIPaymentMethod : PaymentMethod
    {
        public UPIPaymentMethod(IPaymentSystem paymentSystem) : base(paymentSystem)
        {

        }
        public override void Payment(decimal amount)
        {
            Console.WriteLine($"UPI Payment method:{amount}!");
            _paymentSystem.Payment();
        }
    }
    public class CardPaymentMethod : PaymentMethod
    {
        public CardPaymentMethod(IPaymentSystem paymentSystem) : base(paymentSystem)
        {
        }
        public override void Payment(decimal amount)
        {
            Console.WriteLine($"Card Payment method:{amount}");
            _paymentSystem.Payment();
        }
    }
}
