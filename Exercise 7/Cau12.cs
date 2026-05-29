using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau12
    {
        static void Main()
        //12. to find the number of times a substring appears in a given string.
        {
            Console.Write("Nhập vào chuỗi chính: ");
            string mainString = Console.ReadLine();
            Console.Write("Nhập vào chuỗi con: ");
            string subString = Console.ReadLine();

            int count = 0;
            int index = 0;

            while ((index = mainString.IndexOf(subString, index)) != -1)
            {
                count++;
                index += subString.Length;
            }

            Console.WriteLine($"Chuỗi con xuất hiện {count} lần trong chuỗi chính.");
        }

    }
}
