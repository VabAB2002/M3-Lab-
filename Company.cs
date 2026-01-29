using System;
using System.Collections.Generic;

// The company holds everyone - 1 owner and 9 employees
public class Company
{
    private Owner owner;
    private List<Employee> employees;

    public Company()
    {
        employees = new List<Employee>();
    }

    public void SetOwner(Owner owner)
    {
        this.owner = owner;
    }

    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);
    }

    public Owner GetOwner()
    {
        return owner;
    }

    public List<Employee> GetEmployees()
    {
        return employees;
    }

    // Find someone by their name
    public Employee FindEmployee(string name)
    {
        foreach (var emp in employees)
        {
            if (emp.GetName() == name)
            {
                return emp;
            }
        }
        return null;
    }
}