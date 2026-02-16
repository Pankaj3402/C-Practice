

//Class
//- Custom complex type
//- Reference type
//- Using class we can define structure or schema of any entity
//- Using class we can create template or blue print for any entity
//- Class helps to bind data members and member function together
//- Class can have
//o Fields
//o Methods
//o Constructor
//o Property
//o Indexer
//o Destructor
//- Class object/ instance
//o Runtime entity of a class
//o We can create n number of objects of a class
//o Using class instance we can access class members
//o When we create object or instance of class then memory is allocated for all class
//members 







student s1 = new student(); //object/instance

s1.FirstName = "pankaj";
s1.LastName = "More";

Console.WriteLine($"firstname:{s1.FirstName} lastname : {s1.LastName}");
s1.print();

//object initializer syntax

student s2 = new student() { FirstName = "Abhi", LastName = "More" };
s2.print();

student s4 = new student();
s4.print();

student s5 = new student();
s5.start("kiran", "more");
s5.print();






class student
{
    //class fields/data member

    public string FirstName;
    public string LastName;


    public void start(string fn, string ln)
    {
        FirstName = fn;
        LastName = ln;
    }


    public void print()
    {
        Console.WriteLine($"firstname:{FirstName} lastname: {LastName}");
    }

}

