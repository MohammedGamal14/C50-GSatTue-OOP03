using System;
using System.Collections.Generic;
using System.Text;

namespace oop3
{
    public static class InputHelper
    {
        public static string ReadNonEmptyString(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Invalid input. The value cannot be empty.");
            }
        }

        public static decimal ReadPositiveDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (decimal.TryParse(Console.ReadLine(), out decimal value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Enter a number greater than 0.");
            }
        }

        public static decimal ReadNonNegativeDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0)
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Enter a number greater than or equal to 0.");
            }
        }

        public static int ReadPositiveInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Enter a whole number greater than 0.");
            }
        }
    }
}