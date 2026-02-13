using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Weltrettung_1.Models
{
    public class HeldenDBContext : DbContext
    {
        public HeldenDBContext(DbContextOptions<HeldenDBContext> opts) : base(opts) { }
        public DbSet<Weltenretter> Weltenretter { get; set; }        
        public DbSet<Aggressor> Aggressor { get; set; }
        public DbSet<Bedrohung> Bedrohung { get; set; }
    }
}
