using System;

class Program4
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        ITriangle triangle = new ITriangle(5.0, 6.0, "Червоний");
        triangle.Print();

        triangle++;
        Console.WriteLine("Після інхременту:");
        triangle.Print();

        if (triangle)
        {
            Console.WriteLine("Такий трикутник існує.");
        }

        string stringRepresentation = triangle;
        Console.WriteLine($"Перетворення в рядок: {stringRepresentation}");
    }
}