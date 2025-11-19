using LLD_Library_Management_From_Scratch.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLD_Library_Management_From_Scratch
{
    public class AppDbContext : DbContext
    {
        private readonly string _connectionString;

        public AppDbContext()
        {

            _connectionString = "Server=.;Database=LLD_Library;User Id=lld_library;Password=123456;Trust Server Certificate=true;";

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(entity =>
            {
                entity.ToTable("Books");

                entity.HasKey(b => b.ISBN);

                //entity.Property(u => u.Id)
                //    .ValueGeneratedNever(); // Prevents auto-increment

                entity.Property(u => u.Title)
                    .IsRequired();

                entity.Property(u => u.Author)
                    .IsRequired();

                entity.Property(u => u.Status)
                    .IsRequired()
                    .HasConversion<string>();// Store enum as string

                //entity.HasData(SeedUser.GetUsers());
            });

            modelBuilder.Entity<Member>(entity =>
            {
                entity.ToTable("Members");

                entity.HasKey(m => m.Id);

                entity.Property(u => u.Id)
                    .ValueGeneratedNever(); // Prevents auto-increment

                entity.Property(u => u.Name)
                    .IsRequired();

                //entity.HasData(SeedUser.GetUsers());
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("Transactions");
                
                entity.Property(u => u.BookISBN)
                    .IsRequired();

                entity.Property(u => u.MemberID)
                    .IsRequired();

                //entity.Property(u => u.Id)
                //    .ValueGeneratedNever(); // Prevents auto-increment

                entity.Property(u => u.IssueDate)
                    .IsRequired();

                //entity.HasData(SeedUser.GetUsers());
            });

            base.OnModelCreating(modelBuilder);

        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}
