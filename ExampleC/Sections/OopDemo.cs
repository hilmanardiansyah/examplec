using System;
using CSharpEssentials.Models;

namespace CSharpEssentials.Sections
{
    public static class OopDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 9) OOP (Class, Object, Constructors, Static, Access Modifiers) ===");

            var P = new Person();
            P.GetName();
            P.PrintAll();
            P.RevealSecret();

            P.name = "Priyanshu Bhattacharjee";
            P.age = 17;
            P.GetName();
            P.PrintAll();

            var P1 = new Person("Rohan Mallick", 23);
            P1.GetName();
            P1.PrintAll();

            StaticPerson.Name = "Static Guy";
            StaticPerson.Age = 99;
            StaticPerson.Print();
        }
    }
}
