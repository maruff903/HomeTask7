using System.Reflection.Metadata;

namespace HomeTask;

public class User
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = "";
    public bool IsLoggedIn { get; set; }

    public void Login(string username, string password)
    {
        if (UserName == Password)
        {
            
            Console.WriteLine("User logged in successfully");
            return;
        }
        else
        {
            Console.WriteLine("Your password or username is incorrect");
        }
        UserName = username;
        Password = password;
    }
    public void Logout()
    {
      IsLoggedIn = false;
    }
    public string GetFulInfo()
    {
        return $"{FirstName}{LastName} - {IsLoggedIn}";
    }
}
