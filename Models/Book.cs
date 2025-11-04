using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BooksInventoryApp.Models
{
    [Table("Books")]
    public class Book
    {
        [Key]
        [MaxLength(13)]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Required]
        [MaxLength(200)]
        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Author Name")]
        public string AuthorName { get; set; }

        [MaxLength(100)]
        [Display(Name = "Publisher")]
        public string Publisher { get; set; }

        [Display(Name = "Publication Year")]
        [Range(1000, 2100)]
        public int PublicationYear { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Category/Genre")]
        public string Category { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 999999.99)]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [Display(Name = "Quantity in Stock")]
        [Range(0, 100000)]
        public int QuantityInStock { get; set; }

        [MaxLength(1000)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [MaxLength(20)]
        [Display(Name = "Status")]
        public string Status { get; set; } // Available, Out of Stock, Discontinued

        [Display(Name = "Date Added")]
        public DateTime DateAdded { get; set; }

        // Constructor
        public Book()
        {
            ISBN = string.Empty;
            Title = string.Empty;
            AuthorName = string.Empty;
            Publisher = string.Empty;
            Category = string.Empty;
            Description = string.Empty;
            Status = "Available";
            DateAdded = DateTime.Now;
            PublicationYear = DateTime.Now.Year;
            Price = 0;
            QuantityInStock = 0;
        }
    }
}