using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Deac_Naomi_Lab2.Data;
using Deac_Naomi_Lab2.Models;

namespace Deac_Naomi_Lab2.Pages.Borrowings
{
    public class DeleteModel : PageModel
    {
        private readonly Deac_Naomi_Lab2.Data.Deac_Naomi_Lab2Context _context;

        public DeleteModel(Deac_Naomi_Lab2.Data.Deac_Naomi_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Borrowing = await _context.Borrowing
            .Include(b => b.Member)
            .Include(b => b.Book)
             .ThenInclude(b => b.Author)
             .FirstOrDefaultAsync(m => m.ID == id);


            if (Borrowing == null)
            {
                return NotFound();
            }
            else
            {
                Borrowing = Borrowing;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing = await _context.Borrowing.FindAsync(id);
            if (borrowing != null)
            {
                Borrowing = borrowing;
                _context.Borrowing.Remove(Borrowing);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
