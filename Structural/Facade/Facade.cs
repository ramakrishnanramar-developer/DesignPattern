using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Structural
{
    public class CreditService
    {
        public bool CheckCreditService(string ssn)
        {
            Console.WriteLine($"SSN:{ssn}-Checking Credit score...");
            return true;
        }
    }
    public class EmploymentService
    {
        public bool VerifyEmployment(string employeeId)
        {
            Console.WriteLine($"Employee Id:{employeeId}- Checking employee service..");
            return true;
        }
    }
    public class LoanService
    {
        public double InterestCalculate(double amount)
        {
            Console.WriteLine($"Amount:{amount}- Calculating interest Service!");
            return 5.5;
        }
    }
    public class LoanRepository
    {
        public void LoanApplication(string name, double amount, double interest)
        {
            Console.WriteLine($"Loan application Saved:{name}, Amount: {amount}, Interest: {interest}%");
        }
    }
    public class LoanFacade
    {
        public readonly CreditService _creditService;
        public readonly EmploymentService _employmentService;
        public readonly LoanService _loanService;
        public readonly LoanRepository _loanRepository;
        public LoanFacade()
        {
            _creditService = new CreditService();
            _employmentService = new EmploymentService();
            _loanService = new LoanService();
            _loanRepository = new LoanRepository();
        }
        public void LoanApplication(string name, string ssn, string employeedId, double amount)
        {
            if (!_creditService.CheckCreditService(ssn))
            {
                Console.WriteLine("Failed credit Service!");
                return;
            }
            if (!_employmentService.VerifyEmployment(employeedId))
            {
                Console.WriteLine("Employement Verification failed!");
                return;
            }
            var interest = _loanService.InterestCalculate(amount);
            _loanRepository.LoanApplication(name, amount, interest);
            Console.WriteLine("Loan application Saved!");
        }
    }
}
