public class Calculator
{
    public int number;
    public int number1;

    public static Calculator operator + (Calculator c1,Calculator c2)
    {
        Calculator c = new Calculator ();
        c.number = c1.number + c2.number;

        return c;

    }

    public static bool operator == (Calculator c1,Calculator c2)
    {
        return c1.number == c2.number && c1.number1 == c2.number1;
    }

    public static bool operator != (Calculator c1,Calculator c2)
    {
        return c1.number != c2.number && c1.number1 != c2.number1;
    }

}