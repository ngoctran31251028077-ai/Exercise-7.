using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau3
    {
        static void Main()
        //3. to separate individual characters from a string.
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập một chuỗi: ");
            string input = Console.ReadLine();

            Console.WriteLine("Các ký tự trong chuỗi là:");
            foreach (char ch in input)
            {
                Console.WriteLine(ch + " ");
            }
        }
    }
}
