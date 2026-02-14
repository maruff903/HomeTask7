

public class Student
{
    private string Fullname{get;set;}="";
    private int Age{get;set;}
    private int Grade{get;set;}

    public Student()
    {
        
    }
    public Student(string name,int age)
    {
        Fullname = name;
        Age = age;
    }
    public Student(string name, int age, int grade)
    {
        Fullname = name;
        Age = age;
        Grade = grade;
    }
    public void Study()
    {
        Console.Write($"{Fullname} is styding");
    }
    public  void SetGrade(int newGrade)
    {
        
    }
    public int GetGrade()
    {
        return Grade;
    }
}