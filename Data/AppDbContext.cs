using Microsoft.EntityFrameworkCore;
using HelpDeskMvc.Models;

namespace HelpDeskMvc.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Chamado> Chamados { get; set; }
    }
}