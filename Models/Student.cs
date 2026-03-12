namespace projekt_hagrid_teil2;

public class Student
{
    public string _name{ get; private set; }
    public string _house{ get; private set; }
    public int _year{ get; private set; }

    public Student(string name, string house, int year)
    {
        _name = name;
        _house = house;
        _year = year;
    }
}