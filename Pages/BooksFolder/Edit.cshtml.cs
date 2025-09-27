using Lesson4Part3Task1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lesson4Part3Task1.Pages.BooksFolder
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;
        public EditModel(AppDbContext context) => _context = context;

        [BindProperty] public Book Book { get; set; }
        [BindProperty] public List<int> SelectedGenres { get; set; } = new();

        public SelectList Authors { get; set; }
        public MultiSelectList Genres { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Book = await _context.Books
                .Include(b => b.BookGenres)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (Book == null)
                return NotFound();

            Authors = new SelectList(_context.Authors, "Id", "LastName", Book.AuthorId);
            Genres = new MultiSelectList(_context.Genres, "Id", "Name",
                Book.BookGenres.Select(bg => bg.GenreId));

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                OnGetAsync(Book.Id);
                return Page();
            }

            _context.Attach(Book).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            var existingGenres = _context.BookGenres.Where(bg => bg.BookId == Book.Id);
            _context.BookGenres.RemoveRange(existingGenres);

            foreach (var genreId in SelectedGenres)
                _context.BookGenres.Add(new BookGenre { BookId = Book.Id, GenreId = genreId });

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
