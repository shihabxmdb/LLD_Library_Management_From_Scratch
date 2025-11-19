using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLD_Library_Management_From_Scratch.Models
{
    public class Member
    {
        public int Id { get; }
        public string Name { get; }
        public List<Book> BorrowedBooks { get; } = new();

        public Member(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

}
