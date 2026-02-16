//child class/derived class

public class silvercustomer : customer //inheritance
{
    public silvercustomer()
    {
        ticketamount = 150;
    }

    public void printticket()
    {
        Console.WriteLine("silver ticket printed");
    }
}