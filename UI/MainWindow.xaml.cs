using System.Windows;

namespace PCS_2wtll_1part.UI
{
    public partial class MainWindow : Window
    {
        public class BookViewModel
        {
            public string Title { get; set; }
            public string AuthorName { get; set; }
            public string GenreName { get; set; }
            public int PublishYear { get; set; }
            public string ISBN { get; set; }
            public int QuantityInStock { get; set; }
        }

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Тестовые данные
            var authors = new[] {
                new { Id = 1, Name = "Александр Пушкин" },
                new { Id = 2, Name = "Лев Толстой" },
                new { Id = 3, Name = "Джордж Оруэлл" }
            };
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
            var books = new[] {
                new BookViewModel { Title = "Евгений Онегин", AuthorName = "Александр Пушкин", GenreName = "Поэзия", PublishYear = 1833, ISBN = "978-5-17-070666-3", QuantityInStock = 5 },
                new BookViewModel { Title = "Капитанская дочка", AuthorName = "Александр Пушкин", GenreName = "Роман", PublishYear = 1836, ISBN = "978-5-17-070667-0", QuantityInStock = 3 },
                new BookViewModel { Title = "1984", AuthorName = "Джордж Оруэлл", GenreName = "Фантастика", PublishYear = 1949, ISBN = "978-0-452-28423-4", QuantityInStock = 7 },
                new BookViewModel { Title = "Война и мир", AuthorName = "Лев Толстой", GenreName = "Роман", PublishYear = 1869, ISBN = "978-5-17-070668-7", QuantityInStock = 2 },
                new BookViewModel { Title = "Без автора", AuthorName = "", GenreName = "Сказка", PublishYear = 2020, ISBN = "978-5-17-070669-4", QuantityInStock = 1 },
                new BookViewModel { Title = "Сказка о рыбаке и рыбке", AuthorName = "Александр Пушкин", GenreName = "Сказка", PublishYear = 1835, ISBN = "978-5-17-070670-0", QuantityInStock = 4 },
                new BookViewModel { Title = "Философские эссе", AuthorName = "Лев Толстой", GenreName = "Философия", PublishYear = 1890, ISBN = "978-5-17-070671-7", QuantityInStock = 2 },
                new BookViewModel { Title = "Детективная история", AuthorName = "Джордж Оруэлл", GenreName = "Детектив", PublishYear = 1930, ISBN = "978-5-17-070672-4", QuantityInStock = 3 }
            };

            BooksGrid.ItemsSource = books;
            GenreFilter.ItemsSource = genres.Select(g => g.Name).ToList();
            AuthorFilter.ItemsSource = authors.Select(a => a.Name).ToList();
        }

        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            // Пример фильтрации по названию
            var books = (BooksGrid.ItemsSource as IEnumerable<BookViewModel>);
            if (books == null) return;
            var search = TitleSearch.Text.Trim();
            var filtered = books;
            if (!string.IsNullOrEmpty(search) && search != "Поиск по названию")
                filtered = filtered.Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
            if (GenreFilter.SelectedItem != null && GenreFilter.SelectedItem.ToString() != "Жанр")
                filtered = filtered.Where(b => b.GenreName == GenreFilter.SelectedItem.ToString());
            if (AuthorFilter.SelectedItem != null && AuthorFilter.SelectedItem.ToString() != "Автор")
                filtered = filtered.Where(b => b.AuthorName == AuthorFilter.SelectedItem.ToString());
            BooksGrid.ItemsSource = filtered.ToList();
        }

        private void OnAddClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Добавление книги пока не реализовано.");
        }

        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Редактирование книги пока не реализовано.");
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Удаление книги пока не реализовано.");
        }
    }
}