// ------------------------------------------------------------------
// FullTimeEmployee.cs
// INHERITANCE: ': Employee' means this class INHERITS everything from
// the Employee base class (Id, Name, BasicPay, DisplayPayroll) and
// ADDS its own data (HRA, DA). It also implements IBonusEligible.
// ': base(...)' calls the base-class constructor to set the common data.
// ------------------------------------------------------------------
namespace EmployeePayroll
{
    public class FullTimeEmployee : Employee, IBonusEligible
    {
        // House Rent Allowance = 20% of basic, Dearness Allowance = 10%.
        public decimal HRA { get { return BasicPay * 0.20m; } }
        public decimal DA { get { return BasicPay * 0.10m; } }

        public FullTimeEmployee(int id, string name, decimal basicPay)
            : base(id, name, basicPay)   // base constructor sets Id/Name/BasicPay
        {
        }

        // ------------------------------------------------------------------
        // OVERRIDE (POLYMORPHISM): replaces the base salary rule with the
        // full-time rule: Basic + HRA + DA. When payroll code calls
        // CalculateSalary() on an Employee reference holding a
        // FullTimeEmployee object, THIS version runs, not the base one.
        // ------------------------------------------------------------------
        public override decimal CalculateSalary()
        {
            return BasicPay + HRA + DA;
        }

        // Bonus is 5% of basic pay (from the IBonusEligible interface).
        public decimal CalculateBonus()
        {
            return BasicPay * 0.05m;
        }

        // Extend the base details with HRA, DA and bonus.
        public override string GetPayDetails()
        {
            return base.GetPayDetails()
                 + string.Format(" | HRA: Rs. {0} | DA: Rs. {1} | Bonus: Rs. {2}",
                                 HRA, DA, CalculateBonus());
        }
    }
}
