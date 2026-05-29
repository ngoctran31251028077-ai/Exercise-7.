using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau9
    {
        static void Main()
        //9. to check whether a given substring is present in the given string.
        { 
            Console.OutputEncoding=Encoding.UTF8;
            Console.InputEncoding=Encoding.UTF8;

            Console.Write("Nhập vào chuỗi chính: ");
            string mainString = Console.ReadLine();
            Console.Write("Nhập vào chuỗi con: ");
            string subString = Console.ReadLine();

            if (mainString.Contains(subString))
            {
                Console.WriteLine("Chuỗi con có tồn tại trong chuỗi chính.");
            }
            else
            {
                Console.WriteLine("Chuỗi con không tồn tại trong chuỗi chính.");
            }
        }
    }
}
