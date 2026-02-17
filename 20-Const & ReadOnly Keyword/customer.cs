public class customer
{
    public string firstname;
    public string lastname;

    public const string Nationality = "indian"; //it is constant at overall application

    //public readonly string capital;
    //public customer()
    //{
    //    capital = "delhi";
    //}

    public static readonly string Capital;
    static customer()
    {
        Capital = "delhi";
    }
}