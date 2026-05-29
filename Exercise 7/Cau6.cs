using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau6
    {
        static void Main()
        //6. to compare two strings without using a string library functions.
        {
            Console.OutputEncoding=Encoding.UTF8;
            Console.InputEncoding=Encoding.UTF8;

            Console.WriteLine("Nhập chuỗi thứ nhất: ");
            string str1 = Console.ReadLine();
            Console.WriteLine("Nhập chuỗi thứ hai: ");
            string str2 = Console.ReadLine();

            bool giongNhau = true;

            if (str1.Length != str2.Length)
            {
                giongNhau = false;
            }
            else
            {
                for (int i = 0; i < str1.Length; i++)
                {
                    if (str1[i] != str2[i])
                    {
                        giongNhau = false;
                        break;
                    }
                }
            }

            if (giongNhau)
            {
                Console.WriteLine("Hai chuỗi giống nhau.");
            }
            else
            {
                Console.WriteLine("Hai chuỗi khác nhau.");
            }
        }
    }
}
