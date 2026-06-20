using Microsoft.EntityFrameworkCore;

namespace _2526_2221050363_BaiThi.Models
{
    public class ApplicationDbContext : DbContext
    {
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<phongban> phongban { get; set; }
    }
}