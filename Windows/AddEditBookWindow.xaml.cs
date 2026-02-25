using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using PCS_2wtll_1part.Data;
using PCS_2wtll_1part.Models;

namespace PCS_2wtll_1part.Windows
{
    public partial class AddEditBookWindow : Window
    {
        private LibraryContext _context;
        private Book _currentBook;
        public Book SavedBook { get; private set; }

        public AddEditBookWindow(Book book = null, LibraryContext context = null)
        {
            InitializeComponent();
            _context = context ?? new LibraryContext();
            _currentBook = book;
            LoadData();
            FillForm();
        }

        private void LoadData()
        {            // Очистим комбобоксы грёбере их загрузки
            AuthorBox.Items.Clear();
            GenreBox.Items.Clear();
                        // Загрузка авторов
            var authors = _context.Authors.ToList();
            AuthorBox.Items.Add("-- Выберите автора --");
            foreach (var author in authors)
                AuthorBox.Items.Add($"{author.FirstName} {author.LastName}");
            AuthorBox.SelectedIndex = 0;

            // Загрузка жанров
            var genres = _context.Genres.ToList();
            GenreBox.Items.Add("-- Выберите жанр --");
            foreach (var genre in genres)
                GenreBox.Items.Add(genre.Name);
            GenreBox.SelectedIndex = 0;
        }

        private void FillForm()
        {
            if (_currentBook != null)
            {
                TitleBox.Text = _currentBook.Title;
                YearBox.Text = _currentBook.PublishYear.ToString();
                ISBNBox.Text = _currentBook.ISBN;
                QuantityBox.Text = _currentBook.QuantityInStock.ToString();
                
                if (_currentBook.Author != null)
                {
                    string authorName = $"{_currentBook.Author.FirstName} {_currentBook.Author.LastName}";
                    int index = AuthorBox.Items.IndexOf(authorName);
                    if (index >= 0) AuthorBox.SelectedIndex = index;
                }

                if (_currentBook.Genre != null)
                {
                    int index = GenreBox.Items.IndexOf(_currentBook.Genre.Name);
                    if (index >= 0) GenreBox.SelectedIndex = index;
                }
            }
        }

        private void OnSaveClick(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка обязательных полей
                if (string.IsNullOrWhiteSpace(TitleBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите название книги.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(YearBox.Text, out int year))
                {
                    MessageBox.Show("Пожалуйста, введите корректный год издания.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректное количество (0 или больше).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Создание или обновление книги
                if (_currentBook == null)
                    _currentBook = new Book();

                _currentBook.Title = TitleBox.Text;
                _currentBook.PublishYear = year;
                _currentBook.ISBN = ISBNBox.Text;
                _currentBook.QuantityInStock = quantity;

                // Обработка автора
                if (AuthorBox.SelectedIndex > 0)
                {
                    string selectedAuthor = AuthorBox.SelectedItem.ToString();
                    var authors = _context.Authors.ToList();
                    var author = authors.FirstOrDefault(a => $"{a.FirstName} {a.LastName}" == selectedAuthor);
                    _currentBook.AuthorId = author?.Id;
                }
                else if (!string.IsNullOrWhiteSpace(NewAuthorBox.Text))
                {
                    var parts = NewAuthorBox.Text.Split(' ');
                    var newAuthor = new Author
                    {
                        FirstName = parts.Length > 0 ? parts[0] : "Неизвестный",
                        LastName = parts.Length > 1 ? parts[1] : "",
                        BirthDate = new DateTime(1950, 1, 1),
                        Country = ""
                    };
                    _context.Authors.Add(newAuthor);
                    _context.SaveChanges();
                    _currentBook.AuthorId = newAuthor.Id;
                }
                else
                {
                    _currentBook.AuthorId = null;
                }

                // Обработка жанра
                if (GenreBox.SelectedIndex > 0 && GenreBox.SelectedItem != null)
                {
                    string selectedGenre = GenreBox.SelectedItem.ToString();
                    var genres = _context.Genres.ToList();
                    var genre = genres.FirstOrDefault(g => g.Name == selectedGenre);
                    if (genre != null)
                    {
                        _currentBook.GenreId = genre.Id;
                    }
                    else
                    {
                        _currentBook.GenreId = null;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(NewGenreBox.Text))
                {
                    var newGenre = new Genre
                    {
                        Name = NewGenreBox.Text,
                        Description = ""
                    };
                    _context.Genres.Add(newGenre);
                    _context.SaveChanges();
                    _currentBook.GenreId = newGenre.Id;
                }
                else
                {
                    _currentBook.GenreId = null;
                }

                // Сохранение книги
                if (_currentBook.Id == 0)
                {
                    _context.Books.Add(_currentBook);
                }
                else
                {
                    // Переприсоединяем объект если он был отсоединён
                    var existingBook = _context.Books.Find(_currentBook.Id);
                    if (existingBook != null)
                    {
                        existingBook.Title = _currentBook.Title;
                        existingBook.PublishYear = _currentBook.PublishYear;
                        existingBook.ISBN = _currentBook.ISBN;
                        existingBook.QuantityInStock = _currentBook.QuantityInStock;
                        existingBook.AuthorId = _currentBook.AuthorId;
                        existingBook.GenreId = _currentBook.GenreId;
                    }
                    else
                    {
                        _context.Books.Update(_currentBook);
                    }
                }
                
                _context.SaveChanges();
                SavedBook = _currentBook;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
