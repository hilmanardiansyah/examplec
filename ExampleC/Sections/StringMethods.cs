using System;
using System.Linq;

namespace CSharpEssentials.Sections
{
    public static class StringMethods
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 3) String Methods & Indexing ===");

            string s = "Priyanshu";
            Console.WriteLine($"Length(\"{s}\") = {s.Length}");

            string first = "Priyanshu";
            string second = "Priyanshu";
            Console.WriteLine($"Equals => {first.Equals(second)}");

            Console.WriteLine($"IndexOf(\"P\") in \"{first}\" = {first.IndexOf("P")}");
            Console.WriteLine($"ElementAt(0) in \"{first}\" = {first.ElementAt(0)}");
        }
    }
}
