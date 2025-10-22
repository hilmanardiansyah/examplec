using System;

namespace CSharpEssentials.Sections
{
    public static class CommentsAndTypes
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 2) Comments, Variables & Data Types ===");

            // Single-line comment

            /*
             * Multi-line comment
             * Baris 2
             */

            int roll_no = 12;
            Console.WriteLine($"roll_no = {roll_no}");

            int iNum = 12;
            long lNum = 12L;
            byte bNum = 12;
            float fNum = 12f;
            double dNum = 12345.6789;
            decimal mNum = 12324.33M;
            char ch = 'A';
            bool isRaining = true;
            string fullName = "Priyanshu Bhattacharjee";

            Console.WriteLine($"int:{iNum}, long:{lNum}, byte:{bNum}, float:{fNum}, double:{dNum}, decimal:{mNum}");
            Console.WriteLine($"char:{ch}, bool:{isRaining}, string:{fullName}");

            string concat = "Hello, " + "Priyanshu";
            Console.WriteLine(concat);
        }
    }
}
