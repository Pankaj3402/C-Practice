public class platinumcustomer : customer
{
    public platinumcustomer()
    {
        ticketamount = 400;
    }

    public void printticket()
    {
        Console.WriteLine("platinum ticket printed");
    }
}