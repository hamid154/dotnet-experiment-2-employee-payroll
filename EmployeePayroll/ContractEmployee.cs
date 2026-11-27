// ------------------------------------------------------------------
// ContractEmployee.cs
// INHERITANCE: inherits Id, Name and BasicPay from Employee.
// A contract employee is paid one fixed amount for the whole contract,
// so the OVERRIDE returns ContractAmount as the salary (POLYMORPHISM).
// ------------------------------------------------------------------
namespace EmployeePayroll
{
    public class ContractEmployee : Employee
    {
        public decimal ContractAmount { get; set; }
        public int ContractMonths { get; set; }

        public ContractEmployee(int id, string name, decimal contractAmount, int months)
            : base(id, name, 0)   // basic pay is 0; pay is the contract amount
        {
            ContractAmount = contractAmount;
            ContractMonths = months;
        }

        // OVERRIDE: contract salary rule (fixed contract amount).
        public override decimal CalculateSalary()
        {
            return ContractAmount;
        }

        public override string GetPayDetails()
        {
            return string.Format("ID: {0} | Name: {1} | Contract: Rs. {2} for {3} months",
                                 Id, Name, ContractAmount, ContractMonths);
        }
    }
}
