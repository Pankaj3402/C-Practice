//Const keyword
//- To maintain a constant value of field throughout application we use const keyword
//- Const field is by default static, we access const field by type name instead of object or instance
//- It is mandatory to initialize value for const field
//- We cannot change value of const field except declaration
//Readonly keyword
//- To maintain a constant value of field throughout application we use readonly keyword
//- Its not mandatory to initialize value for readonly field
//- Readonly field is not by default static
//-To make static readonly field we have to static and readonly both keywords
//- Where we can initialize value for static readonly field?
//o Inside static constructor

customer c1=new customer();
c1.firstname = "pankaj";
c1.lastname = "more";

Console.WriteLine($"First Name : {c1.firstname} Last Name : {c1.lastname} " +
 $"Nationality : {customer.Nationality} Capital : {customer.Capital}");

//customer.Nationality = "canada";  // we can not change value of constant field

