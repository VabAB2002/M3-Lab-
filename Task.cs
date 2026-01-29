using System;

// Simple task class - just holds info about work that needs doing
public class Task
{
    private int id;
    private DateTime dueDate;
    private string description;

    public Task(int id, DateTime dueDate, string description)
    {
        this.id = id;
        this.dueDate = dueDate;
        this.description = description;
    }

    public int GetId() { return id; }
    public DateTime GetDueDate() { return dueDate; }
    public string GetDescription() { return description; }
}