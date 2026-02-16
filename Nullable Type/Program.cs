//Nullable type
//- Null is absence of value
//- By default all value types in C# are non nullable, they cannot hold null value
//- Nullable type is a bridge between sql types and C# types
//- To make non nullable type to a nullable type, we can use
//o ? with type name
//o Nullable<> class
//-What is difference between int & int?
//o Int is non nullable it cannot hold null value
//o Int? is nullable type and it can hold null value along with all range values allowed for int
//datatype
//- Null Coalescing Operator
//o ??
//o To convert nullable type to non nullable value type
//- ?.
//o It prevents NullReferenceException
//o It will apply further property or method inly if the value is not null


string name = null;
string email = null;

int? age = null; // Nullable int
bool? isStudent = null; // Nullable bool
DateTime? birthDate = null; // Nullable DateTime

int? a = null;
//int b = (int)a; // This will throw InvalidOperationException because a is null

int b;

if (a != null)
{
    b = (int)a; // This is safe because we checked for null
}
else
{
    b = 0; // Assign a default value if a is null
}

//int b = a ?? 0; // Using null coalescing operator to assign default value if a is null
Console.WriteLine($"a:{a} b:{b}");



email = "pankaj@123";
Console.WriteLine($"email:{email} in upper : {email.ToUpper()}");

email = null;
Console.WriteLine($"email : {email} in upper : {email?.ToUpper()}");
