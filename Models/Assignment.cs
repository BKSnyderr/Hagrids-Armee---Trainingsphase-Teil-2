namespace projekt_hagrid_teil2;

public class Assignment
{
    public Creature _creature { get; private set; }
    public Student _student { get; private set; }

    public Assignment(Creature creature, Student student)
    {
        _creature = creature;
        _student = student;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Student: {_student._name} from {_student._house}, Year: {_student._year}");
        Console.WriteLine($"Assigned Creature: {_creature._name} ({_creature._species}), Danger Level: {_creature._dangerLevel}, Age: {_creature._age}");
    }
}