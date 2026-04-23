using System;

namespace Exercises_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Sum Two Numbers
            Console.WriteLine("===== 1. Sum Two Numbers =====");
            Console.Write("Enter a: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Enter b: ");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Sum = " + (a + b));

            // 2. Swap Values
            Console.WriteLine("\n===== 2. Swap Values =====");
            int x = 10, y = 20;
            Console.WriteLine($"Before: x = {x}, y = {y}");
            int temp = x;
            x = y;
            y = temp;
            Console.WriteLine($"After: x = {x}, y = {y}");

            // 3. Multiply Floating Numbers
            Console.WriteLine("\n===== 3. Multiply Floats =====");
            float f1 = 2.5f, f2 = 4.2f;
            Console.WriteLine("Result = " + (f1 * f2));

            // 4. Feet to Meter
            Console.WriteLine("\n===== 4. Feet to Meter =====");
            Console.Write("Enter feet: ");
            double feet = double.Parse(Console.ReadLine());
            Console.WriteLine("Meter = " + (feet * 0.3048));

            // 5. Celsius ↔ Fahrenheit
            Console.WriteLine("\n===== 5. Temperature Convert =====");
            Console.Write("Enter Celsius: ");
            double c = double.Parse(Console.ReadLine());
            double f = (c * 9 / 5) + 32;
            Console.WriteLine("Fahrenheit = " + f);

            Console.Write("Enter Fahrenheit: ");
            f = double.Parse(Console.ReadLine());
            c = (f - 32) * 5 / 9;
            Console.WriteLine("Celsius = " + c);

            // 6. Size of Data Types
            Console.WriteLine("\n===== 6. Size of Data Types =====");
            Console.WriteLine("int: " + sizeof(int));
            Console.WriteLine("float: " + sizeof(float));
            Console.WriteLine("double: " + sizeof(double));
            Console.WriteLine("char: " + sizeof(char));

            // 7. ASCII Value
            Console.WriteLine("\n===== 7. ASCII Value =====");
            Console.Write("Enter a character: ");
            char ch = Console.ReadKey().KeyChar;
            Console.WriteLine("\nASCII = " + (int)ch);

            // 8. Area of Circle
            Console.WriteLine("\n===== 8. Area of Circle =====");
            Console.Write("Enter radius: ");
            double r = double.Parse(Console.ReadLine());
            Console.WriteLine("Area = " + (Math.PI * r * r));

            // 9. Area of Square
            Console.WriteLine("\n===== 9. Area of Square =====");
            Console.Write("Enter side: ");
            double side = double.Parse(Console.ReadLine());
            Console.WriteLine("Area = " + (side * side));

            // 10. Days Converter
            Console.WriteLine("\n===== 10. Days Converter =====");
            Console.Write("Enter days: ");
            int days = int.Parse(Console.ReadLine());
            int years = days / 365;
            int weeks = (days % 365) / 7;
            int remain = (days % 365) % 7;

            Console.WriteLine("Years = " + years);
            Console.WriteLine("Weeks = " + weeks);
            Console.WriteLine("Days = " + remain);
        }
    }
}