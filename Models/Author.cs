using System.ComponentModel.DataAnnotations;

namespace Deac_Naomi_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }   // cheia primară

        [Required, StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        // proprietate calculată utilă pentru afișare
        [Display(Name = "Author")]
        public string FullName => $"{FirstName} {LastName}";
    }
}
