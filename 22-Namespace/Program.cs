using name1; // to import namespace
using name2; // to import namespace
// using Name3; // it will work due to global using
// using System; // no need to import due to implicit usings
EngineeringCalculator c1 = new EngineeringCalculator();

//Name1.SimpleCalculator sc1 = new Name1.SimpleCalculator();
//Name1.SimpleCalculator sc2 = new Name1.SimpleCalculator();
EngineeringCalculator sc1 = new EngineeringCalculator();
EngineeringCalculator c2 = new EngineeringCalculator();
EngineeringCalculator c3 = new EngineeringCalculator();
Console.WriteLine();


