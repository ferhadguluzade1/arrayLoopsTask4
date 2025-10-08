using System;

public class Program
{
    public static void Main(string[] args)
    {
        int[] a = { 1, 3, 5, 7, 2, 4, 6, 8, 9, 12, 11, 13, 15 };
        Console.WriteLine("serti odeyen ededler:");

        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] % 3 == 0 && a[i] % 2 != 0)
            {
                Console.WriteLine(a[i]);
            }
        }
    }
}
