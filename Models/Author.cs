using System.ComponentModel.DataAnnotations;

namespace PCS_2wtll_1part.Models
{
    public class Author
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }
        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        [MaxLength(100)]
        public string Country { get; set; }
        public ICollection<Book> Books { get; set; }
    }
}