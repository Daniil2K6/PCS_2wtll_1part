using PCS_2wtll_1part.Models;
using System;
using System.Collections.Generic;

namespace PCS_2wtll_1part.Data
{
    public static class LibrarySeed
    {
        public static List<Author> GetAuthors()
        {
            return new List<Author>
            {
                new Author { Id = 1, FirstName = "Александр", LastName = "Пушкин", BirthDate = new DateTime(1799, 6, 6), Country = "Россия" },
                new Author { Id = 2, FirstName = "Лев", LastName = "Толстой", BirthDate = new DateTime(1828, 9, 9), Country = "Россия" },
                new Author { Id = 3, FirstName = "Джордж", LastName = "Оруэлл", BirthDate = new DateTime(1903, 6, 25), Country = "Великобритания" }
            };
        }

        public static List<Genre> GetGenres()
        {
            return new List<Genre>
            {
                new Genre { Id = 1, Name = "Роман", Description = "Художественная литература" },
                new Genre { Id = 2, Name = "Поэзия", Description = "Стихи и поэмы" },
                new Genre { Id = 3, Name = "Фантастика", Description = "Научная и социальная фантастика" },
                new Genre { Id = 4, Name = "Детектив", Description = "Детективные истории" },
                new Genre { Id = 5, Name = "Сказка", Description = "Сказки для детей" },
                new Genre { Id = 6, Name = "История", Description = "Исторические произведения" },
                new Genre { Id = 7, Name = "Эссе", Description = "Краткие литературные произведения" },
                new Genre { Id = 8, Name = "Философия", Description = "Философские труды" }
            };
        }

        public static List<Book> GetBooks()
        {
            return new List<Book>
            {
                new Book { Id = 1, Title = "Евгений Онегин", AuthorId = 1, GenreId = 2, PublishYear = 1833, ISBN = "978-5-17-070666-3", QuantityInStock = 5 },
                new Book { Id = 2, Title = "Капитанская дочка", AuthorId = 1, GenreId = 1, PublishYear = 1836, ISBN = "978-5-17-070667-0", QuantityInStock = 3 },
                new Book { Id = 3, Title = "1984", AuthorId = 3, GenreId = 3, PublishYear = 1949, ISBN = "978-0-452-28423-4", QuantityInStock = 7 },
                new Book { Id = 4, Title = "Война и мир", AuthorId = 2, GenreId = 1, PublishYear = 1869, ISBN = "978-5-17-070668-7", QuantityInStock = 2 },
                new Book { Id = 5, Title = "Без автора", AuthorId = null, GenreId = 5, PublishYear = 2020, ISBN = "978-5-17-070669-4", QuantityInStock = 1 },
                new Book { Id = 6, Title = "Сказка о рыбаке и рыбке", AuthorId = 1, GenreId = 5, PublishYear = 1835, ISBN = "978-5-17-070670-0", QuantityInStock = 4 },
                new Book { Id = 7, Title = "Философские эссе", AuthorId = 2, GenreId = 8, PublishYear = 1890, ISBN = "978-5-17-070671-7", QuantityInStock = 2 },
                new Book { Id = 8, Title = "Детективная история", AuthorId = 3, GenreId = 4, PublishYear = 1930, ISBN = "978-5-17-070672-4", QuantityInStock = 3 }
            };
        }
    }
}