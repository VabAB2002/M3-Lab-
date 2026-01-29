using System;
using System.Collections.Generic;

// Accountants handle money stuff - they can update salaries
public class Accountant : Employee
{
    private Accountant helper; // only other accountants can help with money

    public Accountant(string name, int age) : base(name, age, "Accountant", 45000)
    {
        this.helper = null;
    }

    // Accountant's main job - update someone's salary
    private void Update(Employee employee, decimal amount)
    {
        decimal oldPay = employee.GetSalary();
        decimal newPay = oldPay + amount;
        employee.SetSalary(newPay);
        Console.WriteLine($"{GetName()} increased {employee.GetName()}'s salary by ${amount}");
        Console.WriteLine($"  Old salary: ${oldPay} -> New salary: ${newPay}");
    }

    // Public way to update salaries
    public void UpdateEmployeeSalary(Employee employee, decimal amount)
    {
        if (helper != null)
        {
            // Accountant is busy, another accountant helps
            Console.WriteLine($"{GetName()} is busy, asking {helper.GetName()} to do the update");
            helper.UpdateEmployeeSalary(employee, amount);
        }
        else
        {
            // Accountant does it themselves
            Update(employee, amount);
        }
    }

    // Accountants can send messages when helping owner
    public void SendMessage(string message, List<Employee> recipients)
    {
        Console.WriteLine($"{GetName()} is sending: \"{message}\"");
        foreach (var emp in recipients)
        {
            Console.WriteLine($"  -> {emp.GetName()} got the message");
        }
    }

    // Accountants can help blacksmiths with tasks
    public void PerformTask(Task task)
    {
        Console.WriteLine($"{GetName()} is helping with task #{task.GetId()}: {task.GetDescription()}");
    }

    public void DelegateUpdateTo(Accountant helper)
    {
        this.helper = helper;
    }
}