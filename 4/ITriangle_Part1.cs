using System;

public sealed partial class ITriangle
{
    private double a;
    private double b;
    private string color;

    public ITriangle(double a, double b, string color)
    {
        this.a = a;
        this.b = b;
        this.color = color;
    }

    public void Print()
    {
        Console.WriteLine($"Рівнобедрений трикутник: a={a}, b={b}, колір={color}");
    }
}