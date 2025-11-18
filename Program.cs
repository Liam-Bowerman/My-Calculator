using System;
class Program
{
    public static void Main(string[] args)
    {
        Console.Clear();
        bool isFirstTimeRunning = true;
        bool programRunning = true;
        //Ask user for input type and how many numbers they will use.
        //Use these inputs to make an output
        //crate fractions object to
        while(programRunning == true)
        {
            if (isFirstTimeRunning == true)
            {
                Console.WriteLine("");
            }
            isFirstTimeRunning = false;
            Console.WriteLine("What type of equation do you want to do? \n1. Fractions \n2. Basic math (includes decimals)\n3. Polynomials (under development)\n");
            string mathType = Console.ReadLine();
            if (mathType == "1")
            {
                Console.WriteLine("Sorry. This part of the code is still being worked on. \nPlease try again when this part of the code has been finished.");
                Thread.Sleep(3000);
                Console.Clear();
                isFirstTimeRunning = true;
            }
            else if (mathType == "2")
            {
                BasicMath();
            }
            else if (mathType == "3")
            {
                Console.WriteLine("Sorry. This part of the code is still being worked on. \nPlease try again when this part of the code has been finished.");
                Thread.Sleep(3000);
                Console.Clear();
                isFirstTimeRunning = true;
            }
            else
            {
                Console.Clear();
                isFirstTimeRunning = true;
            }
        }
    }
    static void BasicMath()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("Basic Math");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("What type of basic math would you like to do?\n1. Add\n2. Subtract\n3. Multiply\n4. Divide\n5. Exponents\n");
        string userInput = Console.ReadLine();
        if (userInput == "1")
        {
            Add();
        }
        else if (userInput == "2")
        {
            Subtract();
        }
        else if (userInput == "3")
        {
            Multiply();
        }
        else if (userInput == "4")
        {
            Divide();
        }
        else if (userInput == "5")
        {
            
        }
        else 
        {
            Console.WriteLine("Invalid input");
            Thread.Sleep(2000);
            Console.Clear();
            BasicMath();
        }
    }
    static void Add()
    {
        double sum = 0;
        Console.WriteLine("\nHow many numbers do you want to add?\n");
        int timesToAdd = int.Parse(Console.ReadLine());
        Console.WriteLine("What numbers do you want to add?");
        for (int i = 1; i <= timesToAdd; i++)
        {
            double num = double.Parse(Console.ReadLine());
            sum += num;
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Your sum is {sum}.\nPress enter to continue.");
        Console.ReadLine();
        Console.Clear();
        Console.WriteLine($"Your previous answer is {sum}.");
        Console.ForegroundColor = ConsoleColor.White;
    }
    static void Subtract()
    {
        double difference = 0;
        Console.WriteLine("What do you want to subtract from?");
        double numToSubtractFrom = double.Parse(Console.ReadLine());
        Console.WriteLine("\nHow many numbers do you want to subtract?");
        int timesToSubtract = int.Parse(Console.ReadLine());
        Console.WriteLine("\nWhat numbers do you want to subtract?");   
        difference = numToSubtractFrom;
        for (int i = 1; i < timesToSubtract+1; i++)
        {
            double num = double.Parse(Console.ReadLine());
            difference -= num;
        }
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Your difference is {difference}.\nPress enter to continue.");
        Console.ReadLine();
        Console.Clear();
        Console.WriteLine($"Your previous answer is {difference}.");
        Console.ForegroundColor = ConsoleColor.White;
    }
    static void Multiply()
    {
        double product = 1;
        Console.WriteLine("\nHow many numbers do you want to multiply?\n");
        int timesToMultiply = int.Parse(Console.ReadLine());
        Console.WriteLine("What numbers do you want to multiply?");
        for (int i = 1; i <= timesToMultiply; i++)
        {
            double num = double.Parse(Console.ReadLine());
            product *= num;
        }
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"Your product is {product}.\nPress enter to continue.");
        Console.ReadLine();
        Console.Clear();
        Console.WriteLine($"Your previous answer is {product}.");
        Console.ForegroundColor = ConsoleColor.White;
    }
    static void Divide()
    {
        double quotient = 1;
        Console.WriteLine("\nHow many numbers do you want to divide?\n");
        int timesTodivide = int.Parse(Console.ReadLine());
        Console.WriteLine("What numbers do you want to divide?");
        double firstDivide = double.Parse(Console.ReadLine());
        quotient = firstDivide;
        for (int i = 1; i <= timesTodivide -1; i++)
        {
            double num = double.Parse(Console.ReadLine());
            quotient /= num;
        }
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Your quotient is {quotient}.\nPress enter to continue.");
        Console.ReadLine();
        Console.Clear();
        Console.WriteLine($"Your previous answer is {quotient}.");
        Console.ForegroundColor = ConsoleColor.White;
    }
}