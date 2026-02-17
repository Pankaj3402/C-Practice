public class Customer
{
    private string FirstName;
    private string LastName;
    public Customer(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }
    private bool IsValid()
    {
        return !string.IsNullOrEmpty(FirstName) &&
        !string.IsNullOrEmpty(LastName);
    }
    public void Insert() // abstraction as it available outside
    {
        // encapuslated logic using IsValid() method
        if (IsValid())
        {
            Console.WriteLine("Customer inserted to database successfully");
        }
        else
        {
            Console.WriteLine("Invalid Customer Data");
        }
    }
}
