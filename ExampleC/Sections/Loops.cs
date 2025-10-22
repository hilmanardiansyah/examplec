using System;

namespace CSharpEssentials.Sections
{
    public static class Loops
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 6) Loops (for, while, do-while, break/continue) ===");

            for (int i = 0; i < 10; i++)
                Console.WriteLine($"For loop: Hello, World! {i}");

            int num = 2;
            for (int i = 0; i < 12; i++)
                Console.WriteLine($"{num} * {i} = {num * i}");

            int n = 4;
            int fac = 1;
            for (int i = n; i > 0; i--) fac *= i;
            Console.WriteLine($"Factorial of {n} = {fac}");

            int w = 0;
            while (w < 5)
            {
                Console.WriteLine($"While loop: {w}");
                w += 1;
                if (w == 2)
                {
                    Console.WriteLine("  continue at w==2");
                    continue;
                }
            }

            int count = 0;
            do
            {
                Console.WriteLine($"Do-while: {count}");
                count += 1;
                if (count == 3)
                {
                    Console.WriteLine("  break at count==3");
                    break;
                }
            } while (count <= 100);
        }
    }
}
