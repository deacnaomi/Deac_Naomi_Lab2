using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Deac_Naomi_Lab2.Data;
using Deac_Naomi_Lab2.Models;

namespace Deac_Naomi_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Deac_Naomi_Lab2Context _context;

        public IndexModel(Deac_Naomi_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = new List<Book>();
        public BookData BookD { get; set; } = new BookData();
        public int BookID { get; set; }
        public int CategoryID { get; set; }
        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }
        public string CurrentFilter {  get; set; }

        [BindProperty(SupportsGet = true)]
        public int? AuthorID { get; set; }

        public SelectList AuthorList { get; set; } = default!;

        public async Task OnGetAsync(int? id, int? categoryID, string sortOrder,string searchString)
        {
            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "author" ? "author_desc" : "author";
            CurrentFilter = searchString;
            AuthorList = new SelectList(
                await _context.Author
                    .OrderBy(a => a.LastName)
                    .ThenBy(a => a.FirstName)
                    .ToListAsync(),
                "ID", "FullName", AuthorID
            );

            var query = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories!)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .AsQueryable();

            if (AuthorID.HasValue)
            {
                query = query.Where(b => b.AuthorID == AuthorID.Value);
            }

            var list = await query.OrderBy(b => b.Title).ToListAsync();

            Book = list;
            BookD.Books = list;

            if (!String.IsNullOrEmpty(searchString))
            {
                BookD.Books = BookD.Books.Where(s =>
                    s.Author.FirstName.Contains(searchString) ||
                    s.Author.LastName.Contains(searchString) ||
                    s.Title.Contains(searchString));
            }


            if (id != null)
            {
                BookID = id.Value;
                var book = list.Single(i => i.ID == id.Value);
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
            switch (sortOrder)
            {
                case "title_desc":
                    BookD.Books = BookD.Books
                        .OrderByDescending(s => s.Title);
                    break;

                case "author_desc":
                    BookD.Books = BookD.Books
                        .OrderByDescending(s => s.Author.FullName);
                    break;

                case "author":
                    BookD.Books = BookD.Books
                        .OrderBy(s => s.Author.FullName);
                    break;

                default:
                    BookD.Books = BookD.Books
                        .OrderBy(s => s.Title);
                    break;
            }

        }
    }
}
