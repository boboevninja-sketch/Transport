using System;
using System.Collections.Generic;
using System.Linq;
using Project.Employees;
using Project.Animals;
using Project.Payments;

class Program
{
    static void Main()
    {
     
        List<Employee> employees = new List<Employee>()
        {
            new Manager { Name="Ali", Salary=4000 },
            new Developer { Name="Vali", Salary=3500 },
            new Designer { Name="Sami", Salary=3000 }
        };

        Console.WriteLine("EMPLOYEES");

        foreach (var e in employees)
            Console.WriteLine($"{e.Name} -> {e.CalculateSalary()}");

        var maxEmployee = employees.OrderByDescending(x => x.CalculateSalary()).First();
        Console.WriteLine($"Max salary: {maxEmployee.Name}");

   
        List<Animal> animals = new List<Animal>()
        {
            new Dog { Name="Rex", Age=5 },
            new Cat { Name="Mimi", Age=2 },
            new Cow { Name="Burenka", Age=6 }
        };

        Console.WriteLine("\nANIMALS");

        foreach (var a in animals)
            a.MakeSound();

        var oldest = animals.OrderByDescending(x => x.Age).First();
        Console.WriteLine($"Oldest: {oldest.Name}");

    
        List<Payment> payments = new List<Payment>()
        {
            new CashPayment { Amount=50000 },
            new CardPayment { Amount=120000 },
            new OnlinePayment { Amount=200000 }
        };

        Console.WriteLine("\nPAYMENTS");

        foreach (var p in payments)
            p.Pay();

        var maxPayment = payments.OrderByDescending(x => x.Amount).First();
        Console.WriteLine($"Max payment: {maxPayment.Amount}");
    }
}
