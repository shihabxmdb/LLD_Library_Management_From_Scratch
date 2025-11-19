using LLD_Library_Management_From_Scratch.Enums;
using LLD_Library_Management_From_Scratch.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLD_Library_Management_From_Scratch
{
    public class Admin 
    {
        private readonly AppDbContext _dbContext;
        public Admin(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void AddBook(Book book)
        {
            _dbContext.Books.Add(book);
            _dbContext.SaveChanges();
        }
        public void RemoveBook(Book book)
        {
            _dbContext.Books.Remove(book);
            _dbContext.SaveChanges();
        }
        public void AddMember(Member member)
        {
            _dbContext.Members.Add(member);
            _dbContext.SaveChanges();
        }

        public void RemoveMember(Member member)
        {
            _dbContext.Members.Remove(member);
            _dbContext.SaveChanges();
        }

        public void IssueBook(Book book, Member member)
        {
            // 1. Check if the book is available
            if (book.Status != BookStatus.Available)
            {
                Console.WriteLine($"Error: Book '{book.Title}' is currently {book.Status}. Cannot issue.");
                return;
            }

            // 2. Create the Transaction using the actual book and member IDs
            var transaction = new Transaction(book.ISBN, member.Id)
            {
                IssueDate = DateTime.Now
                // Note: ReturnDate remains null
            };

            // 3. Update the Book Status to reflect it is now issued
            book.Status = BookStatus.Borrowed;
            _dbContext.Books.Update(book);

            // 4. Save the transaction and the updated book record
            _dbContext.Transactions.Add(transaction);
            _dbContext.SaveChanges();
            Console.WriteLine($"Successfully issued '{book.Title}' to Member ID {member.Id}.");
        }

        public void ReturnBook(Book book, Member member)
        {
            // 1. Find the outstanding transaction for this book and member
            var found = _dbContext.Transactions
                .FirstOrDefault(x => x.BookISBN == book.ISBN && x.MemberID == member.Id && x.ReturnDate == null);

            if (found != null)
            {
                // 2. Update the transaction's Return Date
                found.ReturnDate = DateTime.Now;
                _dbContext.Transactions.Update(found);

                // 3. Update the Book Status back to Available
                book.Status = BookStatus.Available;
                _dbContext.Books.Update(book);

                // 4. Save changes
                _dbContext.SaveChanges();
                Console.WriteLine($"Successfully returned '{book.Title}' by Member ID {member.Id}.");
            }
            else
            {
                Console.WriteLine($"No active issue record found for Book '{book.Title}' and Member ID {member.Id}.");
            }
        }

    }
}
