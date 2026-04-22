using System;

namespace Chapter2
{
    
    class DoWhileLoop
    {
        static void Main(string[] args)
        {
            int number;

            do
            {
                Console.WriteLine("Enter a positive number:");

                
                string? input = Console.ReadLine();
                if (!int.TryParse(input, out number))
                {
                    Console.WriteLine("That's not even a number! Try again.");
                    number = -1; 
                }
                else if (number <= 0)
                {
                    Console.WriteLine("Not positive enough. Try again!");
                }

            } while (number <= 0);

            Console.WriteLine($"Success! You entered: {number}");
        }
    }
}