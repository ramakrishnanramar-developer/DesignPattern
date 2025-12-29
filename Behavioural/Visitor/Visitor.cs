using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    // Visitor interface
    public interface IVisitor
    {
        void Visit(Electronics e);
        void Visit(Grocery g);
    }

    // Product interface
    public interface IProduct
    {
        void Accept(IVisitor visitor);
    }

    // Concrete products
    public class Electronics : IProduct
    {
        public double Price { get; set; }
        public void Accept(IVisitor visitor) => visitor.Visit(this);
    }

    public class Grocery : IProduct
    {
        public double Price { get; set; }
        public void Accept(IVisitor visitor) => visitor.Visit(this);
    }

    // Concrete visitor
    public class DiscountVisitor : IVisitor
    {
        public void Visit(Electronics e) => e.Price *= 0.9; // 10% off
        public void Visit(Grocery g) => g.Price *= 0.95;    // 5% off
    }

}
