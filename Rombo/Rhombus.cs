using System;

public class Rhombus
{
    public static void DrawRhombus()
    {
        Console.Write("Ingrese el tamaño del rombo (un número entero): ");

        string input = Console.ReadLine();

        int size = Convert.ToInt32(input);

        Console.WriteLine();

        for (int i = 1; i <= (size + 1) / 2; i++)
        {
            for (int j = 1; j <= (size + 1) / 2 - i; j++)
            {
                Console.Write(" ");
            }
            for (int k = 1; k <= 2 * i - 1; k++)
            {
                Console.Write("#");
            }
            Console.WriteLine();
        }
        for (int i = size / 2; i >= 1; i--)
        {
            for (int j = 1; j <= (size + 1) / 2 - i; j++)
            {
                Console.Write(" ");
            }
            for (int k = 1; k <= 2 * i - 1; k++)
            {
                Console.Write("#");
            }
            Console.WriteLine();
        }
    }
}