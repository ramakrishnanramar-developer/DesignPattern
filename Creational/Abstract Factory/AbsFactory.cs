using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Creational
{
    public interface IButton
    {
        void Draw();
    }
    public interface ICheckBox
    {
        void Draw();
    }
    public class WindowsButton : IButton
    {
        public void Draw()
        {
            Console.WriteLine("Windows button calling!");
        }
    }
    public class WindowsCheckBox : ICheckBox
    {
        public void Draw()
        {
            Console.WriteLine("Windows Check box calling!");
        }
    }
    public class MacButton : IButton
    {
        public void Draw()
        {
            Console.WriteLine("Mac button is calling!");
        }
    }
    public class MacCheckBox : ICheckBox
    {
        public void Draw()
        {
            Console.WriteLine("Mac Checkbox is calling!");
        }
    }
    public interface AbsFactory
    {
        IButton CreateButton();
        ICheckBox CreateCheckBox();
    }
    public class WindowsAbsFactory : AbsFactory
    {
        public IButton CreateButton()
        {
            return new WindowsButton();
        }
        public ICheckBox CreateCheckBox()
        {
            return new WindowsCheckBox();
        }
    }
    public class MacAbsFactory : AbsFactory
    {
        public IButton CreateButton()
        {
            return new MacButton();
        }

        public ICheckBox CreateCheckBox()
        {
            return new MacCheckBox();
        }
    }
    public interface ICreditCard
    {
        void Apply();
    }
    public interface IPersonalLoan
    {
        void Apply();
    }
    public class CCPremiumAccount : ICreditCard
    {
        public void Apply()
        {
            Console.WriteLine("Premium account: Credit Card");
        }
    }
    public class PLPremiumAccount : IPersonalLoan
    {
        public void Apply()
        {
            Console.WriteLine("Premium account: Personal Loan");
        }
    }
    public class CCSalaryAccount : ICreditCard
    {
        public void Apply()
        {
            Console.WriteLine("Premium account: Credit Card");
        }
    }
    public class PLSalaryAccount : IPersonalLoan
    {
        public void Apply()
        {
            Console.WriteLine("Premium account: Personal Loan");
        }
    }
    public interface IAbsBankFactory
    {
        ICreditCard CreateCreditCard();
        IPersonalLoan CreatePersonalLoan();
    }
    public class PremiumAbsFactory : IAbsBankFactory
    {
        public ICreditCard CreateCreditCard()
        {
            Console.WriteLine("Create Credit card Object");
            return new CCPremiumAccount();
        }

        public IPersonalLoan CreatePersonalLoan()
        {
            Console.WriteLine("Personal Loan card Object");
            return new PLPremiumAccount();
        }
    }
    public class SalaryAbsFactory : IAbsBankFactory
    {
        public ICreditCard CreateCreditCard()
        {
            Console.WriteLine("Create Credit card Object");
            return new CCSalaryAccount();
        }

        public IPersonalLoan CreatePersonalLoan()
        {
            Console.WriteLine("Personal Loan card Object");
            return new PLSalaryAccount();
        }
    }
}
