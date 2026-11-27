// ------------------------------------------------------------------
// PartTimeEmployee.cs
// INHERITANCE: inherits Id, Name and BasicPay from Employee.
// A part-time employee is paid by the hour, so BasicPay is not used
// directly - salary = HourlyRate x HoursWorked. The OVERRIDE replaces
// the base salary rule with this hourly rule (POLYMORPHISM).
// ------------------------------------------------------------------
namespace EmployeePayroll
{
    public class PartTimeEmployee : Employee
    {
        public decimal HourlyRate { get; set; }
        public int HoursWorked { get; set; }

        public PartTimeEmployee(int id, string name, decimal hourlyRate, int hoursWorked)
            : base(id, name, 0)   // basic pay is 0; pay is fully hourly
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        // OVERRIDE: part-time salary rule (hourly rate x hours worked).
        public override decimal CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }

        public override string GetPayDetails()
        {
            return string.Format("ID: {0} | Name: {1} | Hourly Rate: Rs. {2} | Hours: {3}",
                                 Id, Name, HourlyRate, HoursWorked);
        }
    }
}
