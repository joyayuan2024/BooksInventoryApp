using System;
using System.Windows;
using System.Windows.Controls;
using BooksInventoryApp.Models;
using BooksInventoryApp.Services;

namespace BooksInventoryApp
{
    public partial class MainWindow : Window
    {
        private BookService bookService;
        private string selectedISBN = string.Empty;
        private bool isEditMode = false;

        public MainWindow()
        {
            InitializeComponent();
            bookService = new BookService();
            LoadCategories();
            LoadBooksData();
            UpdateStatistics();
        }

        // Load all books into DataGrid
        private void LoadBooksData()
        {
            try
            {
                var books = bookService.GetAllBooks();
                dgBooks.ItemsSource = books;
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Load categories into ComboBox
        private void LoadCategories()
        {
            try
            {
                var categories = bookService.GetAllCategories();
                cmbCategory.Items.Clear();

                // Add default categories
                cmbCategory.Items.Add("Programming");
                cmbCategory.Items.Add("Database");
                cmbCategory.Items.Add("Software Engineering");
                cmbCategory.Items.Add("Web Development");
                cmbCategory.Items.Add("Mobile Development");
                cmbCategory.Items.Add("Data Science");
                cmbCategory.Items.Add("Artificial Intelligence");
                cmbCategory.Items.Add("Cybersecurity");
                cmbCategory.Items.Add("Cloud Computing");
                cmbCategory.Items.Add("DevOps");

                // Add existing categories from database
                foreach (var category in categories)
                {
                    if (!cmbCategory.Items.Contains(category))
                    {
                        cmbCategory.Items.Add(category);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Show Add Form button
        private void btnShowAddForm_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            txtISBN.IsEnabled = true;
            btnAdd.Visibility = Visibility.Visible;
            btnUpdate.Visibility = Visibility.Collapsed;
            btnDelete.Visibility = Visibility.Collapsed;
            isEditMode = false;
            txtISBN.Focus();
        }

        // ADD - Create new book
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInputs())
                    return;

                var book = new Book
                {
                    ISBN = txtISBN.Text.Trim(),
                    Title = txtTitle.Text.Trim(),
                    AuthorName = txtAuthor.Text.Trim(),
                    Publisher = txtPublisher.Text.Trim(),
                    PublicationYear = int.Parse(txtYear.Text),
                    Category = cmbCategory.Text.Trim(),
                    Price = decimal.Parse(txtPrice.Text),
                    QuantityInStock = int.Parse(txtQuantity.Text),
                    Description = txtDescription.Text.Trim(),
                    Status = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString()
                };

                bookService.AddBook(book);
                MessageBox.Show("Book added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadBooksData();
                LoadCategories();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // UPDATE - Modify existing book
        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedISBN))
                {
                    MessageBox.Show("Please select a book to update!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!ValidateInputs())
                    return;

                var book = new Book
                {
                    ISBN = selectedISBN,
                    Title = txtTitle.Text.Trim(),
                    AuthorName = txtAuthor.Text.Trim(),
                    Publisher = txtPublisher.Text.Trim(),
                    PublicationYear = int.Parse(txtYear.Text),
                    Category = cmbCategory.Text.Trim(),
                    Price = decimal.Parse(txtPrice.Text),
                    QuantityInStock = int.Parse(txtQuantity.Text),
                    Description = txtDescription.Text.Trim(),
                    Status = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString()
                };

                bookService.UpdateBook(book);
                MessageBox.Show("Book updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadBooksData();
                LoadCategories();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // DELETE - Remove book
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedISBN))
                {
                    MessageBox.Show("Please select a book to delete!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show("Are you sure you want to delete this book?",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    bookService.DeleteBook(selectedISBN);
                    MessageBox.Show("Book deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadBooksData();
                    LoadCategories();
                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // SEARCH books
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    LoadBooksData();
                    return;
                }

                var books = bookService.SearchBooks(txtSearch.Text.Trim());
                dgBooks.ItemsSource = books;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Clear search
        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadBooksData();
        }

        // Clear form
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        // DataGrid selection changed
        private void dgBooks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgBooks.SelectedItem is Book selectedBook)
            {
                selectedISBN = selectedBook.ISBN;
                isEditMode = true;

                txtISBN.Text = selectedBook.ISBN;
                txtTitle.Text = selectedBook.Title;
                txtAuthor.Text = selectedBook.AuthorName;
                txtPublisher.Text = selectedBook.Publisher;
                txtYear.Text = selectedBook.PublicationYear.ToString();
                cmbCategory.Text = selectedBook.Category;
                txtPrice.Text = selectedBook.Price.ToString();
                txtQuantity.Text = selectedBook.QuantityInStock.ToString();
                txtDescription.Text = selectedBook.Description;

                // Set status
                foreach (ComboBoxItem item in cmbStatus.Items)
                {
                    if (item.Content.ToString() == selectedBook.Status)
                    {
                        cmbStatus.SelectedItem = item;
                        break;
                    }
                }

                // Show update and delete buttons
                txtISBN.IsEnabled = false;
                btnAdd.Visibility = Visibility.Collapsed;
                btnUpdate.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
            }
        }

        // Clear form fields
        private void ClearForm()
        {
            selectedISBN = string.Empty;
            isEditMode = false;

            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtPublisher.Clear();
            txtYear.Text = DateTime.Now.Year.ToString();
            cmbCategory.SelectedIndex = -1;
            txtPrice.Clear();
            txtQuantity.Text = "0";
            txtDescription.Clear();
            cmbStatus.SelectedIndex = 0;

            txtISBN.IsEnabled = true;
            btnAdd.Visibility = Visibility.Visible;
            btnUpdate.Visibility = Visibility.Collapsed;
            btnDelete.Visibility = Visibility.Collapsed;

            dgBooks.SelectedItem = null;
        }

        // Validate inputs
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("ISBN is required!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtISBN.Focus();
                return false;
            }

            if (txtISBN.Text.Length < 10 || txtISBN.Text.Length > 13)
            {
                MessageBox.Show("ISBN must be 10-13 characters!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtISBN.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Author name is required!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtAuthor.Focus();
                return false;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1000 || year > 2100)
            {
                MessageBox.Show("Please enter a valid publication year (1000-2100)!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtYear.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("Category is required!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbCategory.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPrice.Focus();
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtQuantity.Focus();
                return false;
            }

            return true;
        }

        // Update statistics
        private void UpdateStatistics()
        {
            try
            {
                var stats = bookService.GetStatistics();
                txtTotalBooks.Text = stats["TotalBooks"].ToString();
                txtTotalQuantity.Text = stats["TotalQuantity"].ToString();
                txtAvailable.Text = stats["AvailableBooks"].ToString();
                txtOutOfStock.Text = stats["OutOfStock"].ToString();
                txtAvgPrice.Text = $"${stats["AveragePrice"]:N2}";
                txtTotalValue.Text = $"${stats["TotalValue"]:N2}";
            }
            catch
            {
                // Ignore statistics errors
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            bookService?.Dispose();
            base.OnClosed(e);
        }
    }
}