public class A
{

    public A()
    {
        printA();
    }
    public void printA()
    {
        Console.WriteLine("A class PrintA() method");
    }
}

public class B : A
{   
    public B()
    {
        base.printA();
    }

}

public class C
{ 
    public C()
    {
        A a= new A();
        a.printA();
    }
}

