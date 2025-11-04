using Microsoft.EntityFrameworkCore;
using BooksInventoryApp.Models;
using System;

namespace BooksInventoryApp.Data
{
    public class BookDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Using SQL Server LocalDB
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=BooksInventoryDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Book entity
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.ISBN);
                entity.Property(e => e.ISBN).IsRequired();
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.AuthorName).IsRequired();
            });

            // Seed initial data with STATIC dates
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    ISBN = "9780132350884",
                    Title = "Clean Code: A Handbook of Agile Software Craftsmanship",
                    AuthorName = "Robert C. Martin",
                    Publisher = "Prentice Hall",
                    PublicationYear = 2008,
                    Category = "Programming",
                    Price = 42.99m,
                    QuantityInStock = 15,
                    Description = "Even bad code can function. But if code isn't clean, it can bring a development organization to its knees.",
                    Status = "Available",
                    DateAdded = new DateTime(2024, 1, 15, 10, 0, 0)
                },
                new Book
                {
                    ISBN = "9780134685991",
                    Title = "Effective Java",
                    AuthorName = "Joshua Bloch",
                    Publisher = "Addison-Wesley",
                    PublicationYear = 2017,
                    Category = "Programming",
                    Price = 54.99m,
                    QuantityInStock = 12,
                    Description = "The Definitive Guide to Java Platform Best Practices. Updated for Java 7, 8, and 9.",
                    Status = "Available",
                    DateAdded = new DateTime(2024, 2, 20, 14, 30, 0)
                },
                new Book
                {
                    ISBN = "9781617294136",
                    Title = "Designing Data-Intensive Applications",
                    AuthorName = "Martin Kleppmann",
                    Publisher = "O'Reilly Media",
                    PublicationYear = 2017,
                    Category = "Database",
                    Price = 59.99m,
                    QuantityInStock = 8,
                    Description = "The Big Ideas Behind Reliable, Scalable, and Maintainable Systems.",
                    Status = "Available",
                    DateAdded = new DateTime(2024, 3, 10, 9, 15, 0)
                },
                new Book
                {
                    ISBN = "9780201633610",
                    Title = "Design Patterns: Elements of Reusable Object-Oriented Software",
                    AuthorName = "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides",
                    Publisher = "Addison-Wesley",
                    PublicationYear = 1994,
                    Category = "Software Engineering",
                    Price = 64.99m,
                    QuantityInStock = 5,
                    Description = "Capturing a wealth of experience about the design of object-oriented software.",
                    Status = "Available",
                    DateAdded = new DateTime(2024, 4, 5, 11, 45, 0)
                },
                new Book
                {
                    ISBN = "9780735619678",
                    Title = "Code Complete",
                    AuthorName = "Steve McConnell",
                    Publisher = "Microsoft Press",
                    PublicationYear = 2004,
                    Category = "Software Engineering",
                    Price = 49.99m,
                    QuantityInStock = 10,
                    Description = "A Practical Handbook of Software Construction, Second Edition.",
                    Status = "Available",
                    DateAdded = new DateTime(2024, 5, 12, 16, 20, 0)
                }
            );
        }
    }
}