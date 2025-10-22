using System;

namespace CSharpEssentials.Models
{
    public class Person
    {
        public string name;
        public int age;

        private string secretNote = "This is private";

        public Person()
        {
            name = "Default Human";
            age = 0;
        }

        public Person(string _name, int _age)
        {
            name = _name;
            age = _age;
        }

        public void GetName()
        {
            Console.WriteLine(name);
        }

        public void PrintAll()
        {
            Console.WriteLine($"Name: {name}, Age: {age}");
        }

        public void RevealSecret()
        {
            Console.WriteLine($"(private) secretNote: {secretNote}");
        }
    }
}
