using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace practica11
{
    internal class Book
    {
        private string title;
        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Название книги не может быть пустым");
                }
                else
                {
                    title = value;
                }
            }
        }
        public int Pages { get; set; } = 1;
        public bool IsLong
        {
            get { return Pages > 300; }
        }

        public Book(string title)
        {
            Title = title;
        }
        public void Info()
        {
            Console.WriteLine($"Книга: {Title}, старниц: {Pages}, длинная: {(IsLong ? "да" : "нет")}");
        }
    }
}
