using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class JumpGotoStatement
    {
       static void Main()
        {
            Console.WriteLine("first statement: ");
            goto label1;

            Console.WriteLine("second statement: ");

        label1:
            Console.WriteLine("third statement: ");

            Console.WriteLine("end of main method statement");
        }
    }
}
