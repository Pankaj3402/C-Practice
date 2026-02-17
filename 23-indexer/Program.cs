using System;
using System.Net.NetworkInformation;

//Indexer
//- Using indexer we can access class object indexed based just like an array
//- We can apply indexing syntax with a class object / instance
//- We create indexer using this keyword
//- Indexer also has get & set modifiers similar to property

Employee[] employees = new Employee[]
{
new Employee(){ Id = 1, Name = "pranav", City = "pune"},
new Employee(){ Id = 2, Name = "bharti", City = "pune"},
new Employee(){ Id = 3, Name = "jayant", City = "yavatmal"},
new Employee(){ Id = 4, Name = "prahtamesh", City = "pune"}
};
Company tcs = new Company(employees) { Name = "TATA CONSULTANCY SERVICES" };
tcs.Details();
string name = tcs[3]; // jayant
Console.WriteLine($"tcs[3] : {name}");
Console.WriteLine($"tcs[2] : {tcs[2]}");
Console.WriteLine($"tcs[4] : {tcs[4]}"); // prahtamesh
tcs[4] = "hanmant";
Console.WriteLine($"tcs[4] : {tcs[4]}"); // hanmant
Console.Read();