using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Creational
{
    public class LoanApplication
    {
        public string Name;
        public double Amount;
        public int Tenure;
    }
    public class LoanBuilder
    {
        private LoanApplication application = new LoanApplication();
        public LoanBuilder SetName(string name)
        {
            this.application.Name = name;
            return this;
        }
        public LoanBuilder SetLoanAmount(double amount)
        {
            this.application.Amount = amount;
            return this;
        }
        public LoanBuilder SetTenure(int tenure)
        {
            this.application.Tenure = tenure;
            return this;
        }
        public LoanApplication Build()
        {
            Console.WriteLine($"Loan Application: Name-{application.Name}, Loan Amount-{application.Amount}, Tenure-{application.Tenure}");
            return this.application;
        }
    }
}
