
public class student
{
    public string firstname; 
    public string lastname;

    public student (string firstname, string lastname)
    {
        this.firstname = firstname;
        this.lastname = lastname;
        this.print();
    }

    public void print()
    {
        Console.WriteLine($"full name : {firstname} {lastname}");
    }
}