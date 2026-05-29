using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau1
    {
        static void Main()
        //1. to input a string and print it.
        { 
            Console.InputEncoding=Encoding.UTF8;
            Console.OutputEncoding=Encoding.UTF8;
            Console.Write("Nhập một chuỗi: ");
            string input = Console.ReadLine();
            Console.WriteLine("Bạn nhập : " + input);
        }
    }
}
