using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string phone = "+79161234567";
            string part0 = phone.Substring(2, 3);
            string part1 = phone.Substring(5, 3);
            string part2 = phone.Substring(8, 2);
            string part3 = phone.Substring(10, 2);
            string iphone = $"+7 ({part0}) {part1}-{part2}-{part3}";
            Console.WriteLine(iphone);
        }
    }
}
