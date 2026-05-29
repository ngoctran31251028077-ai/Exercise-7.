using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau13
    {
        static void Main()
        //13. to insert a substring before the first occurrence of a string.
        {
            Console.OutputEncoding=Encoding.UTF8;
                Console.InputEncoding=Encoding.UTF8;
            Console.Write("Nhập chuỗi gốc : ");
            string mainString = Console.ReadLine();
            Console.Write("Nhập chuỗi con cần chèn : ");
            string chuoiCanChen = Console.ReadLine();
            Console.Write("Nhập chuỗi cần chèn : ");
            string chuoiChen = Console.ReadLine();

            int index = mainString.IndexOf(chuoiCanChen);

            if (index != -1)
            { 
            string result = mainString.Insert(index, chuoiChen);
                Console.WriteLine("Kết quả sau khi chèn: " + result);

            }
            else
            {
                Console.WriteLine("Chuỗi cần chèn không tồn tại trong chuỗi gốc.");
            }
        }
    }
}

