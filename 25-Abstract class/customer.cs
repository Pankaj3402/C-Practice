public abstract class Customer
{
    public void ShowsTimings()
    {
        Console.WriteLine("** ALL SHOWS **");
    }
    public abstract void PrintTicket();
    public static void Print()
    {
        Console.WriteLine("Static Print Method Callled");
    }
}
public class SilverCustomer : Customer
{
    public override void PrintTicket()
    {
        Console.WriteLine("Silver Ticket Printed");
    }
}
public class GoldCustomer : Customer
{
    public override void PrintTicket()
    {
        Console.WriteLine("Gold Ticket Printed");
    }
}
