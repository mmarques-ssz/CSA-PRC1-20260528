using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projRand
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random r;
            r = new Random();

            for (int i = 1; i <= 10; ++i)
            {
                Console.WriteLine(r.Next(2, 100));
            }


        }
    }
}
