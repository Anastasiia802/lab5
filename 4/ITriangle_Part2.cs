using System;

public sealed partial class ITriangle
{
    public object this[int i]
    {
        get
        {
            if (i == 0) return a;
            if (i == 1) return b;
            if (i == 2) return color;
            throw new Exception("Невірний індекс");
        }
        set
        {
            if (i == 0) a = Convert.ToDouble(value);
            else if (i == 1) b = Convert.ToDouble(value);
            else if (i == 2) color = Convert.ToString(value);
            else throw new Exception("Невірний індекс");
        }
    }

    public static ITriangle operator ++(ITriangle t) => new ITriangle(t.a + 1, t.b + 1, t.color);

    public static ITriangle operator --(ITriangle t) => new ITriangle(t.a - 1, t.b - 1, t.color);

    public static bool operator true(ITriangle t) => (t.a > 0 && t.b > 0 && 2 * t.a > t.b);

    public static bool operator false(ITriangle t) => !(t.a > 0 && t.b > 0 && 2 * t.a > t.b);

    public static ITriangle operator *(ITriangle t, double scalar) => new ITriangle(t.a * scalar, t.b * scalar, t.color);

    public static implicit operator string(ITriangle t) => $"{t.a};{t.b};{t.color}";

    public static implicit operator ITriangle(string s)
    {
        var parts = s.Split(';');
        return new ITriangle(double.Parse(parts[0]), double.Parse(parts[1]), parts[2]);
    }
}