using System;
using System.Collections.Generic;

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Salary { get; set; }

    public virtual void Display()
    {
        Console.WriteLine($"ID: {Id}, Name: {Name}, Salary: {Salary}");
    }
}

class FullTimeEmployee : Employee
{
    public double Bonus { get; set; }

    public override void Display()
    {
        Console.WriteLine($"ID: {Id}, Name: {Name}, Salary: {Salary}, Bonus: {Bonus}");
    }
}

class Program
{
    static List<Employee> employees = new List<Employee>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n==== Employee Management ====");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. View Employees");
            Console.WriteLine("3. Delete Employee");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice: ");

            try
            {
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: AddEmployee(); break;
                    case 2: ViewEmployees(); break;
                    case 3: DeleteEmployee(); break;
                    case 4: return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
            catch
            {
                Console.WriteLine("Enter a valid number.");
            }
        }
    }

    static void AddEmployee()
    {
        try
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Salary: ");
            double salary = double.Parse(Console.ReadLine());

            var emp = new FullTimeEmployee
            {
                Id = id,
                Name = name,
                Salary = salary,
                Bonus = salary * 0.10
            };

            employees.Add(emp);
            Console.WriteLine("Employee added.");
        }
        catch
        {
            Console.WriteLine("Invalid input. Try again.");
        }
    }

    static void ViewEmployees()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees found.");
            return;
        }

        Console.WriteLine("\n--- Employee List ---");
        foreach (var emp in employees)
            emp.Display();
    }

    static void DeleteEmployee()
    {
        Console.Write("Enter ID to delete: ");
        int id = int.Parse(Console.ReadLine());

        var emp = employees.Find(e => e.Id == id);
        if (emp != null)
        {
            employees.Remove(emp);
            Console.WriteLine("Employee removed.");
        }
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }
}




