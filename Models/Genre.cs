using System.ComponentModel.DataAnnotations;

namespace Lesson4Part3Task1.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        public ICollection<BookGenre> BookGenres { get; set; }
    }
}
