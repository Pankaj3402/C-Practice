public class Employee
{
    public string FirstName;
    public string LastName;

    public virtual void FullName()
    {
        Console.WriteLine($"full name : {FirstName} {LastName}");
    }


}