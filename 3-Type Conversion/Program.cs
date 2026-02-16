//Type Conversion
//- Converting one type value into another type
//- Two type of conversion
//o Implicit conversion
// Automatically done by compiler
// When implicit conversion not done
// Chances of data loss
// Chances of runtime error
//o Explicit Conversion
// Type cast operator
// Convert class methods
// Parse() & TryParse() methods
// TryParse() method
//o Handles exception runtime error
//o If conversion success it returns true and converted value
//o If conversion fails it returns false and default value


short v1 = 100;
Console.WriteLine($"short v1 : {v1}");

int v2 = v1; // implicit conversion from short to int
Console.WriteLine($"int v2 : {v2}");

float v3 = v2; // implicit conversion from int to float
Console.WriteLine($"float v3 : {v3}");

double v4 = v3;
Console.WriteLine($"double v4 : {v4}");


//using type cast operator

v3 = 10.5f;
int v5 = (int)v3; // explicit conversion from float to int using type cast operator
Console.WriteLine($"int v5 : {v5}");


string v6 = "123";
int v7 = Convert.ToInt32(v6); // explicit conversion from string to int using Convert class method
Console.WriteLine($"int v7 : {v7}");

v6 = "true";
bool v8 =Convert.ToBoolean(v6); // explicit conversion from string to bool using Convert class method
Console.WriteLine($"bool v8 : {v8}");


// Using Parse() method
v6 = "456";
int v9 = int.Parse(v6); // explicit conversion from string to int using Parse() method
Console.WriteLine($"int v9 : {v9}");


// Using TryParse() method

string s = "pankaj";

int i;
bool b = int.TryParse(s,out i); // explicit conversion from string to int using TryParse() method
Console.WriteLine($"Is conversion success : {b} int i: {i}");


s = "500";
b = int.TryParse(s, out i);
Console.WriteLine($"Is conversion success : {b} int i : {i}");
Console.Read();


