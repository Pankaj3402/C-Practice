//Operator Overloading
//- Just like method we can overload operator
//- All operators are already overloaded as all existing operators works correctly with all pre defined
//built in types
//- We can overload almost all operators except few operators like ternary operator ?:
//-We can overload == & != operator
//o When?
// In case of complex reference type, == operator checks for reference equality
//and not checks for value equality
// To check for value equality we can overload == operator


int a = 10, b = 11;
int c = a + b;
Console.WriteLine(c);

string s1 = "vihaan", s2 = "rathod";
string s3 = s1 + s2; // + operator, s1 & s2 are operands
Console.WriteLine(s3);

Calculator c1 = new Calculator() { number= 10 };
Calculator c2 = new Calculator() { number= 15 };

Calculator c3 = c1 + c2; // + operator, c1 & c2 are operands
Calculator c4= new Calculator() { number = c1.number + c2.number };

Console.WriteLine(c3.number);
Console.WriteLine(c4.number);


a = 10;
b = 10;
if (a == b)
{
    Console.WriteLine("int: a & b are EQUAL");
}
else
{
    Console.WriteLine("int: a & b are NOT EQUAL");
}



s1 = "vihaan";
// s2 = s1;
s2 = "vihaan";
if (s1 == s2)
{
    Console.WriteLine("s1 & s2 are EQUAL");
}
else
{
    Console.WriteLine("s1 & s2 are NOT EQUAL");
}
c1 = new Calculator() { number = 10, number1 = 20 };
// c2 = c1;
c2 = new Calculator() { number = 10, number1 = 20 };
if (c1 == c2)
// if(c1.Number == c2.Number && c1.Number1 == c2.Number1)
{
    Console.WriteLine("calculator : c1 & c2 are EQUAL");
}
else
{
    Console.WriteLine("calculator : c1 & c2 are NOT EQUAL");
}
Console.Read();
