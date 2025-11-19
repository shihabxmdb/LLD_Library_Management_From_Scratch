using LLD_Library_Management_From_Scratch.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLD_Library_Management_From_Scratch
{
    public class Library
    {
        public List<Book> Books { get; set; }= new ();
        public List<Member> Members { get; set; } = new List<Member>();
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();


    }
}
