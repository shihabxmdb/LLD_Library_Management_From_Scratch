
using LLD_Library_Management_From_Scratch;
using LLD_Library_Management_From_Scratch.Enums;
using LLD_Library_Management_From_Scratch.Models;


//Console.WriteLine("********Add a Book**********");
var admin = new Admin(new AppDbContext());
var book1 = new Book("ISBN-1", "7 Habits", "John");
//book1.Status = BookStatus.Available;
//admin.AddBook(book1);

//*****************************************************
Console.WriteLine("********Add a Member**********");
var member1 = new Member(101,"Tashrif");
//admin.AddMember(member1);

//********************************************************
Console.WriteLine("********Add a Transaction**********");
//admin.IssueBook(book1, member1);

//********************************************************
Console.WriteLine("********Remove a Transaction**********");
admin.ReturnBook(book1, member1);