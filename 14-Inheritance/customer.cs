//base class or parent class

public class customer
{
    public int ticketamount;

    public void showstiming()
    {
        Console.WriteLine("*****all todays shows*****");
    }

    public void getticketamount()
    {
        Console.WriteLine($"ticket amount:{ticketamount}");
    }
       
}