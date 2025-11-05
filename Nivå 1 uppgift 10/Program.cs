using System;

namespace Nivå_1_uppgift_10
{
    class Program
    {
        static void Main(string[] args)
        {
            int jamna = 0;
            int i = 1;
            
            while( i <= 10)
                            {
                i++;
                Console.WriteLine("skriv ett heltal");
                int tal1 = int.Parse(Console.ReadLine());
                if (tal1 % 2 == 0)
                {
                    jamna++;
                }
            }
            Console.WriteLine(jamna + " tal var jämna");

        }
    }
}
