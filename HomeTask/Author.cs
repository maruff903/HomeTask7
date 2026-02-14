namespace HomeTask;

public class Author
{
    string _name { get; set; } = "";
    int _age { get; set; }
    string _nationality { get; set; } = "";

    public Author()
    {

    }

    public Author(string name, int age)
    {
        _name = name;
        _age = age;

    }
    public Author(string name, int age, string nationality)
    {
        _name = name;
        _age = age;
        _nationality = nationality;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetAge()
    {
        return _age;
    }

    public string GetNationality()
    {
        return _nationality;
    }

    public void Introduce()
    {
        Console.WriteLine($"My name is {_name}. I am {_age} years old. I am from {_nationality}.");
    }

    public void CelebrateBirthday()
    {
        _age++;
    }

}
