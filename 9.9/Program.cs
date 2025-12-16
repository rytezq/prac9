using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите слово на английском: ");
            string word = Console.ReadLine();
            StringBuilder sb = new StringBuilder();
            foreach (char c in word)
            {
                if (c >= 'a' && c <= 'z')
                {
                    char shift = (char)(c + 3);

                    if (shift > 'z')
                    {
                        shift = (char)(shift - 26);
                    }

                    sb.Append(shift);
                }
            }
            Console.WriteLine("Зашифрованное слово: " + sb.ToString());
        }
    }
}
