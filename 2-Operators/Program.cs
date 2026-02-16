//Operators
//- =
//-+, -, *, /,%
//-++, --
//- +=, -=, *=, /=, %=
//- ==, !=, <, <=, >, >=
//- &&, || 


using System.Runtime.Intrinsics.X86;

int a = 10;
Console.WriteLine($"a:{a}");

int b = 20;

//arthmetic operators

int add = a + b;
Console.WriteLine($"addition: {add}");

int sub = a - b;
Console.WriteLine($"subtraction: {sub}");

int mul = a * b;
Console.WriteLine($"multiplication: {mul}");

int div = a / b;
Console.WriteLine($"division: {div}");

int mod = a % b;
Console.WriteLine($"modulus: {mod}");



//increment and decrement operators

a++;
Console.WriteLine($"increment a: {a}");

b--;
Console.WriteLine($"decrement b: {b}");



//compound assignment operators

a += 5; // a = a + 5
Console.WriteLine($"a after += 5: {a}");

b *= 2; // b = b * 2
Console.WriteLine($"b after *= 2: {b}");

a -= 3; // a = a - 3
Console.WriteLine($"c after -= 3: {a}");

b /= 4; // b = b / 4
Console.WriteLine($"d after /= 4: {b}");



//comparison operators

bool isEqual = a == b;
Console.WriteLine($"a == b: {isEqual}");

bool isNotEqual = a != b;
Console.WriteLine($"a != b: {isNotEqual}");

bool isGreater = a > b;
Console.WriteLine($"a > b: {isGreater}");

bool isLess = a < b;
Console.WriteLine($"a < b: {isLess}");

bool isGreaterOrEqual = a >= b;
Console.WriteLine($"a >= b: {isGreaterOrEqual}");

bool isLessOrEqual = a <= b;
Console.WriteLine($"a <= b: {isLessOrEqual}");



// and operator &&

bool andResult = (a > 5) && (b < 50);
Console.WriteLine($"(a > 5) && (b < 50): {andResult}");

// or operator ||
bool orResult = (a < 5) || (b < 50);
Console.WriteLine($"(a < 5) || (b < 50): {orResult}");




