using System;

// Employees are people who work at the company and get paid
public abstract class Employee : Person
{
    private decimal salary;

    public Employee(string name, int age, string title, decimal salary) 
        : base(name, age, title)
    {
        this.salary = salary;
    }

    public decimal GetSalary() { return salary; }
    public void SetSalary(decimal amount) { this.salary = amount; }
}