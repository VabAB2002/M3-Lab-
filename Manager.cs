using System;
using System.Collections.Generic;

// Managers evaluate other employees and can send messages
public class Manager : Employee
{
    private Person helper; // who helps when manager is busy

    public Manager(string name, int age) : base(name, age, "Manager", 50000)
    {
        this.helper = null;
    }

    // Manager's main job - evaluate people's performance
    private void Evaluate(Employee employee, int score)
    {
        Console.WriteLine($"{GetName()} evaluated {employee.GetName()}: score = {score}");
    }

    // Public way to do evaluations
    public void EvaluateEmployee(Employee employee, int score)
    {
        if (helper != null)
        {
            // Manager is busy, get help
            Console.WriteLine($"{GetName()} is busy, asking {helper.GetName()} to evaluate instead");
            
            if (helper is Owner)
            {
                ((Owner)helper).EvaluateEmployee(employee, score);
            }
            else if (helper is Manager)
            {
                ((Manager)helper).EvaluateEmployee(employee, score);
            }
        }
        else
        {
            // Manager does it himself
            Evaluate(employee, score);
        }
    }

    // Managers can also send messages when helping the owner
    public void SendMessage(string message, List<Employee> recipients)
    {
        Console.WriteLine($"{GetName()} is sending: \"{message}\"");
        foreach (var emp in recipients)
        {
            Console.WriteLine($"  -> {emp.GetName()} got the message");
        }
    }

    // Managers can help blacksmiths with tasks
    public void PerformTask(Task task)
    {
        Console.WriteLine($"{GetName()} is helping with task #{task.GetId()}: {task.GetDescription()}");
    }

    public void DelegateEvaluationTo(Person helper)
    {
        this.helper = helper;
    }
}