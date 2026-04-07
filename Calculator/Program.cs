//Allaine Jacob C. Angeles BSIT 3-3

// Declaring variables
float num1 = 0; 
float num2 = 0;

// Displaying title
Console.WriteLine("Simple C# Console Calculator\r");
Console.WriteLine("----------------------------\n");

// Inputting numbers
Console.WriteLine("Type your 1st number:");
num1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("\nType your 2nd number:");
num2 = Convert.ToInt32(Console.ReadLine());

// Choosing operation
Console.WriteLine("\nChoose an operation:");
Console.WriteLine("\ta - Addition");
Console.WriteLine("\ts - Subtraction");
Console.WriteLine("\tm - Multiplication");
Console.WriteLine("\td - Division");
Console.Write("\nChosen operation: ");

// Switch statement for calculations
switch (Console.ReadLine())
{
    case "a":
        Console.WriteLine($"\nThe sum of your numbers is: {num1} + {num2} = " + (num1 + num2));
        break;
    case "s":
        Console.WriteLine($"\nThe difference of your numbers is: {num1} - {num2} = " + (num1 - num2));
        break;
    case "m":
        Console.WriteLine($"\nThe product of your numbers is: {num1} * {num2} = " + (num1 * num2));
        break;
    case "d":
        Console.WriteLine($"\nThe quotient of your numbers is: {num1} / {num2} = " + (num1 / num2));
        break;
}
