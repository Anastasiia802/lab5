using System;

public abstract class PhoneDirectoryEntry
{
    public string Address { get; set; }
    public string Phone { get; set; }

    public PhoneDirectoryEntry(string address, string phone)
    {
        Address = address;
        Phone = phone;
    }

    public abstract void Show();
    public abstract bool MatchesSurname(string surname);
}

public class PersonEntry : PhoneDirectoryEntry
{
    public string Surname { get; set; }

    public PersonEntry(string surname, string address, string phone) : base(address, phone)
    {
        Surname = surname;
    }

    public override void Show()
    {
        Console.WriteLine($"Персона: {Surname}, Адреса: {Address}, Телефон: {Phone}");
    }

    public override bool MatchesSurname(string surname)
    {
        return Surname.Equals(surname, StringComparison.OrdinalIgnoreCase);
    }
}

public class OrganizationEntry : PhoneDirectoryEntry
{
    public string Name { get; set; }
    public string Fax { get; set; }
    public string ContactPerson { get; set; }

    public OrganizationEntry(string name, string address, string phone, string fax, string contactPerson)
        : base(address, phone)
    {
        Name = name;
        Fax = fax;
        ContactPerson = contactPerson;
    }

    public override void Show()
    {
        Console.WriteLine($"Організація: {Name}, Контактна особа: {ContactPerson}, Телефон: {Phone}, Факс: {Fax}");
    }

    public override bool MatchesSurname(string surname)
    {
        return ContactPerson.Contains(surname, StringComparison.OrdinalIgnoreCase);
    }
}

public class FriendEntry : PersonEntry
{
    public DateTime BirthDate { get; set; }

    public FriendEntry(string surname, string address, string phone, DateTime birthDate)
        : base(surname, address, phone)
    {
        BirthDate = birthDate;
    }

    public override void Show()
    {
        Console.WriteLine($"Друг: {Surname}, Адреса: {Address}, Телефон: {Phone}, Дата народження: {BirthDate.ToShortDateString()}");
    }
}

class Program3
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        PhoneDirectoryEntry[] directory = new PhoneDirectoryEntry[]
        {
            new PersonEntry("Іваненко", "вул. Головна, 1", "0501234567"),
            new OrganizationEntry("ТОВ Ромашка", "вул. Садова, 5", "0441112233", "0441112234", "Петренко І.В."),
            new FriendEntry("Сидоренко", "вул. Франка, 12", "0679876543", new DateTime(1995, 5, 20)),
            new PersonEntry("Петренко", "вул. Миру, 8", "0635554433")
        };

        Console.WriteLine("--- Вся база ---");
        foreach (var entry in directory)
        {
            entry.Show();
        }

        string searchTarget = "Петренко";
        Console.WriteLine($"\n--- Пошук за прізвищем: {searchTarget} ---");

        bool found = false;
        foreach (var entry in directory)
        {
            if (entry.MatchesSurname(searchTarget))
            {
                entry.Show();
                found = true;
            }
        }

        if (!found) Console.WriteLine("Записів не знайдено.");
    }
}