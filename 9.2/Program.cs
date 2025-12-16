using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "С# это современный язык программирования.";
            Console.WriteLine(text);
            Console.WriteLine("1. Количество символов: " + text.Length);
            Console.WriteLine("2. Количество слов: " + text.Split(' ').Length);
            Console.WriteLine("3. Позиция слова 'язык': " + text.IndexOf("язык"));
            Console.WriteLine("4. Начинается с 'С#': " + text.StartsWith("С#"));
        }
    }
}
