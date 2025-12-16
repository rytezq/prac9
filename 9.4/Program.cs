using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string email = "user.example@gmail.com";
            Console.Write(email);
            Console.WriteLine();
            if (email.Contains('@'))
            {
                string[] parts = email.Split('@');
                string username = parts[0];
                string exm = parts[1];

                string zvezdi = new string('*', username.Length);

                string newemail = zvezdi + "@" + exm;
                Console.WriteLine(newemail);
            }
            else
            {
                Console.WriteLine("Not email");
            }
        }
    }
}
