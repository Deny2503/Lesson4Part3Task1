using Lesson4Part3Task1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lesson4Part3Task1.Pages.BooksFolder
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;
        public CreateModel(AppDbContext context) => _context = context;

        [BindProperty] public Book Book { get; set; }
        [BindProperty] public List<int> SelectedGenres { get; set; } = new();

        public SelectList Authors { get; set; }
        public MultiSelectList Genres { get; set; }

        public void OnGet()
        {
            Authors = new SelectList(_context.Authors, "Id", "LastName");
            Genres = new MultiSelectList(_context.Genres, "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _context.Books.Add(Book);
            await _context.SaveChangesAsync();

            if (SelectedGenres != null)
            {
                foreach (var genreId in SelectedGenres)
                {
                    _context.BookGenres.Add(new BookGenre
                    {
                        BookId = Book.Id,
                        GenreId = genreId
                    });
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");

        }
    }
}
