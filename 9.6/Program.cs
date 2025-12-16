using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringBuilder SB = new StringBuilder();
            SB.Append("1,");
            SB.Append("2,");
            SB.Append("3,");
            SB.Append("4,");
            SB.Append("5,");
            SB.Append("6,");
            SB.Append("7,");
            SB.Append("8,");
            SB.Append("9,");
            SB.Append("10,");
            SB.Remove(SB.Length - 1, 1);
            SB.Insert(0, "Числа: ");
            SB.Insert(SB.Length, ".");
            Console.WriteLine(SB.ToString());
        }
    }
}
