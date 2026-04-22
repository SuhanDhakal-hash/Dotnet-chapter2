using System;

namespace Chapter2
{
    class IfStatementExample
    {
        static void Main()
        {
            Console.WriteLine("Enter a day number (1-7):");

            
            int n = Convert.ToInt32(Console.ReadLine());

            
            string day = n switch
            {
                1 => "Monday",
                2 => "Tuesday",
                3 => "Wednesday",
                4 => "Thursday",
                5 => "Friday",
                6 => "Saturday",
                7 => "Sunday",
                _ => "Invalid input"             };

            
            Console.WriteLine(day);
        }
    }
}