using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau7
    {
        static void Main()
        //7. to count the number of alphabets, digits and special characters in a string.
        { 
            Console.OutputEncoding=Encoding.UTF8;
            Console.InputEncoding=Encoding.UTF8;

            Console.Write("Nhập một chuỗi: ");
            string input = Console.ReadLine();
            int chuCai = 0, chuSo = 0, kyTuDacBiet = 0;

            foreach (char ch in input)
            {
                if (( ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z'))
                                    {
                    chuCai++;
                }
                else if (ch >= '0' && ch <= '9')
                {
                    chuSo++;
                }
                else
                {
                    kyTuDacBiet++;
                }
            }
            
            Console.WriteLine($"Số chữ cái: {chuCai}");
            Console.WriteLine($"Số chữ số: {chuSo}");
            Console.WriteLine($"Số ký tự đặc biệt: {kyTuDacBiet}");
        }
    }
}
