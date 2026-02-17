//Abstraction
//- Abstraction means showing necessary things outside of that class or type
//- What is shown ?
//-Abstraction comes in Design phase
//Encapsulation
//- Encapsulation means hiding unnecessary things from outside
//- How abstraction is done?
//- Encapsulation comes in implementation phase
//How to implement abstraction and encapsulation?
//- Using access specifiers
//- Using abstract class &Interface

Customer c1 = new Customer("vihaan", "rahtod");// { FirstName = "a", LastName = "b" };
//bool valid = c1.IsValid();
//if (valid)
//{
// c1.Insert();
//}
c1.Insert();
Customer c2 = new Customer("akash", "pawar");
c2.Insert();
Console.Read();