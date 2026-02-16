byte v1 = 10;
Console.WriteLine(v1);
Console.WriteLine($"byte min value:{byte.MinValue} and byte max value : {byte.MaxValue}" + $"size of byte : {sizeof(byte)} bytes");


short v2 = 100;
Console.WriteLine(v2);
Console.WriteLine($"short min value:{short.MinValue} and short max value : {short.MaxValue}" + $"size of short : {sizeof(short)} bytes");

int v3 = 1000;
Console.WriteLine(v3);
Console.WriteLine($"int min value:{int.MinValue} and int max value : {int.MaxValue}" + $"size of int : {sizeof(int)} bytes");

long v4 = 10000;
Console.WriteLine(v4);
Console.WriteLine($"long min value:{long.MinValue} and long max value : {long.MaxValue}" + $"size of long : {sizeof(long)} bytes");

float v5 = 10.5f;
Console.WriteLine(v5);
Console.WriteLine($"float min value:{float.MinValue} and float max value : {float.MaxValue}" + $"size of float : {sizeof(float)} bytes");

double v6 = 10.5;   
Console.WriteLine(v6);
Console.WriteLine($"double min value:{double.MinValue} and double max value : {double.MaxValue}" + $"size of double : {sizeof(double)} bytes");

decimal v7 = 10.5m;
Console.WriteLine(v7);
Console.WriteLine($"decimal min value:{decimal.MinValue} and decimal max value : {decimal.MaxValue}" + $"size of decimal : {sizeof(decimal)} bytes");

bool v8 = true; 
Console.WriteLine($"bool value : {v8} size:{sizeof(bool)} bytes");

char currency = '$';
Console.WriteLine($"char value : {currency} size:{sizeof(char)} bytes");

string name = "John Doe";   
Console.WriteLine($"string value : {name} size:{sizeof(char) * name.Length} bytes");



// string functions

name = "pankaj more";
Console.WriteLine(name.Length);

Console.WriteLine(name.ToUpper());
Console.WriteLine(name.ToLower());

name = "  pankaj more  ";
Console.WriteLine(name.Trim());

name = "\"pankaj more\"";
Console.WriteLine(name);

name ="'pankaj more'";
Console.WriteLine(name);

name = "\\pankaj more\\";
Console.WriteLine(name);

string FirstName = "pankaj";
string LastName = "more";

string FullName = FirstName + " " + LastName;
Console.WriteLine(FullName);

FullName = FirstName+"\t"+LastName;
Console.WriteLine(FullName);

FullName = FirstName + "\n" + LastName;
Console.WriteLine(FullName);

string middleName = "machindra";

FullName = string.Concat(FirstName, " ", middleName, " ", LastName);
Console.WriteLine(FullName);

FullName = string.Join(" ", FirstName, middleName, LastName);
Console.WriteLine(FullName);


// placeholder syntax

FullName = string.Format("First Name : {0} Middle Name : {1} Last Name : {2}", FirstName, middleName, LastName);
Console.WriteLine(FullName);

FullName = string.Format("fullname : {2} {0} {1}", FirstName, middleName, LastName);
Console.WriteLine(FullName);

string email = "pankaj@123";
int index = email.IndexOf('@');
Console.WriteLine($"index of @ : {index}");

string username = email.Substring(0, index);
Console.WriteLine($"username : {username}");

string domain = email.Substring(index + 1, email.Length - index - 1);
Console.WriteLine($"domain : {domain}");

Console.ReadLine();
