using System;

// Blacksmiths do the actual work - they perform tasks
public class Blacksmith : Employee
{
    private Employee helper; // any employee can help with tasks

    public Blacksmith(string name, int age) : base(name, age, "Blacksmith", 35000)
    {
        this.helper = null;
    }

    // Blacksmith's main job - do the actual work
    private void Perform(Task task)
    {
        Console.WriteLine($"{GetName()} finished task #{task.GetId()}: {task.GetDescription()}");
    }

    // Do one task
    public void PerformTask(Task task)
    {
        Perform(task);
    }

    // Do your own task AND help someone else (like scenario 2)
    public void PerformTasks(Task myTask, Task helpingWithTask)
    {
        // First, do my own work
        Perform(myTask);
        
        // Then help with another task
        if (helper != null)
        {
            Console.WriteLine($"{GetName()} is also helping {helper.GetName()} with their task");
            
            if (helper is Manager)
            {
                ((Manager)helper).PerformTask(helpingWithTask);
            }
            else if (helper is Accountant)
            {
                ((Accountant)helper).PerformTask(helpingWithTask);
            }
            else if (helper is Blacksmith)
            {
                ((Blacksmith)helper).PerformTask(helpingWithTask);
            }
        }
    }

    public void DelegateTaskTo(Employee helper)
    {
        this.helper = helper;
    }
}