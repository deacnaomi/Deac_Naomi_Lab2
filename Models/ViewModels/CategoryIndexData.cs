using System.Collections.Generic;

namespace Deac_Naomi_Lab2.Models.ViewModels
{
    public class CategoryIndexData
    {
        public IList<Category> Categories { get; set; } = new List<Category>();
        public IList<Book> Books { get; set; } = new List<Book>();
    }
}
