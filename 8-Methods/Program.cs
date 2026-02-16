//Methods
//- Methods in c# we use for
//o Reusability
// We can write logic once and it can be called multiple times
//o Modularity
//o Scalable
//o Readability
//o Maintainability
//Method basic syntax
//<Return_type> method_name(<parameters>)
//{
//// method logic code goes here
//}
//-Void keyword
//o Void mean nothing
//o If we don’t want to return anything from a method we use void as a return type
//o If a method with void as return type, can we write return statement?
// Yes, but return statement without any value
//- Return statement
// Return statement gives cursor back to calling method (from where method got called)
//o Return statement skips current method and gives cursor back to calling method
//o Return statement terminates method
//- Method parameter
//o Parameter we write with method definition
//- Method argument
//o Value is being passed while calling method for parameters



// no parameters
string GetMessage()
{
    return "Welcome, Vishal";
}

string Getmessage2(string name)
{
    return $"Welcome, {name}";
}

void Print(string fn, string ln) // method parameters
{
    Console.WriteLine($"Full name : {fn} {ln}");
}

void PrintA(string name) // method parameter
{
    if (name.Length < 3)
    {
        return;
    }
    Console.WriteLine($"Good Morning, {name}");
}



string result = GetMessage();
Console.WriteLine(result);

result = Getmessage2("pankaj");
Console.WriteLine(result);

Print("vihaan", "rathod");

