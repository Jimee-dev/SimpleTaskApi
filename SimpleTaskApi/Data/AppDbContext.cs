using Microsoft.EntityFrameworkCore;
using SimpleTaskApi.Models;
using System.Security.Cryptography.X509Certificates;

namespace SimpleTaskApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<TaskItem> Tasks { get; set; }
    }
}
