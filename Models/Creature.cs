namespace projekt_hagrid_teil2;

public class Creature
{
    public string _name{ get; private set; }
    public string _species{ get; private set; }
    public int _dangerLevel{ get; private set; }
    public int _age{ get; private set; }

    public Creature(string name, string species, int dangerLevel, int age)
    {
        _name = name;
        _species = species;
        _dangerLevel = dangerLevel;
        _age = age;
    }

public void PrintInfo()
    {
        Console.WriteLine($"Name: {_name}");
        Console.WriteLine($"Species: {_species}");
        Console.WriteLine($"Danger Level: {_dangerLevel}");
        Console.WriteLine($"Age: {_age}");
    }
}