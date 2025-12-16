using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fruct = "яблоко, банан, апельсин, киви, груша";
            Console.WriteLine(fruct);
            string[] fructi = fruct.Split(',');
            for (int i = 0; i < fructi.Length; i++)
            {
                fructi[i] = fructi[i].Trim();
            }
            Array.Sort(fructi);
            for (int i = 0; i < fructi.Length; i++)
            {
                Console.Write(fructi[i] + " ");
            }
            Console.WriteLine();
            string s = string.Join("; ", fructi);
            Console.WriteLine(s);
        }
    }
}
