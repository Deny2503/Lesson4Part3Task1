using System.ComponentModel.DataAnnotations;

namespace Lesson4Part3Task1.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FirstName { get; set; }

        [Required, StringLength(100)]
        public string LastName { get; set; }

        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
