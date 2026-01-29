using System;
using System.Collections.Generic;

// Craig is the owner - he runs everything but isn't considered an employee
public class Owner : Person
{
    private Person helper; // who helps when owner is out of town

    public Owner(string name, int age) : base(name, age, "Owner")
    {
        this.helper = null;
    }

    // This is the owner's main job - sending messages to employees
    private void Send(string message, List<Employee> recipients)
    {
        Console.WriteLine($"{GetName()} is sending: \"{message}\"");
        foreach (var emp in recipients)
        {
            Console.WriteLine($"  -> {emp.GetName()} got the message");
        }
    }

    // Anyone can call this to send messages
    public void SendMessage(string message, List<Employee> recipients)
    {
        if (helper != null)
        {
            // Owner is out of town, let helper do it
            Console.WriteLine($"{GetName()} is away, asking {helper.GetName()} to send the message");
            
            if (helper is Manager)
            {
                ((Manager)helper).SendMessage(message, recipients);
            }
            else if (helper is Accountant)
            {
                ((Accountant)helper).SendMessage(message, recipients);
            }
        }
        else
        {
            // Owner does it himself
            Send(message, recipients);
        }
    }

    // Owner can also help managers with evaluations
    public void EvaluateEmployee(Employee employee, int score)
    {
        Console.WriteLine($"{GetName()} evaluated {employee.GetName()}: score = {score}");
    }

    public void DelegateSendingTo(Person helper)
    {
        this.helper = helper;
    }
}