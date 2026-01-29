using System;

// This is the base class - everyone in the company is a Person
public abstract class Person
{
    private string name;
    private int age;
    private string title;

    public Person(string name, int age, string title)
    {
        this.name = name;
        this.age = age;
        this.title = title;
    }

    public string GetName() { return name; }
    public int GetAge() { return age; }
    public string GetTitle() { return title; }
}