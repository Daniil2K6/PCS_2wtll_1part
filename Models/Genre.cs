using System.ComponentModel.DataAnnotations;

namespace PCS_2wtll_1part.Models
{
    public class Genre
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(200)]
        public string Description { get; set; }
        public ICollection<Book> Books { get; set; }
    }
}