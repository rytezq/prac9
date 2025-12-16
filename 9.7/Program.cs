using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringBuilder SB = new StringBuilder();
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    SB.Append($"{i} x {j} = {i * j}");
                }
            }
            Console.WriteLine(SB.ToString());
        }
    }
}
