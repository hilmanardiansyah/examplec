using System;
using CSharpEssentials.Sections;

namespace CSharpEssentials
{
    class Program
    {
        static void Main(string[] args)
        {
            Intro.Run();
            CommentsAndTypes.Run();
            StringMethods.Run();
            Operators.Run();
            Conditionals.Run();
            Loops.Run();
            Arrays.Run();
            Functions.Run();
            OopDemo.Run();

            Console.WriteLine("\n=== Done. Press any key to exit... ===");
            Console.ReadKey();
        }
    }
}
