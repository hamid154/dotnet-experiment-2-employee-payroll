// ------------------------------------------------------------------
// IPayable.cs
// INTERFACE: An interface is a contract - it only declares WHAT a class
// must do, never HOW. It contains only method signatures, no body and
// no fields. Any class that implements IPayable PROMISES to provide
// these methods. This is how C# achieves "multiple inheritance of type":
// a class can inherit from only ONE base class, but can implement MANY
// interfaces. Here every employee type must be "payable", so the payroll
// code can treat them all uniformly through this interface.
// ------------------------------------------------------------------
namespace EmployeePayroll
{
    /// <summary>
    /// Every payable employee must be able to calculate its salary
    /// and return its pay details as text.
    /// </summary>
    public interface IPayable
    {
        decimal CalculateSalary();      // monthly salary for this employee
        string GetPayDetails();         // one-line summary of the pay
    }

    /// <summary>
    /// Second interface: only some employees (full-time) earn a bonus.
    /// A class implements it only when it really offers a bonus - this
    /// is called the Interface Segregation Principle.
    /// </summary>
    public interface IBonusEligible
    {
        decimal CalculateBonus();       // yearly bonus amount
    }
}
