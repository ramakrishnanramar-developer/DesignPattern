using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Creational
{
    public enum ShapeEnum
    {
        Circle,
        Square
    }
    public interface IShape
    {
        void Draw();
    }
    public class Circle : IShape
    {
        public void Draw()
        {
            Console.WriteLine("Draw shape function calling!");
        }
    }
    public class Square : IShape
    {
        public void Draw()
        {
            Console.WriteLine("Circle Shape function Calling!");
        }
    }
    public abstract class ShapeFactory
    {
        public abstract IShape Create();
    }
    public class CircleFactory : ShapeFactory
    {
        public override IShape Create()
        {
            return new Circle();
        }
    }
    public class SquareFactory : ShapeFactory
    {
        public override IShape Create()
        {
            return new Square();
        }
    }
}
