
//Looping statements
//- We use loop to iterate or repeat any logic
//- While loop
//- Do while loop
//- For loop
//- Foreach loop (later session)
//- To work with loop we need to take care about
//o Initialization
//o Condition
//o Updation
//Break statement
//- Break statement we use to break or terminate loops or switch statement
//- Break statement will take cursor outside of loop
//Continue statement
//- Continue statement skips current iteration and jumps to next iteration
//- Skips all code inside loop and continues with next iteration


#region While loop

//int i = 1; //Initialization
//while (i <= 10) //Condition
//{
//    Console.WriteLine(i);
//    i++; //Updation
//}

#endregion while loop

#region Do while loop

//int i = 1;

//do
//{
//    Console.WriteLine(i);
//    i++;
//}
//while (i <= 10);

#endregion Do while loop

#region For loop

//for(int i = 1; i <= 10; i++)
//{
//    Console.WriteLine(i);
//}

//int i = 1;
//for (; i <= 10;)
//{
//    Console.WriteLine(i);
//    i++;
//}

#endregion For loop

#region Break statement

//for (int i = 1; i <= 10; i++)
//{
//    if (i == 5)
//    {
//        break;
//    }
//    Console.WriteLine(i);
//}


#endregion Break statement

#region Continue statement

//for (int i = 1; i <= 10; i++)
//{
//    if (i == 5)
//    {
//        continue;
//    }
//    Console.WriteLine(i);
//}

#endregion Continue statement

#region Coffee Shop Program

Console.WriteLine("welcome to coffee shop !!!");

int SmallQuantity = 0;
int MediumQuantity = 0;
int LargeQuantity = 0;

string choice = string.Empty;

do
{
    Console.WriteLine("what would you like to have?");
    Console.WriteLine($"1-Small 10Rs 2-Medium 20Rs 3-Large 30Rs");

    int size = int.Parse(Console.ReadLine());

    switch (size)
    {
        case 1:
            Console.WriteLine($"how much small coffee?");
            SmallQuantity += int.Parse(Console.ReadLine());
            Console.WriteLine($"you have ordered {SmallQuantity} small coffee");
            break;

        case 2:
            Console.WriteLine($"how much medium coffee?");
            MediumQuantity += int.Parse(Console.ReadLine());
            Console.WriteLine($"you have ordered {MediumQuantity} medium coffee");
            break;

        case 3:
            Console.WriteLine($"how much large coffee?");
            LargeQuantity += int.Parse(Console.ReadLine());
            Console.WriteLine($"you have ordered {LargeQuantity} medium coffee");
            break;

        default:
            Console.WriteLine($"invalid order");
            break;
    }
    Console.WriteLine("Do you want to continue?");
    choice = Console.ReadLine().ToUpper();
}
while(choice == "Y" || choice == "Yes");
int totalBill = 0;

if(SmallQuantity > 0 || MediumQuantity>0 || LargeQuantity>0)
{ 
{
    Console.WriteLine($"SmallCoffee{SmallQuantity} * 10 = {SmallQuantity*10}RS");
}
if (MediumQuantity > 0)
{
    Console.WriteLine($"MediumCoffee{MediumQuantity} * 20 = {MediumQuantity * 20}RS");
}
if (LargeQuantity > 0)
{
    Console.WriteLine($"LargeCoffee{LargeQuantity} * 30 = {LargeQuantity * 30}RS");
}
totalBill = (SmallQuantity * 10) + (MediumQuantity * 20) + (LargeQuantity * 30);
Console.WriteLine($"Total Bill = {totalBill}RS");

Console.WriteLine("Thank you for visiting our coffee shop !!!");
}

else
{
    Console.WriteLine("Thank you for visiting our coffee shop !!!");
}

#endregion Coffee Shop Program