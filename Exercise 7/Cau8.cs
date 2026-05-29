using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_7
{
    internal class Cau8
    {
        static void Main()
        //8. to count the number of vowels or consonants in a string.
        {
            Console.OutputEncoding=Encoding.UTF8;
            Console.InputEncoding=Encoding.UTF8;

            Console.Write("Nhập vào một chuỗi: ");
            string input = Console.ReadLine();
            int nguyenAm = 0, phuAm = 0;

            foreach (char ch in input)
            {
                if ("ueoaiUEOAI".Contains(ch))
                {
                    nguyenAm++;
                }
                else if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z'))
                {
                    phuAm++;
                }
            }

            Console.WriteLine($"Số nguyên âm: {nguyenAm}");
            Console.WriteLine($"Số phụ âm: {phuAm}");
        }
    }
}
