using System;

public abstract class Place : IComparable<Place>
{
    public string Name { get; set; }
    public int Population { get; set; }

    public Place(string name, int population)
    {
        Name = name;
        Population = population;
    }

    public virtual void Show()
    {
        Console.WriteLine($"Назва: {Name}, Населення: {Population}");
    }

    public int CompareTo(Place other)
    {
        if (other == null) return 1;
        return this.Population.CompareTo(other.Population);
    }
}

public class Region : Place
{
    public int DistrictCount { get; set; }

    public Region(string name, int population, int districtCount) : base(name, population)
    {
        DistrictCount = districtCount;
    }

    public override void Show()
    {
        Console.WriteLine($"Область: {Name}, Населення: {Population}, Кількість районів: {DistrictCount}");
    }
}

public class City : Place
{
    public string MayorName { get; set; }

    public City(string name, int population, string mayorName) : base(name, population)
    {
        MayorName = mayorName;
    }

    public override void Show()
    {
        Console.WriteLine($"Місто: {Name}, Населення: {Population}, Мер: {MayorName}");
    }
}

public class Megapolis : City
{
    public int MetroStationsCount { get; set; }

    public Megapolis(string name, int population, string mayorName, int metroStationsCount)
        : base(name, population, mayorName)
    {
        MetroStationsCount = metroStationsCount;
    }

    public override void Show()
    {
        Console.WriteLine($"Мегаполіс: {Name}, Населення: {Population}, Мер: {MayorName}, Станцій метро: {MetroStationsCount}");
    }
}

class Program1
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Place[] places = new Place[]
        {
            new Region("Чернівецька", 890000, 3),
            new City("Львів", 720000, "Садовий"),
            new Megapolis("Київ", 2900000, "Кличко", 52),
            new Region("Київська", 1780000, 7),
            new City("Чернівці", 260000, "Клічук")
        };

        Array.Sort(places);

        Console.WriteLine("Відсортований масив за населенням:");
        foreach (var place in places)
        {
            place.Show();
        }
    }
}