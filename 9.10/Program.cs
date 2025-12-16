using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            StringBuilder sb = new StringBuilder();
            sb.Append((char)random.Next('a', 'z'));
            sb.Append((char)random.Next('a', 'z'));
            sb.Append((char)random.Next('a', 'z'));
            sb.Append(random.Next(0, 10));
            sb.Append(random.Next(0, 10));
            sb.Append(random.Next(0, 10));
            sb.Append((char)random.Next('A', 'Z'));
            sb.Append((char)random.Next('A', 'Z'));
            string parol = sb.ToString();
            char[] chars = parol.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                int j = random.Next(chars.Length);
                char temp = chars[i];
                chars[i] = chars[j];
                chars[j] = temp;
            }
            Console.WriteLine("Пароль: " + new string(chars));
        }
    }
}
