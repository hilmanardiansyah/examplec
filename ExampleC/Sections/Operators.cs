using System;

namespace CSharpEssentials.Sections
{
    public static class Operators
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 4) Operators ===");

            int a = 8, b = 3;

            // Arithmetic
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a / b = {a / b}");
            Console.WriteLine($"a % b = {a % b}");

            // Relational
            Console.WriteLine($"a == b? {a == b}");
            Console.WriteLine($"a != b? {a != b}");
            Console.WriteLine($"a > b? {a > b}");
            Console.WriteLine($"a < b? {a < b}");
            Console.WriteLine($"a >= b? {a >= b}");
            Console.WriteLine($"a <= b? {a <= b}");

            // Logical
            bool x = true, y = false;
            Console.WriteLine($"x&&y={x && y}, x||y={x || y}, !x={!x}");

            // Assignment
            int c = 5;
            c += 10; // 15
            c *= 2;  // 30
            Console.WriteLine($"c after ops = {c}");

            // Bitwise
            int p = 6; // 110
            int q = 3; // 011
            Console.WriteLine($"p & q = {p & q}");
            Console.WriteLine($"p | q = {p | q}");
            Console.WriteLine($"p ^ q = {p ^ q}");
            Console.WriteLine($"~p = {~p}");
            Console.WriteLine($"p << 1 = {p << 1}");
            Console.WriteLine($"p >> 1 = {p >> 1}");

            // Precedence
            int precedence = 2 + 3 * 4; // 14
            Console.WriteLine($"2 + 3 * 4 = {precedence}");
        }
    }
}
