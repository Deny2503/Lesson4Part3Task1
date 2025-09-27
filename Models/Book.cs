using System.ComponentModel.DataAnnotations;

namespace Lesson4Part3Task1.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        [Required, StringLength(13, MinimumLength = 13)]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN має містити 13 цифр.")]
        public string ISBN { get; set; }

        [Range(1500, 2100, ErrorMessage = "Рік публікації має бути між 1500 і поточним роком.")]
        public int PublishYear { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public ICollection<BookGenre> BookGenres { get; set; }
    }
}
