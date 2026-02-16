//Method Hiding
//- Writing same method again in derived class which is already present in base class
//-When we write same method in derived class it hides that method in base class
//-We call it method hiding
//- Compiler gives warning that if method hiding is intentional use new keyword in derived class
//method
//-In method hiding, base class reference variable pointing to derived class object will always call
//base class method


using System.Collections.Generic;

//Constructor behavior with Inheritance
//- When we create object of derived class it first calls base class constructor and then its own
//constructor
//- Derived class default constructor or parameterized constructor both looks for default parameter
//less constructor in base class
//-If we have written parameterized constructor in base class then c# compiler doesn’t provide
//default constructor and we may get compile time error
//o To fix this error
// We can add parameter less constructor in base class
// Constructor chain
// Using base keyword
// Using base keyword we can access all members of base class including
//constructor
//Base keyword
//- Base keyword points current instance of base class


//Type of Inheritance
//- Single Level Inheritance
//- Multi Level Inheritance
//- Hierarchical Inheritance
//- Multiple Inheritance
//- Hybrid Inheritance



A a1 = new B();
a1.print();

A a2 = new C();
a2.print();

B b1 = new B();
b1.print();

B b2 = new C();
b2.print();

C c1 = new C();
c1.print();




class A
{
    public void print()
    {
        Console.WriteLine("A");
    }
}
    class B : A
    {
        public new void print() { Console.WriteLine("B"); }
    }

    class C : B
    {
        public new void Print() { Console.WriteLine("C"); }
    }




