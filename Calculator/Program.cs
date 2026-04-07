//Allaine Jacob C. Angeles BSIT 3-3

using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        bool endApp = false;

        Console.WriteLine("Simple C# Console Calculator\r");
        Console.WriteLine("----------------------------\n");

        while (!endApp)
        {
            // Input first number
            Console.WriteLine("Type your 1st number:");
            string? input1 = Console.ReadLine();

            double num1;
            while (!double.TryParse(input1, out num1))
            {
                Console.WriteLine("Invalid input. Please enter a number:");
                input1 = Console.ReadLine();
            }

            // Input second number
            Console.WriteLine("\nType your 2nd number:");
            string? input2 = Console.ReadLine();

            double num2;
            while (!double.TryParse(input2, out num2))
            {
                Console.WriteLine("Invalid input. Please enter a number:");
                input2 = Console.ReadLine();
            }

            // Choose operation
            Console.WriteLine("\nChoose an operation:");
            Console.WriteLine("\ta - Addition");
            Console.WriteLine("\ts - Subtraction");
            Console.WriteLine("\tm - Multiplication");
            Console.WriteLine("\td - Division");
            Console.Write("\nChosen operation: ");

            string? op = Console.ReadLine();

            if (op == null || !Regex.IsMatch(op, "^[asmd]$"))
            {
                Console.WriteLine("Invalid operation.");
            }
            else
            {
                double result = Calculator.DoOperation(num1, num2, op);

                if (double.IsNaN(result))
                {
                    Console.WriteLine("\nError: Cannot divide by zero.");
                }
                else
                {
                    switch (op)
                    {
                        case "a":
                            Console.WriteLine($"\nThe sum of your numbers is: {num1} + {num2} = {result}");
                            break;
                        case "s":
                            Console.WriteLine($"\nThe difference of your numbers is: {num1} - {num2} = {result}");
                            break;
                        case "m":
                            Console.WriteLine($"\nThe product of your numbers is: {num1} * {num2} = {result}");
                            break;
                        case "d":
                            Console.WriteLine($"\nThe quotient of your numbers is: {num1} / {num2} = {result}");
                            break;
                    }
                }
            }

            Console.WriteLine("\n----------------------------");

            Console.Write("Press 'n' to exit or any key to continue: ");
            if (Console.ReadLine() == "n")
                endApp = true;

            Console.WriteLine();
        }
    }
}