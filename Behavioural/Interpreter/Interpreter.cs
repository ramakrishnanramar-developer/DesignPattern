using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    // Abstract Expression
    public interface IExpression
    {
        int Interpret();
    }

    // Terminal Expression
    public class Number : IExpression
    {
        private int _number;
        public Number(int number) => _number = number;
        public int Interpret() => _number;
    }

    // Non-terminal Expression
    public class Add : IExpression
    {
        private IExpression _left, _right;
        public Add(IExpression left, IExpression right)
        {
            _left = left;
            _right = right;
        }
        public int Interpret() => _left.Interpret() + _right.Interpret();
    }

    public class Subtract : IExpression
    {
        private IExpression _left, _right;
        public Subtract(IExpression left, IExpression right)
        {
            _left = left;
            _right = right;
        }
        public int Interpret() => _left.Interpret() - _right.Interpret();
    }

}
