public class PartTimeEmployee : Employee
{
    public int HourlyWages;

    //method overriding
    public override void FullName()
    {
        Console.WriteLine($"full name : {FirstName} {LastName} : Part Time {HourlyWages} per hour");
    }
}

public class Contractor : PartTimeEmployee
{
    public int Percentage;

    public override void FullName()
    {
        Console.WriteLine($"full name : {FirstName} {LastName} : contractor :{HourlyWages}per hour {Percentage}");
    }
}
            
            
