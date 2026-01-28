using System;

class Program
{
    private static void Main()
    {
        Console.Write("start:");
        if(!int.TryParse(Console.ReadLine(), out int start)) return;
        
        Console.Write("end:");
        if(!int.TryParse(Console.ReadLine(), out int end)) return;
        
        if (start > end)
        {
            int temp = start;
            start = end;
            end = temp;
        }

        for (int i = start; i <= end; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.WriteLine("FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (i % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                Console.WriteLine(i);
            }
        }
    }
}