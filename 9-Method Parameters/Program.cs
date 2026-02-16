//Calling Method
//- Method which is calling another method
//Called Method
//- Method which is getting called

//Method Parameters

//- Pass by value
//o Any changes in called method will not reflect in calling method
//- Reference Parameter (Ref Parameter)
//o Any changes in called method will reflect the change in calling method
//o It is mandatory to initialize value in calling method before passing as ref argument
//o It is not mandatory to assign value to ref parameter in called method

//    - Out Parameter
//o Any changes in called method will reflect the change in calling method
//o It is not mandatory to initialize value in calling method before passing as out argument
//o It is mandatory to assign value to out parameter in called method
//o Compiler treats ref and out same internally
//o We can use out parameter when we want to return more than one value from a method


//- Params Keyword
//o Params is parameter arrays
//o Params keyword we can use only with array type input parameter
//o Advantages of using params keyword
// We can pass comma separated values for array parameter
// Params array parameter will become optional, no need to pass argument
//o Params parameter should be last in the parameter list
//o Params we can use only with one array type parameter in parameter list


//Optional Method Parameters
//- We can make optional parameter in two ways
//o Using default values
// Default value should be given from last parameters, we cannot give default
//value to first or in between parameters
//o Using OptionalAttribute
//- Named parameter
//o We can provide name while passing argument to method


static void AddNumbers(params int[] numbers)
{
    int sum = 0;

    if(numbers != null && numbers.Length>0)
    {
        foreach(int number in numbers)
        {
            sum += number;
        }
        Console.WriteLine($"Addition of all numbers:{sum}");
    }
    else
    {
        Console.WriteLine("Empty Array; No Numbers to add ");
    }
}

int[] numbers1 = new int[] { 1, 2, 3, 4, 5 };
AddNumbers(numbers1);



AddNumbers(new int[] {1,2,3,4,5,6});


AddNumbers(1,2,3,4,5,6,7); //comma seperated values for array

