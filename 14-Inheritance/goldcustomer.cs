public class goldcustomer : customer
{
    public goldcustomer()
    {
        ticketamount = 300;
    }

    public void printticket()
    {
        Console.WriteLine("gold ticket printed");
    }
}