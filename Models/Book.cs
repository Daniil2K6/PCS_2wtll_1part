using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCS_2wtll_1part.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }
        public int? AuthorId { get; set; }
        public Author Author { get; set; }
        public int? GenreId { get; set; }
        public Genre Genre { get; set; }
        [Required]
        public int PublishYear { get; set; }
        [MaxLength(20)]
        public string ISBN { get; set; }
        [Required]
        public int QuantityInStock { get; set; }
    }
}