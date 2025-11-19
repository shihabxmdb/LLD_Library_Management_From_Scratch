using LLD_Library_Management_From_Scratch.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLD_Library_Management_From_Scratch.Models
{
    public class Book
    {
        public string ISBN { get; }
        public string Title { get; }
        public string Author { get; }
        public BookStatus Status { get; set; }

        public Book() { }

        public Book(string isbn, string title, string author)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Status = BookStatus.Available;
        }
    }

}
