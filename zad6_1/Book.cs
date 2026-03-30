using System;
using System.Collections.Generic;
using System.Text;

namespace zad6_1
{
    public class Book
    {
        public string title = "Неизвестно";
        public string author;
        public int year;

        public void DisplayInfo()
        {
            Console.WriteLine($"Название: {title}, Автор: {author}, Год: {year}");
        }
    }
}
