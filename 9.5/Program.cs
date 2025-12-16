using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Проверка на палидромность");
            Console.WriteLine($"Введите слово");
            string word = Console.ReadLine();
            string word1 = word.Trim().ToLower();
            int i = 0;
            int j = word1.Length - 1;
            while (i < j && word1[i] == word1[j])
            {
                i++;
                j--;
            }
            Console.WriteLine(i >= j ? $"Слово {word.Trim()} является палиндромом" : $"Слово {word.Trim()} не является палиндромом");
        }
    }
}
