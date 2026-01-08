using System;

struct Student
{
    public string Name;
    public string YearLevel;
    public int[] Grades;

    public double Average()
    {
        double sum = 0;
        for (int i = 0; i < Grades.Length; i++)
            sum += Grades[i];
        return sum / Grades.Length;
    }

    public void Display()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Year Level: " + YearLevel);
        Console.WriteLine("Average Grade: " + Average().ToString("F2"));
        Console.WriteLine("-----------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter number of students: ");
        int n = int.Parse(Console.ReadLine());
        Student[] students = new Student[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Enter details for Student {i + 1}:");
            Console.Write("Name: ");
            students[i].Name = Console.ReadLine();
            Console.Write("Year Level (Freshman, Sophomore, Junior, Senior): ");
            students[i].YearLevel = Console.ReadLine();

            students[i].Grades = new int[5];
            for (int j = 0; j < 5; j++)
            {
                Console.Write($"Grade for course {j + 1}: ");
                students[i].Grades[j] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine();
        }

        Console.WriteLine("Student Details:");
        Console.WriteLine("=================");
        for (int i = 0; i < n; i++)
        {
            students[i].Display();
        }

        int topIndex = 0;
        double topAverage = students[0].Average();
        for (int i = 1; i < n; i++)
        {
            double avg = students[i].Average();
            if (avg > topAverage)
            {
                topAverage = avg;
                topIndex = i;
            }
        }

        Console.WriteLine("Student with Highest Average:");
        Console.WriteLine("============================");
        students[topIndex].Display();
    }
}
