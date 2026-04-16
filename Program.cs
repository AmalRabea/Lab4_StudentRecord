using System;

class Student
{
    private string name;
    private int id;
    private double gpa;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public double GPA
    {
        get { return gpa; }
        set
        {
            if (value >= 0 && value <= 4)
                gpa = value;
            else
                Console.WriteLine("Invalid GPA! Must be between 0 and 4.");
        }
    }

    public void DisplayRecord()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("ID: " + id);
        Console.WriteLine("GPA: " + gpa);
        Console.WriteLine("-------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student s1 = new Student();
        s1.Name = "Ahmad";
        s1.Id = 101;
        s1.GPA = 3.5;

        Student s2 = new Student();
        s2.Name = "Lina";
        s2.Id = 102;
        s2.GPA = 5.0; // غلط

        s1.DisplayRecord();
        s2.DisplayRecord();
    }
}
