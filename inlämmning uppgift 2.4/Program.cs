using System;

namespace inlammning_uppgift_2._4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vad är lönen för en av dina anställda?");
            int lön1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Vad är lönen för en av dina andra anställda?");
            int lön2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Vad är lönen för din tredje anställda?");
            int lön3 = int.Parse(Console.ReadLine());

            int medelvärde = (lön1 + lön2 + lön3) / 3;
            Console.WriteLine($"Medelvärdet för dina anställdas löner är {medelvärde}");

        }
    }
}