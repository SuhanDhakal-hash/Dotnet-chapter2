using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
     class JumpBreakStatement
    {
        static void Main()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"I : {i}");
            }
            Console.WriteLine("out of for-loop");
        }
    }
}
