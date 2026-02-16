public class FullTimeEmployee : Employee
{
    public int YearlyPackage;

    public override void FullName()
    {
        Console.WriteLine($"fullname : {FirstName} {LastName}: fulltime {YearlyPackage}");
    }
}
