//Constructor
//- Constructor is a special member function in class
//-Constructor name is similar to class name
//-Constructor gets automatically called when we create instance / object of that class
//-Purpose:
//o Constructor we use to initialize class fields
//o Constructor does not have return type
//- Ways of writing constructors
//o Parameter less constructor (default constructor)
// Even if we don’t write constructor in a class by default framework provides a
//parameter less constructor
// If we explicit write any parameterized constructor then framework doesn’t
//provide default constructor, if we need it we need to write it explicitly
//o Parameterized constructor
//o Copy constructor
// Constructor will have class type input parameter
// We use copy constructor to copy one object valued into another object
//o Static constructor (later session)
//o Private or protected constructor (later session)
//Add a new class file item with Student.cs name & paste below code

using _11_Constructor;

student s1 = new student();
s1.print();

student s2 = new student("pranali ","more");
s2.print();


// copy s4 object to new object
student s3 = new student(s2.firstname,s2.lastname);
s3.print();


student s4 = new student();
s4.firstname= s1.firstname;
s4.lastname= s2.lastname;
s4.print();


