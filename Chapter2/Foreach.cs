using System;

namespace Chapter2
{
    class Foreach 
    {
        static void Main()
        {
            int[] IntArray = { 1, 2, 3, 4, 5, 6, 7 };

            Console.WriteLine("print array elements using foreach loop");

            foreach (int item in IntArray)
            {
                Console.WriteLine(item);
            }
        }
    }
}


