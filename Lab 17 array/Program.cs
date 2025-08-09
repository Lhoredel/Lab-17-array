using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_17_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[8];

            for (int i = 0; i < 8; i++)
            {
                Console.Write($"Enter whole number {i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out numbers[i]) || numbers[i] < 0)
                {
                    Console.Write("Invalid input. Enter a positive whole number: ");
                }

                bool isPrime = IsPrime(numbers[i]);
                string binary = Convert.ToString(numbers[i], 2);
                string evenOdd = numbers[i] % 2 == 0 ? "Even" : "Odd";

                Console.WriteLine($"Number: {numbers[i]} | Prime: {isPrime} | Binary: {binary} | {evenOdd}\n");
            }
        }

        static bool IsPrime(int num)
        {
            if (num < 2) return false;
            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                    return false;
            }
            return true;
        }
    }
    }

