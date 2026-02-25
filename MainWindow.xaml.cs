using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using PCS_2wtll_1part.Data;
using PCS_2wtll_1part.Models;
using PCS_2wtll_1part.Windows;
using Microsoft.EntityFrameworkCore;

namespace PCS_2wtll_1part
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public string GenreName { get; set; }
        public int PublishYear { get; set; }
        public string ISBN { get; set; }
        public int QuantityInStock { get; set; }
    }

    public partial class MainWindow : Window
    {
        private LibraryContext _context;
        private List<BookViewModel> allBooks = new List<BookViewModel>();

        public MainWindow()
        {
            InitializeComponent();
            _context = new LibraryContext();
            InitializeDatabase();
            LoadData();
        }

        private void InitializeDatabase()
        {
            // Создание БД если её нет
            _context.Database.EnsureCreated();
            
            // Инициализация данных если БД пуста
            if (!_context.Authors.Any())
            {
                var authors = LibrarySeed.GetAuthors();
                _context.Authors.AddRange(authors);
                _context.SaveChanges();
            }

            if (!_context.Genres.Any())
            {
                var genres = LibrarySeed.GetGenres();
                _context.Genres.AddRange(genres);
                _context.SaveChanges();
            }

            if (!_context.Books.Any())
            {
                var books = LibrarySeed.GetBooks();
                _context.Books.AddRange(books);
                _context.SaveChanges();
            }
        }

        private void LoadData()
        {
            // Загрузка авторов из БД
            AuthorFilter.Items.Clear();
            var authors = _context.Authors.ToList();
            AuthorFilter.Items.Add("— Все авторы —");
            foreach (var author in authors)
                AuthorFilter.Items.Add($"{author.FirstName} {author.LastName}");
            AuthorFilter.SelectedIndex = 0;

            // Загружаем жанры из БД
            GenreFilter.Items.Clear();
            var genres = _context.Genres.ToList();
            GenreFilter.Items.Add("— Все жанры —");
            foreach (var genre in genres)
                GenreFilter.Items.Add(genre.Name);
            GenreFilter.SelectedIndex = 0;

            // Загрузка книг из БД
            RefreshBooks();
        }

        private void RefreshBooks()
        {
            allBooks.Clear();
            var books = _context.Books.Include(b => b.Author).Include(b => b.Genre).ToList();
            
            foreach (var book in books)
            {
                allBooks.Add(new BookViewModel
                {
                    Id = book.Id,
                    Title = book.Title,
                    AuthorName = book.Author != null ? $"{book.Author.FirstName} {book.Author.LastName}" : "",
                    GenreName = book.Genre?.Name ?? "",
                    PublishYear = book.PublishYear,
                    ISBN = book.ISBN,
                    QuantityInStock = book.QuantityInStock
                });
            }

            BooksGrid.ItemsSource = allBooks.ToList();
        }

        private void ReloadFilters()
        {
            // Перезагружаем авторов в фильтры
            AuthorFilter.Items.Clear();
            var authors = _context.Authors.ToList();
            AuthorFilter.Items.Add("— Все авторы —");
            foreach (var author in authors)
                AuthorFilter.Items.Add($"{author.FirstName} {author.LastName}");
            AuthorFilter.SelectedIndex = 0;

            // Перезагружаем жанры в фильтры
            GenreFilter.Items.Clear();
            var genres = _context.Genres.ToList();
            GenreFilter.Items.Add("— Все жанры —");
            foreach (var genre in genres)
                GenreFilter.Items.Add(genre.Name);
            GenreFilter.SelectedIndex = 0;
        }

        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            FilterBooks();
        }

        private void OnResetClick(object sender, RoutedEventArgs e)
        {
            TitleSearch.Text = "";
            GenreFilter.SelectedIndex = 0;
            AuthorFilter.SelectedIndex = 0;
            BooksGrid.ItemsSource = allBooks.ToList();
        }

        private void FilterBooks()
        {
            var filtered = allBooks.AsEnumerable();

            // Фильтр по названию
            string search = TitleSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase));

            // Фильтр по жанру
            if (GenreFilter.SelectedIndex > 0)
                filtered = filtered.Where(b => b.GenreName == GenreFilter.SelectedItem.ToString());

            // Фильтр по автору
            if (AuthorFilter.SelectedIndex > 0)
                filtered = filtered.Where(b => b.AuthorName == AuthorFilter.SelectedItem.ToString());

            BooksGrid.ItemsSource = filtered.ToList();
        }

        private void OnAddClick(object sender, RoutedEventArgs e)
        {
            var window = new AddEditBookWindow(null, _context);
            if (window.ShowDialog() == true)
            {
                RefreshBooks();
                ReloadFilters();
                MessageBox.Show("Книга успешно добавлена.", "Добавление", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is BookViewModel viewModel)
            {
                var book = _context.Books.Include(b => b.Author).Include(b => b.Genre).FirstOrDefault(b => b.Id == viewModel.Id);
                if (book != null)
                {
                    var window = new AddEditBookWindow(book, _context);
                    if (window.ShowDialog() == true)
                    {
                        RefreshBooks();
                        ReloadFilters();
                        MessageBox.Show("Книга успешно отредактирована.", "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
                MessageBox.Show("Пожалуйста, выберите книгу для редактирования.", "Выбор книги", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is BookViewModel viewModel)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить книгу '{viewModel.Title}'?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    var book = _context.Books.Find(viewModel.Id);
                    if (book != null)
                    {
                        _context.Books.Remove(book);
                        _context.SaveChanges();
                        RefreshBooks();
                        MessageBox.Show("Книга успешно удалена.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
                MessageBox.Show("Пожалуйста, выберите книгу для удаления.", "Выбор книги", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}