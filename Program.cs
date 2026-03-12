using System.Security.Cryptography.X509Certificates;

namespace projekt_hagrid_teil2;

public class Program
{
    public static void Main()
    {
        List<Creature> creatures = new List<Creature>
        {
            new Creature("Fang", "Boarhound", 2, 5),
            new Creature("Norbert", "Norwegian Ridgeback", 8, 1),
            new Creature("Buckbeak", "Hippogriff", 6, 3),
            new Creature("Aragog", "Acromantula", 9, 10),
            new Creature("Fluffy", "Three-Headed Dog", 7, 4)
        };

        List<Student> students = new List<Student>
        {
            new Student("Harry Potter", "Gryffindor", 5),
            new Student("Ron Weasley", "Gryffindor", 5),
            new Student("Hermione Granger", "Gryffindor", 5),
            new Student("Neville Longbottom", "Gryffindor", 5),
            new Student("Luna Lovegood", "Ravenclaw", 5)
        };

        static void AssignCreature(Student student, Creature creature, List<Assignment> assignments)
        {
            Assignment newAssignment = new Assignment(creature, student);
            assignments.Add(newAssignment);
        }

        List<Assignment> assignments = new List<Assignment>();

        AssignCreature(students[0], creatures[0], assignments);
        AssignCreature(students[1], creatures[1], assignments);

        assignments[0].PrintInfo();
        Console.WriteLine();
        assignments[1].PrintInfo();
        
    }
    
}