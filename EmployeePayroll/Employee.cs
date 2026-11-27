using System;

// ------------------------------------------------------------------
// Employee.cs
// BASE CLASS: The common parent of every employee type.
// INHERITANCE: FullTimeEmployee, PartTimeEmployee and ContractEmployee
// will INHERIT (reuse) Id, Name, BasicPay and the common behaviour
// written here, instead of writing the same code three times.
// The class is 'abstract' - it cannot be instantiated directly, because
// a "general employee" has no meaningful salary rule of its own.
// ------------------------------------------------------------------
namespace EmployeePayroll
{
    /// <summary>
    /// Base class for all employees. Implements IPayable, so every
    /// employee type is guaranteed to provide CalculateSalary() and
    /// GetPayDetails().
    /// </summary>
    public abstract class Employee : IPayable
    {
        // Common data of every employee (protected: visible to this
        // class and to derived classes, hidden from outside code).
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal BasicPay { get; set; }

        // CONSTRUCTOR: runs when an object is created with 'new'.
        // 'protected' means only derived classes may call it.
        protected Employee(int id, string name, decimal basicPay)
        {
            Id = id;
            Name = name;
            BasicPay = basicPay;
        }

        // ------------------------------------------------------------------
        // VIRTUAL METHOD: 'virtual' means "derived classes MAY replace
        // this implementation with their own (override)". The base rule
        // is simple: salary = basic pay. Each derived class overrides
        // it with its own salary rule. At run time, C# calls the
        // OVERRIDDEN version matching the REAL object type - this is
        // POLYMORPHISM (one call, many behaviours).
        // ------------------------------------------------------------------
        public virtual decimal CalculateSalary()
        {
            return BasicPay;
        }

        // Virtual method: derived classes extend the details text.
        public virtual string GetPayDetails()
        {
            return string.Format("ID: {0} | Name: {1} | Basic Pay: Rs. {2}",
                                 Id, Name, BasicPay);
        }

        // Common display method used by the menu - calls the virtual
        // methods, so the correct derived version runs automatically.
        public void DisplayPayroll()
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(GetPayDetails());
            Console.WriteLine("Net Salary: Rs. {0}", CalculateSalary());
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
