using System;

//Array
//- Collection of similar datatypes
//- Array can have similar/ same type items only
//- We access array items using index, index starts from 0
//- 0
//th index will be first item in array
//- Array limitation
//o Array size is fixed
//o Array size cannot grow automatically
//o If we try to add new item above array limit it throws runtime error
//IndexOutOfRangeException


//declaring array
//datatype[] arrayName = new datatype[size];

//string[] names = new string[5];
//names[0] = "John";
//names[1] = "Jane";
//names[2] = "Doe";
//names[3] = "Smith";
//names[4] = "Emily";

//for(int i = 0; i < names.Length; i++)
//{
//    Console.WriteLine(names[i]);
//}


//// array initializer syntax
//string[] cities = new string[] { "New York", "Los Angeles", "Chicago", "Houston", "Phoenix" };
//Console.WriteLine($"numbers of cities {cities.Length}");


//for(int i = 0; i < cities.Length; i++)
//{
//    Console.WriteLine(cities[i]);
//}

//int[] numbers2 = new int[] { 1, 2, 3, 4, 5, 6 };
//int sum = 0;
//foreach (int num in numbers2)
//{
//    sum += num;
//}
//Console.WriteLine($"Addition of all numbers : {sum}");


#region primary number

//Console.WriteLine("please enter the number");
//int number = Convert.ToInt32(Console.ReadLine());

//bool isPrime = true;

//for(int i =2; i < number; i++)
//{
//    if(number % i == 0)
//    {
//        isPrime = false;
//        break;
//    }
//}

//string primeResult = isPrime ? "prime" : "not prime";
//Console.WriteLine($"the number {number} is {primeResult}");

#endregion primary number

#region reverse string

Console.WriteLine("please enter a string");
string input = Console.ReadLine();

string reversedString = string.Empty;

for(int i = input.Length - 1; i >= 0; i--)
{
    reversedString += input[i];
}
Console.WriteLine($"reversed string : {reversedString}");

#endregion reverse string