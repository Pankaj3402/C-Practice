public class Calculator
{
    int num1;
    int num2;
    public Calculator()
    {
        num1 = 10;
        num2 = 20;
    }
    public Calculator(int num1, int num2)
    {
        this.num1 = num1;
        this.num2 = num2;
    }
    public Calculator(Calculator c)
    {
        num1 = c.num1;
        num2 = c.num2;
    }

    public void Print()
    {
        Console.WriteLine("Print() Called.");
    }

    public void Print(int num) // method overloaded on number of parameter
    {
        Console.WriteLine($"Print({num}) Called.");
    }

    public void Print(ref int num) // method overloaded on number of parameter
    {
        Console.WriteLine($"Print(ref int {num}) Called.");
    }

    public void PrintA(out int num) // // no overload as ref already there in one form  PrintA
    {
        num = 1000;
        Console.WriteLine($"Print(out int {num}) Called.");
    }

    public void Print(string name) // method overloaded on type of parameter
    {
        Console.WriteLine($"Print(string {name}) Called.");
    }

    public void Print(int num, string name) // method overloaded on number of parameter
    {
        Console.WriteLine($"Print(int {num}, string {name}) Called.");
    }

    public void Print(string name, int num) // method overloaded on order of parameter
    {
        Console.WriteLine($"Print(string {name}, int {num}) Called.");
    }

    public void Print(int[] numbers)
    {
    }
    public void PrintB(params int[] numbers)  
    {
    }


}