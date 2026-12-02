using System;
using System.Collections.Generic;

class Employee
{
    public string Name { get; set; }
    public decimal BaseSalary { get; set; }

    public Employee(string name, decimal baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    public virtual decimal CalculateMonthlySalary()
    {
        return BaseSalary;
    }
}

class Manager : Employee
{
    public decimal Bonus { get; set; }

    public Manager(string name, decimal baseSalary, decimal bonus)
        : base(name, baseSalary)
    {
        Bonus = bonus;
    }

    public override decimal CalculateMonthlySalary()
    {
        return BaseSalary + Bonus;
    }
}

class Developer : Employee
{
    public int LinesOfCodeWritten { get; set; }

    public Developer(string name, decimal baseSalary, int linesOfCodeWritten)
        : base(name, baseSalary)
    {
        LinesOfCodeWritten = linesOfCodeWritten;
    }

    public override decimal CalculateMonthlySalary()
    {
        decimal bonus = LinesOfCodeWritten * 0.5m;
        return BaseSalary + bonus;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Расчет заработной платы ---");

        List<Employee> employees = new List<Employee>
        {
            new Manager("Менеджер Иван Петров", 100000, 5000),
            new Developer("Разработчик Анна Сидорова", 90000, 10500),
            new Manager("Менеджер Олег Васильев", 120000, 10000)
        };

        foreach (Employee emp in employees)
        {
            Console.WriteLine($"Зарплата для {emp.Name}: {emp.CalculateMonthlySalary()}");
        }
    }
}