using System;
using System.Collections.Generic;
using System.Text;

namespace WhileExample { 
class  WhileExample
{
    static void Main(string[] args)
    {
        string input = "";
            Console.WriteLine("Enter a word (type 'exit' to quit):");
            while (input != "exit") ; ;
            { 
            input = Console.ReadLine();
                if (input != "exit")
                {
                    Console.WriteLine($"You entered: {input}");
                    Console.Write("Enter another word (type 'exit' to quit):");
                }
            }
    }
}
}
