using System;
using System.Linq;

namespace CSharpEssentials.Sections
{
    public static class Arrays
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 7) Arrays ===");

            int[] val1 = { 1, 2, 3, 4 };
            int[] val2 = new int[4] { 1, 2, 3, 4 };

            Console.WriteLine($"val1[2] = {val1[2]}");
            Console.WriteLine($"val1.Length = {val1.Length}");

            int[] arr = { 9, 3, 8, 2, 5 };
            Array.Sort(arr);
            Console.WriteLine("Sorted arr = " + string.Join(", ", arr));

            int idx = Array.IndexOf(arr, 2);
            Console.WriteLine($"IndexOf 2 in sorted arr = {idx}");

            int[] nums = { 9, 3, 8, 2, 5 };
            Console.WriteLine($"Max={nums.Max()}, Min={nums.Min()}, Sum={nums.Sum()}");
        }
    }
}
