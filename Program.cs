using System;

namespace ScientificCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            bool keepRunning = true;

            while (keepRunning)
            {
                Console.WriteLine("\n--- Scientific Calculator ---");
                Console.WriteLine("1. Addition");
                Console.WriteLine("2. Subtraction");
                Console.WriteLine("3. Multiplication");
                Console.WriteLine("4. Division");
                Console.WriteLine("5. Power (x^y)");
                Console.WriteLine("6. Square Root");
                Console.WriteLine("7. Sin");
                Console.WriteLine("8. Cos");
                Console.WriteLine("9. Tan");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Addition();
                        break;
                    case "2":
                        Subtraction();
                        break;
                    case "3":
                        Multiplication();
                        break;
                    case "4":
                        Division();
                        break;
                    case "5":
                        Power();
                        break;
                    case "6":
                        SquareRoot();
                        break;
                    case "7":
                        Sin();
                        break;
                    case "8":
                        Cos();
                        break;
                    case "9":
                        Tan();
                        break;
                    case "0":
                        keepRunning = false;
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        static void Addition()
        {
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Result: {num1} + {num2} = {num1 + num2}");
        }

        static void Subtraction()
        {
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Result: {num1} - {num2} = {num1 - num2}");
        }

        static void Multiplication()
        {
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Result: {num1} * {num2} = {num1 * num2}");
        }

        static void Division()
        {
            Console.Write("Enter dividend: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter divisor: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            if (num2 == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            else
            {
                Console.WriteLine($"Result: {num1} / {num2} = {num1 / num2}");
            }
        }

        static void Power()
        {
            Console.Write("Enter base number: ");
            double baseNum = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter exponent: ");
            double exponent = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Result: {baseNum}^{exponent} = {Math.Pow(baseNum, exponent)}");
        }

        static void SquareRoot()
        {
            Console.Write("Enter number: ");
            double num = Convert.ToDouble(Console.ReadLine());
            if (num < 0)
            {
                Console.WriteLine("Error: Cannot calculate square root of a negative number.");
            }
            else
            {
                Console.WriteLine($"Result: Square Root of {num} = {Math.Sqrt(num)}");
            }
        }

        static void Sin()
        {
            Console.Write("Enter angle in degrees: ");
            double angle = Convert.ToDouble(Console.ReadLine());
            // Convert to radians for Math.Sin
            double radians = angle * (Math.PI / 180.0);
            Console.WriteLine($"Result: Sin({angle}) = {Math.Sin(radians)}");
        }

        static void Cos()
        {
            Console.Write("Enter angle in degrees: ");
            double angle = Convert.ToDouble(Console.ReadLine());
            double radians = angle * (Math.PI / 180.0);
            Console.WriteLine($"Result: Cos({angle}) = {Math.Cos(radians)}");
        }

        static void Tan()
        {
            Console.Write("Enter angle in degrees: ");
            double angle = Convert.ToDouble(Console.ReadLine());
            double radians = angle * (Math.PI / 180.0);
            Console.WriteLine($"Result: Tan({angle}) = {Math.Tan(radians)}");
        }
    }
}
