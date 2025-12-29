using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Structural
{
    public abstract class PaymentGatewayDecorator : IPaymentSystem
    {
        public readonly IPaymentSystem legacyPaymentSystem;
        public PaymentGatewayDecorator(IPaymentSystem legacyPaymentSystem)
        {
            this.legacyPaymentSystem = legacyPaymentSystem;
        }
        public virtual void Payment()
        {
            this.legacyPaymentSystem.Payment();
        }
    }
    public class LoggingPaymentDecorator : PaymentGatewayDecorator
    {
        public LoggingPaymentDecorator(IPaymentSystem legacyPaymentSystem) : base(legacyPaymentSystem)
        {
        }
        public override void Payment()
        {
            LoggingMessage("Before Logging");
            base.Payment();
            LoggingMessage("After Logging");
        }
        public void LoggingMessage(string message)
        {
            Console.WriteLine($"Logging Messgae:{message}");
        }


    }
    public class ValidationPaymentDecorator : LoggingPaymentDecorator
    {
        public ValidationPaymentDecorator(IPaymentSystem paymentSystem) : base(paymentSystem)
        {
        }
        public void Validation()
        {
            Console.WriteLine("Validation works here!");
        }
        public override void Payment()
        {
            Validation();
            base.Payment();
        }
    }
}
