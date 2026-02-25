using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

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
        private List<BookViewModel> allBooks = new List<BookViewModel>();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Тестовые данные авторов
            var authors = new[] {
                new { Id = 1, Name = "Александр Пушкин" },
                new { Id = 2, Name = "Лев Толстой" },
                new { Id = 3, Name = "Джордж Оруэлл" }
            };

            // Тестовые данные жанров
            var genres = new[] {
                new { Id = 1, Name = "Роман" },
                new { Id = 2, Name = "Поэзия" },
                new { Id = 3, Name = "Фантастика" },
                new { Id = 4, Name = "Детектив" },
                new { Id = 5, Name = "Сказка" },
                new { Id = 6, Name = "История" },
                new { Id = 7, Name = "Эссе" },
                new { Id = 8, Name = "Философия" }
            };

            // Тестовые данные книг
            allBooks = new List<BookViewModel>
            {
                new BookViewModel { Id = 1, Title = "Евгений Онегин", AuthorName = "Александр Пушкин", GenreName = "Поэзия", PublishYear = 1833, ISBN = "978-5-17-070666-3", QuantityInStock = 5 },
                new BookViewModel { Id = 2, Title = "Капитанская дочка", AuthorName = "Александр Пушкин", GenreName = "Роман", PublishYear = 1836, ISBN = "978-5-17-070667-0", QuantityInStock = 3 },
                new BookViewModel { Id = 3, Title = "1984", AuthorName = "Джордж Оруэлл", GenreName = "Фантастика", PublishYear = 1949, ISBN = "978-0-452-28423-4", QuantityInStock = 7 },
                new BookViewModel { Id = 4, Title = "Война и мир", AuthorName = "Лев Толстой", GenreName = "Роман", PublishYear = 1869, ISBN = "978-5-17-070668-7", QuantityInStock = 2 },
                new BookViewModel { Id = 5, Title = "Неизвестная книга", AuthorName = "", GenreName = "Сказка", PublishYear = 2020, ISBN = "978-5-17-070669-4", QuantityInStock = 1 },
                new BookViewModel { Id = 6, Title = "Сказка о рыбаке и рыбке", AuthorName = "Александр Пушкин", GenreName = "Сказка", PublishYear = 1835, ISBN = "978-5-17-070670-0", QuantityInStock = 4 },
                new BookViewModel { Id = 7, Title = "Философские эссе", AuthorName = "Лев Толстой", GenreName = "Философия", PublishYear = 1890, ISBN = "978-5-17-070671-7", QuantityInStock = 2 },
                new BookViewModel { Id = 8, Title = "Детективная история", AuthorName = "Джордж Оруэлл", GenreName = "Детектив", PublishYear = 1930, ISBN = "978-5-17-070672-4", QuantityInStock = 3 }
            };

            // Заполнение комбобоксов
            GenreFilter.Items.Add("-- Все жанры --");
            foreach (var genre in genres)
                GenreFilter.Items.Add(genre.Name);
            GenreFilter.SelectedIndex = 0;

            AuthorFilter.Items.Add("-- Все авторы --");
            foreach (var author in authors)
                AuthorFilter.Items.Add(author.Name);
            AuthorFilter.SelectedIndex = 0;

            // Первоначальная загрузка данных в таблицу
            BooksGrid.ItemsSource = allBooks;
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
            MessageBox.Show("Функция добавления книги будет реализована в следующем этапе.", "Добавить книгу", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is BookViewModel book)
                MessageBox.Show($"Редактирование книги: {book.Title}\n\nФункция редактирования будет реализована в следующем этапе.", "Редактировать", MessageBoxButton.OK, MessageBoxImage.Information);
            else
                MessageBox.Show("Пожалуйста, выберите книгу для редактирования.", "Выбор книги", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is BookViewModel book)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить книгу '{book.Title}'?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    allBooks.Remove(book);
                    BooksGrid.ItemsSource = allBooks.ToList();
                    MessageBox.Show("Книга успешно удалена.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
                MessageBox.Show("Пожалуйста, выберите книгу для удаления.", "Выбор книги", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}