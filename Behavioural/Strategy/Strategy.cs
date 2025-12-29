using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    public interface IDiscountStrategy
    {
        decimal ApplyDiscount(decimal price);
    }

    public class NoDiscount : IDiscountStrategy
    {
        public decimal ApplyDiscount(decimal price) => price;
    }

    public class PercentageDiscount : IDiscountStrategy
    {
        public decimal ApplyDiscount(decimal price) => price * 0.9m; // 10%
    }

    public class Checkout
    {
        private readonly IDiscountStrategy _strategy;

        public Checkout(IDiscountStrategy strategy)
        {
            _strategy = strategy;
        }

        public decimal FinalPrice(decimal price)
            => _strategy.ApplyDiscount(price);
    }

}
