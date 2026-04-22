using System;

namespace Chapter2
{
    class Throw
    {
        static void Main()
        {
            
            try
            {
                CheckAge(20); 
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }

        static void CheckAge(int age) 
        {
           
            if (age < 18)
            {
                
                throw new ArgumentException("Age must be 18 or above.");
            }

            
            Console.WriteLine("Access granted!");
        }
    }
}