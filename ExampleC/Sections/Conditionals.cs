using System;

namespace CSharpEssentials.Sections
{
    public static class Conditionals
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 5) Conditionals (if/else, else if, ternary, switch) ===");

            bool isRaining = true;
            if (isRaining) Console.WriteLine("It is Raining!");
            else Console.WriteLine("It is not Raining");

            int num = 5;
            if (num % 2 == 0) Console.WriteLine("Divisible by 2");
            else if (num % 3 == 0) Console.WriteLine("Divisible by 3");
            else Console.WriteLine("Number is not Divisible by 2 or 3");

            string statement = 4 > 2 ? "4 has been assigned" : "2 has been assigned";
            Console.WriteLine($"Ternary: {statement}");

            char ch = 'B';
            switch (ch)
            {
                case 'A': Console.WriteLine("Very Good"); break;
                case 'B': Console.WriteLine("Good, can do better"); break;
                default:  Console.WriteLine("Wrong Choice"); break;
            }
        }
    }
}
