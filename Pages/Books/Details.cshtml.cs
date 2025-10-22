using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Deac_Naomi_Lab2.Data;
using Deac_Naomi_Lab2.Models;

namespace Deac_Naomi_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Deac_Naomi_Lab2.Data.Deac_Naomi_Lab2Context _context;

        public DetailsModel(Deac_Naomi_Lab2.Data.Deac_Naomi_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                 .Include(b => b.Author)       
                 .Include(b => b.Publisher)
                 .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                 .AsNoTracking()
                 .FirstOrDefaultAsync(m => m.ID == id);

            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
