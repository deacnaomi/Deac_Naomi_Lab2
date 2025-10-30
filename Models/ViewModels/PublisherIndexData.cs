using Deac_Naomi_Lab2.Models;
namespace Deac_Naomi_Lab2.Models.ViewModels
{
    public class PublisherIndexData
    {
        public IEnumerable<Publisher> Publishers { get; set; }
        public IEnumerable<Book>Books { get; set; }
    }
}
