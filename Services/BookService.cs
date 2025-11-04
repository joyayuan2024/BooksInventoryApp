using BooksInventoryApp.Data;
using BooksInventoryApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BooksInventoryApp.Services
{
    public class BookService
    {
        private readonly BookDbContext _context;

        public BookService()
        {
            _context = new BookDbContext();
        }

        // CREATE - Add new book
        public bool AddBook(Book book)
        {
            try
            {
                // Check if ISBN already exists
                if (_context.Books.Any(b => b.ISBN == book.ISBN))
                {
                    throw new Exception("A book with this ISBN already exists!");
                }

                book.DateAdded = DateTime.Now;
                _context.Books.Add(book);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding book: {ex.Message}");
            }
        }

        // READ - Get all books
        public List<Book> GetAllBooks()
        {
            try
            {
                return _context.Books.OrderBy(b => b.Title).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving books: {ex.Message}");
            }
        }

        // READ - Get book by ISBN
        public Book GetBookByISBN(string isbn)
        {
            try
            {
                var book = _context.Books.Find(isbn);
                if (book == null)
                {
                    throw new Exception("Book not found!");
                }
                return book;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving book: {ex.Message}");
            }
        }

        // READ - Search books
        public List<Book> SearchBooks(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return GetAllBooks();
                }

                searchTerm = searchTerm.ToLower();
                return _context.Books
                    .Where(b => b.ISBN.ToLower().Contains(searchTerm) ||
                               b.Title.ToLower().Contains(searchTerm) ||
                               b.AuthorName.ToLower().Contains(searchTerm) ||
                               b.Publisher.ToLower().Contains(searchTerm) ||
                               b.Category.ToLower().Contains(searchTerm) ||
                               b.Description.ToLower().Contains(searchTerm))
                    .OrderBy(b => b.Title)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching books: {ex.Message}");
            }
        }

        // READ - Filter by category
        public List<Book> GetBooksByCategory(string category)
        {
            try
            {
                return _context.Books
                    .Where(b => b.Category == category)
                    .OrderBy(b => b.Title)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error filtering books: {ex.Message}");
            }
        }

        // UPDATE - Update existing book
        public bool UpdateBook(Book book)
        {
            try
            {
                var existingBook = _context.Books.Find(book.ISBN);
                if (existingBook == null)
                {
                    throw new Exception("Book not found!");
                }

                existingBook.Title = book.Title;
                existingBook.AuthorName = book.AuthorName;
                existingBook.Publisher = book.Publisher;
                existingBook.PublicationYear = book.PublicationYear;
                existingBook.Category = book.Category;
                existingBook.Price = book.Price;
                existingBook.QuantityInStock = book.QuantityInStock;
                existingBook.Description = book.Description;
                existingBook.Status = book.Status;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating book: {ex.Message}");
            }
        }

        // DELETE - Delete book
        public bool DeleteBook(string isbn)
        {
            try
            {
                var book = _context.Books.Find(isbn);
                if (book == null)
                {
                    throw new Exception("Book not found!");
                }

                _context.Books.Remove(book);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting book: {ex.Message}");
            }
        }

        // Get statistics
        public Dictionary<string, object> GetStatistics()
        {
            try
            {
                var stats = new Dictionary<string, object>
                {
                    ["TotalBooks"] = _context.Books.Count(),
                    ["TotalQuantity"] = _context.Books.Sum(b => b.QuantityInStock),
                    ["AvailableBooks"] = _context.Books.Count(b => b.Status == "Available"),
                    ["OutOfStock"] = _context.Books.Count(b => b.Status == "Out of Stock"),
                    ["TotalValue"] = _context.Books.Sum(b => (double)(b.Price * b.QuantityInStock)),
                    ["AveragePrice"] = _context.Books.Average(b => (double)b.Price)
                };
                return stats;
            }
            catch
            {
                return new Dictionary<string, object>();
            }
        }

        // Get all categories
        public List<string> GetAllCategories()
        {
            try
            {
                return _context.Books
                    .Select(b => b.Category)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}