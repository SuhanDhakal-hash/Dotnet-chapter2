using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class Dowhile
    {
        static void Main(string[] args)
        {
            int number;
            do
            {
                Console.WriteLine("Enter the positive Number:");
                number = Convert.ToInt32(Console.ReadLine());
            }
            while(number <= 0);
             Console.WriteLine($"You entered: {number}");
        }
    }
}
