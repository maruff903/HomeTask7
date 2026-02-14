

public class Teacher
{
    private string FullName{get;set;}="";
    private string Subject{get;set;}="";
    private int Experience{get;set;}

    public Teacher(){}

    public Teacher(string name,string subject)
    {
        FullName = name;
        Subject = subject;

    }
    public Teacher(string name,string subject,int experience)
    {
        FullName = name;
        Subject = subject;
        Experience = experience;
    }

    public string Teach()
    {
        return $"{FullName} is teaching{Subject}";
    }

    public void SetExperience(int years)
    {
        Experience = years;
    }
    public int GetExperience()
    {
        return Experience;
    }
}