using System;

namespace CSharpEssentials.Sections
{
    public static class Functions
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 8) Functions / Methods ===");
            PrintName("Priyanshu");
            int doubled = DoubleIt(21);
            Console.WriteLine($"DoubleIt(21) = {doubled}");
        }

        public static void PrintName(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }

        public static int DoubleIt(int n)
        {
            return n * 2;
        }
    }
}
