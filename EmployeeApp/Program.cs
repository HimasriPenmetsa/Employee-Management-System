using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
}

class Program
{
    static List<Employee> employees = new List<Employee>();
    static int nextId = 1;
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== Employee Management System =====");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. View Employees");
            Console.WriteLine("3. Update Employee");
            Console.WriteLine("4. Delete Employee");
            Console.WriteLine("5. Search Employee");
            Console.WriteLine("6. Exit");

            Console.Write("Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input! Enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1: AddEmployee(); break;
                case 2: ViewEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: DeleteEmployee(); break;
                case 5: SearchEmployee(); break;
                case 6: return;
                default: Console.WriteLine("Invalid choice"); break;
            }
        }
    }

    static void AddEmployee()
    {
        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty!");
            return;
        }

        employees.Add(new Employee { Id = nextId, Name = name });
        Console.WriteLine($"Employee Added with ID: {nextId}");

        nextId++;
    }

    static void ViewEmployees()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees found.");
            return;
        }

        foreach (var emp in employees.OrderBy(e => e.Id))
        {
            Console.WriteLine($"ID: {emp.Id} | Name: {emp.Name}");
        }
        Console.WriteLine($"Total Employees: {employees.Count}");
    }

    static void UpdateEmployee()
    {
        Console.Write("Enter ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid input!");
            return;
        }

        foreach (var emp in employees)
        {
            if (emp.Id == id)
            {
                Console.Write("Enter new name: ");
                string newName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(newName))
                {
                    Console.WriteLine("Name cannot be empty!");
                    return;
                }

                emp.Name = newName;
                Console.WriteLine("Employee Updated!");
                return;
            }
        }

        Console.WriteLine("Employee not found.");
    }

    static void DeleteEmployee()
    {
        Console.Write("Enter ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid input!");
            return;
        }

        int removed = employees.RemoveAll(e => e.Id == id);

        if (removed > 0)
            Console.WriteLine("Employee Deleted!");
        else
            Console.WriteLine("Employee not found.");
    }

    static void SearchEmployee()
    {
        Console.Write("Enter ID to search: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid input!");
            return;
        }

        foreach (var emp in employees)
        {
            if (emp.Id == id)
            {
                Console.WriteLine($"Found: ID: {emp.Id} | Name: {emp.Name}");
                return;
            }
        }

        Console.WriteLine("Employee not found.");
    }
}