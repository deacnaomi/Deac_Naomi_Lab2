using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Deac_Naomi_Lab2.Data;
using Deac_Naomi_Lab2.Models;

namespace Deac_Naomi_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Deac_Naomi_Lab2Context _context;

        public IndexModel(Deac_Naomi_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = new List<Category>();
        public int? CategoryID { get; set; }
        public async Task OnGetAsync(int? id)
        {
            Category = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .AsNoTracking()
                .ToListAsync();

            if (id.HasValue)
            {
                CategoryID = id.Value;
            }
        }
    }
}
