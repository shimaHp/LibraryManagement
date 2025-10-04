using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) 
            : base(options) { }




        public DbSet<Book> Books { get; set; }
        public DbSet<Borrower> Borrowers { get; set; }
        public DbSet<Borrowing> Borrowingers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .HasIndex(x => x.ISBN)
                .IsUnique();

            modelBuilder.Entity<Borrower>()
                .HasIndex(b => b.Email)
                .IsUnique();
            modelBuilder.Entity<Borrowing>()
                .HasOne(x=>x.Book)
                .WithMany(x=>x.borrowings)
                .HasForeignKey(x=>x.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Borrowing>()
                .HasOne(x=>x.Borrower)
                .WithMany(x=>x.borrowings)
                .HasForeignKey(x=>x.BorrowerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Book>().HasData(
                new Book {
                    Id = 1,
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    ISBN = "9780132350884",
                    PublishedYear = 2008,
                    TotalCopies = 5,
                    AvailableCopies = 5
                },              
                new Book
                {
                    Id = 2,
                    Title = "The Pragmatic Programmer",
                    Author = "David Thomas",
                    ISBN = "9780135957059",
                    PublishedYear = 2019,
                    TotalCopies = 3,
                    AvailableCopies = 3
                }

                );
                

        }


    }

}
