using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLD_Library_Management_From_Scratch.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string BookISBN { get; set; }
        public int MemberID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        //public Book? Book { get; set; }
        //public Member? Member { get; set; }

        public Transaction() { }

        public Transaction(string isbn,int id)
        {
            BookISBN = isbn;
            MemberID = id;
        } 

    }
}
