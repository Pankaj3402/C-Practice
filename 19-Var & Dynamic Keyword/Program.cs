//Var keyword
//- Introduced to handle anonymous type
//- Anonymous type means type without name
//- Using var keyword we can hold any type of value
//- Var is a implicit typed variable, we use var keyword when we are creating local variable that too
//when we are not aware about exact type
//- Var keyword checks type at compile time
//- Limitations:
//o Less readability
//o To declare variable with var keyword it should be initialized at the time of declaration
//o Var keyword we cannot use as a method parameter
//o Var keyword we cannot use to declare a class field
//Dynamic keyword
//- Dynamic keyword checks type at runtime
//- With dynamic keyword we don’t get intelligence support
//- Dynamic keyword we mostly use in generics


object v1 = 10;
object v2 = "pankaj";
object v3 = 20.5f;
object v4 = 25.5m;


// anonymous type

//object v5 = new { Id = 10, Name = "vishal" };
//Console.WriteLine($"Id : {v5.Id} Name : {v5.Name}"); // error


var v5 = new { Id = 10, Name = "vishal" };
Console.WriteLine($"Id : {v5.Id} Name : {v5.Name}");


var i = 45;
//i = "pankaj";  error

var s = "pankaj";
var f = 10.5f;
var c = new customer();
var d = 12.7d;

c.print();



dynamic d1=new customer();
d1.print();
//d1.maithadnahihai(); //error at runtime

object o1 = 10;
Console.WriteLine(o1); // 10
o1 = "vishal";
Console.WriteLine(o1); // => vishal


var o2 = 10; // this line onwards o2 will be of type int
// o2 = "mahesh"; // compile time error
Console.WriteLine(o2); // =>


dynamic o3 = 10;
Console.WriteLine($"o3 = 10 type : {o3.GetType().Name}"); // Int32
o3 = "mahesh";
Console.WriteLine($"o3 = \"mahesh\" type : {o3.GetType().Name}"); // String
Console.WriteLine(o3); // => mahesh


var c2 = new customer();
c2.print();
int[] numbers = new int[] { 10, 20, 30 };
foreach (var num in numbers)
{
    Console.Write($"{num}\t");
}
Console.WriteLine();
object o4 = new customer();
((customer)o4).print();
