//Polymorphism
//- OOPS Pillar
//- Single thing having multiple forms
//- Types of polymorphism
//o Compile time polymorphism / static polymorphism
// We achieve compile time polymorphism using
// Method overloading
// Operator overloading
//o Runtime polymorphism / dynamic polymorphism
// We achieve runtime polymorphism using



// Method overriding


using System.Text;

//Method overriding:

//o We can override method in derived class using override keyword
//o To override method that method has to be marked as virtual/ abstract/ override in base
//class
//o Virtual method
// It simply denotes that the method can be override in child classes
// It is not mandatory to override virtual method
// Virtual method can have a body
//o In method overriding, base class reference variable pointing to derived class object will
//call derived class overridden method
//o Method overriding is runtime polymorphism because which method to call whether to
//call base class method or derived class method , it is decided at runtime


Employee e1 = new Employee();
e1.FullName();

Employee e2 = new PartTimeEmployee() { FirstName = "pankaj",LastName="more",HourlyWages=400 };
e2.FullName();

Employee e3 = new FullTimeEmployee() { FirstName = "kiran", LastName = "more", YearlyPackage = 8 };
e3.FullName();


Employee[] employees = new Employee[]
{
new Employee(){ FirstName = "vihaan", LastName = "rathod"},
new PartTimeEmployee(){ FirstName = "mihaan", LastName = "rathod", HourlyWages = 500},
new FullTimeEmployee(){ FirstName = "pari", LastName = "rathod", YearlyPackage = 5}
};

foreach (Employee e in employees)
{
    e.FullName();
}

Employee e4 = new Employee() { FirstName = "abhi", LastName = "more" };
e4.FullName();

e4 = new PartTimeEmployee() { FirstName = "pranali", LastName = "more", HourlyWages = 500 };
e4.FullName();

e4 = new Contractor() { FirstName = "prathu", LastName = "more", HourlyWages = 500, Percentage = 30 };
e4.FullName();




//Method Overloading :

//o method overloading means a same method with different forms
//o we can overload a method based on
// number of parameters
// types of parameters
// order of parameters
// kinds of parameters (ref & out keyword)
//o method overloading is compile time polymorphism because compiler gives error if
//method form not found
//o when method overloading is not possible
// only on basis of return type
// C# designers excluded return type from signature while method
//overloading
// Why?
//o To avoid developer confusion while calling method
// Only on basis of ref & out keyword
// Compiler treats ref & out same internally
// Only on basis of params keyword
//o Just like method overloading we can overload constructors also

Calculator c = new Calculator();
c.Print();

c.Print(10);

c.Print("pari");

c.Print(10, "pari");

c.Print("pari", 100);

int i = 10;

c.Print(ref i);

c.PrintA(out i);

c.PrintB();