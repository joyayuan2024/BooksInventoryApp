using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BooksInventoryApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    ISBN = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AuthorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Publisher = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PublicationYear = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    QuantityInStock = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateAdded = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.ISBN);
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "ISBN", "AuthorName", "Category", "DateAdded", "Description", "Price", "PublicationYear", "Publisher", "QuantityInStock", "Status", "Title" },
                values: new object[,]
                {
                    { "9780132350884", "Robert C. Martin", "Programming", new DateTime(2024, 1, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "Even bad code can function. But if code isn't clean, it can bring a development organization to its knees.", 42.99m, 2008, "Prentice Hall", 15, "Available", "Clean Code: A Handbook of Agile Software Craftsmanship" },
                    { "9780134685991", "Joshua Bloch", "Programming", new DateTime(2024, 2, 20, 14, 30, 0, 0, DateTimeKind.Unspecified), "The Definitive Guide to Java Platform Best Practices. Updated for Java 7, 8, and 9.", 54.99m, 2017, "Addison-Wesley", 12, "Available", "Effective Java" },
                    { "9780201633610", "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides", "Software Engineering", new DateTime(2024, 4, 5, 11, 45, 0, 0, DateTimeKind.Unspecified), "Capturing a wealth of experience about the design of object-oriented software.", 64.99m, 1994, "Addison-Wesley", 5, "Available", "Design Patterns: Elements of Reusable Object-Oriented Software" },
                    { "9780735619678", "Steve McConnell", "Software Engineering", new DateTime(2024, 5, 12, 16, 20, 0, 0, DateTimeKind.Unspecified), "A Practical Handbook of Software Construction, Second Edition.", 49.99m, 2004, "Microsoft Press", 10, "Available", "Code Complete" },
                    { "9781617294136", "Martin Kleppmann", "Database", new DateTime(2024, 3, 10, 9, 15, 0, 0, DateTimeKind.Unspecified), "The Big Ideas Behind Reliable, Scalable, and Maintainable Systems.", 59.99m, 2017, "O'Reilly Media", 8, "Available", "Designing Data-Intensive Applications" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books");
        }
    }
}
