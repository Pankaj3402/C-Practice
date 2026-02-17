public class X
{
    public X()
    {
        A a = new A();
        a.printA();
    }
}

public class Y : A
{ 
    public Y()
    {
        printA();
    }
}


public class Z
{ }

