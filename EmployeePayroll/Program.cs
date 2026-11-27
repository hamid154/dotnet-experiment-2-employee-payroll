using System;
using System.Collections.Generic;

// ------------------------------------------------------------------
// Program.cs - Menu-driven Employee Payroll System.
// POLYMORPHISM IN ACTION: the list below stores 'Employee' references,
// but the objects inside are FullTimeEmployee, PartTimeEmployee and
// ContractEmployee. One single call - emp.CalculateSalary() - runs a
// DIFFERENT salary rule for each object type at run time. The payroll
// code never needs to know which type an employee is; the correct
// overridden method is chosen automatically (dynamic dispatch).
// ------------------------------------------------------------------
namespace EmployeePayroll
{
    class Program
    {
        static void Main(string[] args)
        {
            // One list of the BASE type holds objects of ALL derived types.
            List<Employee> employees = new List<Employee>();

            // Seed data: one object of each employee type.
            employees.Add(new FullTimeEmployee(101, "Rahul Verma", 50000m));
            employees.Add(new PartTimeEmployee(102, "Priya Patel", 400m, 80));
            employees.Add(new ContractEmployee(103, "Amit Kumar", 120000m, 6));

            int choice;
            do
            {
                Console.WriteLine();
                Console.WriteLine("===== EMPLOYEE PAYROLL SYSTEM =====");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Display All Payroll");
                Console.WriteLine("3. Search Employee by Id");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");

                // TryParse avoids a crash on non-number input.
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input! Please enter a number 1-4.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddEmployee(employees);
                        break;
                    case 2:
                        DisplayAll(employees);
                        break;
                    case 3:
                        SearchEmployee(employees);
                        break;
                    case 4:
                        Console.WriteLine("Total employees: {0}", employees.Count);
                        Console.WriteLine("Exiting... Thank you!");
                        break;
                    default:
                        Console.WriteLine("Wrong choice! Please enter 1 to 4.");
                        break;
                }
            } while (choice != 4);
        }

        // Creates the right derived object from the user's type choice.
        static void AddEmployee(List<Employee> employees)
        {
            Console.WriteLine("Employee type: 1-Full Time, 2-Part Time, 3-Contract");
            Console.Write("Enter type: ");
            int type = int.TryParse(Console.ReadLine(), out int t) ? t : 0;

            Console.Write("Enter Id: ");
            int id = int.TryParse(Console.ReadLine(), out int i) ? i : 0;
            Console.Write("Enter Name: ");
            string name = Console.ReadLine() ?? "";

            switch (type)
            {
                case 1:
                    Console.Write("Enter Basic Pay: ");
                    decimal basic = decimal.TryParse(Console.ReadLine(), out decimal b) ? b : 0;
                    employees.Add(new FullTimeEmployee(id, name, basic));
                    break;
                case 2:
                    Console.Write("Enter Hourly Rate: ");
                    decimal rate = decimal.TryParse(Console.ReadLine(), out decimal r) ? r : 0;
                    Console.Write("Enter Hours Worked: ");
                    int hours = int.TryParse(Console.ReadLine(), out int h) ? h : 0;
                    employees.Add(new PartTimeEmployee(id, name, rate, hours));
                    break;
                case 3:
                    Console.Write("Enter Contract Amount: ");
                    decimal amt = decimal.TryParse(Console.ReadLine(), out decimal a) ? a : 0;
                    Console.Write("Enter Contract Months: ");
                    int months = int.TryParse(Console.ReadLine(), out int m) ? m : 0;
                    employees.Add(new ContractEmployee(id, name, amt, months));
                    break;
                default:
                    Console.WriteLine("Invalid employee type!");
                    return;
            }
            Console.WriteLine("Employee added successfully!");
        }

        // POLYMORPHISM: the same loop calls CalculateSalary() on every
        // employee, but each object runs its OWN salary rule.
        static void DisplayAll(List<Employee> employees)
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
                return;
            }
            Console.WriteLine("\n--- Payroll of All Employees ---");
            decimal total = 0;
            foreach (Employee emp in employees)
            {
                emp.DisplayPayroll();          // virtual call - correct version runs
                total += emp.CalculateSalary();
            }
            Console.WriteLine("Total Payroll: Rs. {0}", total);
        }

        // Search by Id through the base-class list.
        static void SearchEmployee(List<Employee> employees)
        {
            Console.Write("Enter Id to search: ");
            int id = int.TryParse(Console.ReadLine(), out int i) ? i : 0;
            foreach (Employee emp in employees)
            {
                if (emp.Id == id)
                {
                    Console.WriteLine("\nEmployee found:");
                    emp.DisplayPayroll();
                    return;
                }
            }
            Console.WriteLine("No employee found with Id {0}.", id);
        }
    }
}
