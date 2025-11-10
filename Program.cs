using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_Sort_Reverse_Remove_and_find
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Skapa en integer-array med dessa nummer
            int[] numbers = { 45, 12, 78, 34, 89, 23 };

            // 2. Skriv ut original-arrayen
            Console.WriteLine("Original array:");
            PrintArray(numbers);

            // 3. Sortera arrayen i stigande ordning och skriv ut den
            Array.Sort(numbers);
            Console.WriteLine("\nArray i stigande ordning:");
            PrintArray(numbers);

            // 4. Vänd arrayen och skriv ut den
            Array.Reverse(numbers);
            Console.WriteLine("\nArray i omvänd ordning:");
            PrintArray(numbers);

            // 5. Ta bort nummer 78 från arrayen och skriv ut resultatet
            numbers = numbers.Where(n => n != 78).ToArray();
            Console.WriteLine("\nArray efter att ha tagit bort 78:");
            PrintArray(numbers);

            // 6. Hitta index för talet 34
            int index = Array.IndexOf(numbers, 34);
            if (index != -1)
            {
                Console.WriteLine($"\nNumret 34 finns på index: {index}");
            }
            else
            {
                Console.WriteLine("\nNumret 34 finns inte i arrayen.");
            }

            // Håll fönstret öppet
            Console.WriteLine("\nTryck på valfri tangent för att avsluta...");
            Console.ReadKey();
        }

        // Hjälpmetod för att skriva ut arrayen snyggt
        static void PrintArray(int[] arr)
        {
            foreach (int num in arr)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }
    }
}
        
    

