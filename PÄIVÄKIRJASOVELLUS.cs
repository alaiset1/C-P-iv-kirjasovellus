using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> merkinnat = new List<string>();
        while (true)
        {
            Console.WriteLine("1 lisää 2 näytä 3 muokkaa 4 poista 5 lopeta");
            string v = Console.ReadLine();
            if (v == "1")
            {
                Console.Write("merkintä: ");
                merkinnat.Add(Console.ReadLine());
            }
            else if (v == "2")
            {
                for (int i = 0; i < merkinnat.Count; i++)
                    Console.WriteLine((i + 1) + ": " + merkinnat[i]);
            }
            else if (v == "3")
            {
                for (int i = 0; i < merkinnat.Count; i++)
                    Console.WriteLine((i + 1) + ": " + merkinnat[i]);
                Console.Write("numero: ");
                int n = int.Parse(Console.ReadLine());
                Console.Write("uusi: ");
                merkinnat[n - 1] = Console.ReadLine();
            }
            else if (v == "4")
            {
                for (int i = 0; i < merkinnat.Count; i++)
                    Console.WriteLine((i + 1) + ": " + merkinnat[i]);
                Console.Write("numero: ");
                int n = int.Parse(Console.ReadLine());
                merkinnat.RemoveAt(n - 1);
            }
            else if (v == "5")
            {
                break;
            }
        }
    }
}