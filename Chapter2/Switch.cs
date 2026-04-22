using System;

namespace Chapter2
{
    class SwitchStatement
    {
        static void Main(string[] args)
        {
            string input = "C#";

            switch (input)
            {
                
                case "C#":
                case "Java":
                case "C":
                    Console.WriteLine("It is a programming language.");
                    break;
                default:
                    Console.WriteLine("Invalid programming language.");
                    break;
            }
        }
    }
}