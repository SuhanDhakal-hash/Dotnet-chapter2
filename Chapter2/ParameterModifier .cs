using System;

namespace Chapter2
{
    internal class ParameterModifier
    {
        
        static int Sum(params int[] numbers)
        {
            int total = 0;

            foreach (int num in numbers)
            {
                total += num;
            }

            return total;
        }

        static void Main()
        {
            Console.WriteLine($"Sum 1: {Sum(1, 2, 3)}");
            Console.WriteLine($"Sum 2: {Sum(10, 30, 3, 40)}");

            Console.ReadKey();
        }
    }
}