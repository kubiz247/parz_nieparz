using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace parz_nieparz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj limit: ");
            int limit = int.Parse(Console.ReadLine());

            for (int i = 0; i <= limit; i++)
            {
                Console.WriteLine($"{i} {(i % 2 == 0 ? "EVEN" : "ODD")}");
            }
        }
    }
}
