using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number to print its multiplication table: ");

        // Read user input and convert to integer
        int number = int.Parse(Console.ReadLine());

        Console.WriteLine($"\nMultiplication Table for {number}:\n");

        // Loop from 1 to 12 to print the table
        for (int i = 1; i <= 12; i++)
        {
            Console.WriteLine($"{number} x {i} = {number * i}");
        }
    }
}
