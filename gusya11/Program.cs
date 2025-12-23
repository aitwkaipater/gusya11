using System;

class University
{
    public const string Country = "Russia";
    public readonly int FoundedYear;

    public University(int year)
    {
        FoundedYear = year;
    }
}

class Program
{
    static void Main(string[] args)
    {
        University u = new University(1950);
        Console.WriteLine($"{University.Country}, {u.FoundedYear}");
    }
}
