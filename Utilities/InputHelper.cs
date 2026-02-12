using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Utilities
{
    internal class InputHelper
    {
        public static int ReadInt()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int result))
                    return result;
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }

        public static string ReadString()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;
                Console.WriteLine("Input cannot be empty. Please enter a valid string.");
            }
        }
    }
}
