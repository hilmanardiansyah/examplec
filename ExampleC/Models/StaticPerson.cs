using System;

namespace CSharpEssentials.Models
{
    // Static class: hanya static members
    public static class StaticPerson
    {
        public static string Name;
        public static int Age;

        public static void Print()
        {
            Console.WriteLine($"[StaticPerson] Name={Name}, Age={Age}");
        }
    }
}
