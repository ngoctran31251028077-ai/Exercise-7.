using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau11
    {
        static void Main()
        //11. to check whether a character is an alphabet and not and if so, check for the case.
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Write("Nhập vào một ký tự: ");
            char ch = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if (char.IsLetter(ch))
            {
                Console.WriteLine($"'{ch}' là một chữ cái.");
                if (char.IsUpper(ch))
                {
                    Console.WriteLine($"'{ch}' là chữ hoa.");
                }
                else
                {
                    Console.WriteLine($"'{ch}' là chữ thường.");
                }
            }
            else
            {
                Console.WriteLine($"'{ch}' không phải là một chữ cái.");
            }
        }
    }
}
