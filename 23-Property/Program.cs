//Property
//- Property is a class member like field, method
//- Property we use to encapsulate and protect private fields
//-Property we write like a method but we access it like a public field
//-Property has two access modifiers
//o Get
// Get will call when we try to read/ get value from property
//o Set
// Set will call when we try to write/ assign/ set value to property
//- Type of property
//o Read write property
// Property contains both get & set modifiers
//o Read only property
// Property contains only get access modifier
//o Write only property
// Property contains only set modifier
//o Auto implemented property
// Property without private field


Student s1 = new Student();
s1.RollNumber = 10;
s1.Name = "ajinkya";
// s1.Passmark = 40;
Console.WriteLine($"s1 : roll number : {s1.RollNumber} name : {s1.Name} passmark : {s1.Passmark}");
// problems
Student s2 = new Student();
s2.RollNumber = -1; // assigning value to property
s2.Name = null;
// s2.Passmark = 15;
Console.WriteLine($"s2 : roll number : {s2.RollNumber} name : {s2.Name} passmark : {s2.Passmark}");
Console.Read();
