//Static keyword
//- Static means single copy
//- Static is not object or instance specific
//- Static members
//o A field, a method or a constructor can be static
//o Instance method can access all instance as well as static members of class
//o Static method can access only static members from class directly, to access instance
//members we need to create instance of class to access those members
//- Static class
//o We cannot create instance of static class
//o Static class can have only static members
//-Static constructor
//o Static constructor we use to initialize static field of class
//o Static constructor gets called only once before instance constructor
//o Static constructor gets called in two scenarios
// When we create instance of class
// When we try to access any static member of class
//o Static constructor gets call only once irrespective of number of objects

student s1 = new student();
s1.firstname = "pankaj";
s1.lastname = "more";
s1.print();


Console.WriteLine($"trainer name:{student.trainername}");
student.printA();

student s2 = new student();
student.printA();