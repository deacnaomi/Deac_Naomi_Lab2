using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Deac_Naomi_Lab2.Models;

namespace Deac_Naomi_Lab2.Data
{
    public class Deac_Naomi_Lab2Context : DbContext
    {
        public Deac_Naomi_Lab2Context (DbContextOptions<Deac_Naomi_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Deac_Naomi_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Deac_Naomi_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Deac_Naomi_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Deac_Naomi_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Deac_Naomi_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;


    }
}
