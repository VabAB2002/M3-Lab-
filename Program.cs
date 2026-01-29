using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Let's build the company
        Company xyz = new Company();

        // Create the owner
        Owner craig = new Owner("Craig", 45);
        xyz.SetOwner(craig);

        // Create the 2 managers
        Manager john = new Manager("John", 35);
        Manager mary = new Manager("Mary", 32);

        // Create the 2 accountants
        Accountant jane = new Accountant("Jane", 30);
        Accountant joe = new Accountant("Joe", 28);

        // Create the 5 blacksmiths
        Blacksmith jack = new Blacksmith("Jack", 25);
        Blacksmith katie = new Blacksmith("Katie", 27);
        Blacksmith amy = new Blacksmith("Amy", 24);
        Blacksmith lin = new Blacksmith("Lin", 26);
        Blacksmith greg = new Blacksmith("Greg", 29);

        // Add everyone to the company
        xyz.AddEmployee(john);
        xyz.AddEmployee(mary);
        xyz.AddEmployee(jane);
        xyz.AddEmployee(joe);
        xyz.AddEmployee(jack);
        xyz.AddEmployee(katie);
        xyz.AddEmployee(amy);
        xyz.AddEmployee(lin);
        xyz.AddEmployee(greg);

        Console.WriteLine("========================================");
        Console.WriteLine("   XYZ Company - Lab 3 Test Scenarios");
        Console.WriteLine("========================================\n");

        // Test 1: Craig sends a message to 3 people
        Console.WriteLine(">>> Scenario 1: Craig sends 'Good Job' to John, Jane, and Jack");
        Console.WriteLine();
        List<Employee> whoGetsMessage = new List<Employee> { john, jane, jack };
        craig.SendMessage("Good Job", whoGetsMessage);
        Console.WriteLine();

        // Test 2: Greg does his task and helps Amy with hers
        Console.WriteLine(">>> Scenario 2: Greg does his own task AND helps Amy");
        Console.WriteLine();
        Task gregsTask = new Task(1, DateTime.Now.AddDays(7), "Forge iron tools");
        Task amysTask = new Task(2, DateTime.Now.AddDays(5), "Repair equipment");
        greg.DelegateTaskTo(amy);  // Amy is who he's helping
        greg.PerformTasks(gregsTask, amysTask);
        Console.WriteLine();

        // Test 3: Jane increases Greg's pay and helps Lin with a task
        Console.WriteLine(">>> Scenario 3: Jane gives Greg a raise and helps Lin");
        Console.WriteLine();
        Console.WriteLine($"Greg's current pay: ${greg.GetSalary()}");
        jane.UpdateEmployeeSalary(greg, 1000);
        Task linsTask = new Task(3, DateTime.Now.AddDays(3), "Sharpen blades");
        jane.PerformTask(linsTask);
        Console.WriteLine();

        // Test 4: Normal day - managers evaluate blacksmiths
        Console.WriteLine(">>> Scenario 4: Regular evaluations");
        Console.WriteLine();
        john.EvaluateEmployee(jack, 4);
        mary.EvaluateEmployee(katie, 5);
        Console.WriteLine();

        // Test 5: John goes out of town, Craig covers for him
        Console.WriteLine(">>> Scenario 5: John is out of town, Craig steps in");
        Console.WriteLine();
        john.DelegateEvaluationTo(craig);  // John asks Craig to help
        john.EvaluateEmployee(jack, 4);    // This will actually be done by Craig
        mary.EvaluateEmployee(katie, 5);   // Mary still does her own
        Console.WriteLine();

        Console.WriteLine("========================================");
        Console.WriteLine("   All tests done!");
        Console.WriteLine("========================================");
    }
}