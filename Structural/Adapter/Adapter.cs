using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Structural
{
    public interface IPaymentSystem
    {
        void Payment();
    }
    public class LegacyPaymentSystem
    {
        public void Payment()
        {
            Console.WriteLine("Legacy Payment System!");
        }
    }
    public  class PaymentAdapter : IPaymentSystem
    {
        public readonly LegacyPaymentSystem legacyPaymentSystem;
        public PaymentAdapter(LegacyPaymentSystem legacyPaymentSystem)
        {
            this.legacyPaymentSystem = legacyPaymentSystem;
        }
        public void Payment()
        {
            this.legacyPaymentSystem.Payment();
        }
    }
  
}