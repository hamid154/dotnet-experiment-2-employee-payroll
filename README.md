# Experiment 2 — Employee Payroll System

Design Employee Payroll System using **Inheritance, Interface & Polymorphism** (.NET Technologies, 01CE1523).

## Concepts used
- **Inheritance** — `FullTimeEmployee`, `PartTimeEmployee`, `ContractEmployee` inherit from the abstract base class `Employee` (Id, Name, BasicPay).
- **Interface** — `IPayable` (`CalculateSalary()`, `GetPayDetails()`) implemented by `Employee`; `IBonusEligible` (`CalculateBonus()`) implemented only by `FullTimeEmployee`.
- **Polymorphism** — `CalculateSalary()` is `virtual` in `Employee` and `override`n in each derived class; one `List<Employee>` holds all types and one call runs the correct salary rule per object.

## Salary rules
| Type | Rule |
|---|---|
| Full-Time | Basic + HRA (20%) + DA (10%); bonus 5% of basic |
| Part-Time | HourlyRate x HoursWorked |
| Contract | Fixed ContractAmount |

## Run
```bash
dotnet run --project EmployeePayroll
```
Menu: 1 Add Employee, 2 Display All Payroll, 3 Search by Id, 4 Exit.

## Files
- `EmployeePayroll/Employee.cs` — abstract base class
- `EmployeePayroll/IPayable.cs` — interfaces `IPayable`, `IBonusEligible`
- `EmployeePayroll/FullTimeEmployee.cs`, `PartTimeEmployee.cs`, `ContractEmployee.cs`
- `EmployeePayroll/Program.cs` — menu-driven payroll
- `screenshots/terminal-output.png` — real run output
