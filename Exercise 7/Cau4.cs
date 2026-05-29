using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau4
    {
        static void Main()
        //4. to print individual characters of the string in reverse order.
        {
            Console.InputEncoding=Encoding.UTF8;
            Console.OutputEncoding=Encoding.UTF8;
            
            Console.Write("Nhập một chuỗi: ");
            string input = Console.ReadLine();

            Console.WriteLine("Các ký tự trong chuỗi theo thứ tự ngược lại là:");
            for (int i = input.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(input[i] + " ");
            }
        }
    }
}
