//Object type
//- Object type is a base type for all types in dot net
//- Methods gets inherited to all type from Object class
//o GetType()
// It returns Type back
// Using this type we can retrieve metadata of type
//o ToString()
// Use to represent any type value into string format
// Can we override this ToString() method?
// Yes
// When and why to override this ToString() method?
// When we call ToString() method with any complex type object it always
//returns type name
// To get meaningful string representation with class object we can
//override ToString() method
//o Equals()
// Use to compare values like == operator
// Can we override Equals() method?
// Yes
// When & why to override Equals() method?
// In case of complex reference type, Equals() method checks for reference
//equality and not value equality
// In order to check value equality we can override Equals() method
//o GetHashCode()
// When we override Equals() method compiler gives warning to override
//GetHashCode() method also
// Hash code
// Every value when gets stored in memory, every value will have a unique
//hash code
// When & why to override
// To maintain unique hash code for complex type objects we can override
//GetHashCode() method



using System.Reflection;

customer c = new customer("pankaj","more");

Type customerType = c.GetType();

// using this Type we can retrieve metadata of type
Console.WriteLine($"type name: {customerType.Name}");

FieldInfo[] fields = customerType.GetFields();

foreach (FieldInfo field in fields)
{
    Console.WriteLine($"field name : {field.Name}");
}

Console.WriteLine($"c.Tostring():{c.ToString()}");

customer c2 = new customer("pranali", "more");
Console.WriteLine($"c2.Tostring():{c2.ToString()}");