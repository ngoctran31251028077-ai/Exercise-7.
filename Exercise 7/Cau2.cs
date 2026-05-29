using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau2
    {
        static void Main()
        //2. to find the length of a string without using a library function.
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập một chuỗi: ");
            string input = Console.ReadLine();
            int length = 0;
            foreach (char c in input)
            {
                length++;
            }
            Console.WriteLine("Độ dài của chuỗi là: " + length);
        }
    }
}
