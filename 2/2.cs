using System;

public abstract class Place2
{
    public string Name { get; set; }
    public int Population { get; set; }

    public Place2() { Name = "Невідомо"; Population = 0; }
    public Place2(string name) { Name = name; Population = 0; }
    public Place2(string name, int population) { Name = name; Population = population; }

    ~Place2() { Console.WriteLine($"Деструктор Place: {Name}"); }

    public virtual void Show() { Console.WriteLine($"Назва: {Name}, Населення: {Population}"); }
}

public class Region2 : Place2
{
    public int DistrictCount { get; set; }

    public Region2() : base() { DistrictCount = 0; }
    public Region2(string name) : base(name) { DistrictCount = 0; }
    public Region2(string name, int population, int districtCount) : base(name, population) { DistrictCount = districtCount; }

    ~Region2() { Console.WriteLine($"Деструктор Region: {Name}"); }

    public override void Show() { Console.WriteLine($"Область: {Name}"); }
}

public class City2 : Place2
{
    public string MayorName { get; set; }

    public City2() : base() { MayorName = "Немає"; }
    public City2(string name) : base(name) { MayorName = "Немає"; }
    public City2(string name, int population, string mayorName) : base(name, population) { MayorName = mayorName; }

    ~City2() { Console.WriteLine($"Деструктор City: {Name}"); }

    public override void Show() { Console.WriteLine($"Місто: {Name}"); }
}

public class Megapolis2 : City2
{
    public int MetroStationsCount { get; set; }

    public Megapolis2() : base() { MetroStationsCount = 0; }
    public Megapolis2(string name) : base(name) { MetroStationsCount = 0; }
    public Megapolis2(string name, int population, string mayorName, int metroStations)
        : base(name, population, mayorName) { MetroStationsCount = metroStations; }

    ~Megapolis2() { Console.WriteLine($"Деструктор Megapolis: {Name}"); }

    public override void Show() { Console.WriteLine($"Мегаполіс: {Name}"); }
}

class Program2
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        CreateObjects();

        GC.Collect();
        GC.WaitForPendingFinalizers();

        Console.WriteLine("Кінець програми.");
    }

    static void CreateObjects()
    {
        Region2 r1 = new Region2();
        Region2 r2 = new Region2("Одеська");
        Region2 r3 = new Region2("Львівська", 2500000, 7);

        City2 c1 = new City2();
        City2 c2 = new City2("Харків");
        City2 c3 = new City2("Одеса", 1000000, "Труханов");

        Megapolis2 m1 = new Megapolis2();
        Megapolis2 m2 = new Megapolis2("Токіо");
        Megapolis2 m3 = new Megapolis2("Лондон", 8900000, "Хан", 270);

        Place2[] arr = { r3, c3, m3 };
        foreach (var p in arr) p.Show();
    }
}