using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau10
    {
        static void Main()
        //10. to search for the position of a substring within a string.
        { 
            Console.OutputEncoding=Encoding.UTF8;
            Console.InputEncoding=Encoding.UTF8;

            Console.Write("Nhập vào chuỗi chính: ");
            string mainString = Console.ReadLine();
            Console.Write("Nhập vào chuỗi con: ");
            string subString = Console.ReadLine();

            int position = mainString.IndexOf(subString);
            if (position != -1)
            {
                Console.WriteLine($"Chuỗi con bắt đầu tại vị trí: {position}");
            }
            else
            {
                Console.WriteLine("Chuỗi con không tồn tại trong chuỗi chính.");
            }
        }
    }
}
