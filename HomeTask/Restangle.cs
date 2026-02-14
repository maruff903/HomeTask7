namespace HomeTask;

public class Restangle
{
    public int Width{get;set;}
    public int Height{get;set;}
    public string Color{get;set;}= "";

    public Restangle(int widht,int height)
    {
        Width = widht;
        Height = height;
    }

    public int GetArea()
    {
        return Width * Height;
    }
    public int GetPerimeter()
    {
        return (Width + Height) * 2;
    }
}
