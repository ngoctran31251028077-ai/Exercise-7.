using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau5
    {
        static void Main()
        //5. to count the total number of words in a string.
        { 
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Nhập một chuỗi: ");
            string input = Console.ReadLine();

            string[] words = input.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int wordCount = words.Length;

            Console.WriteLine("Số từ trong chuỗi là: " + wordCount);
        }
    }
}
