using Microsoft.EntityFrameworkCore;
using TaskSchedules.Models;

namespace TaskSchedules.Services
{
    public class AppDBContex : DbContext
    {
        public AppDBContex(DbContextOptions options) : base(options)
        {
        }
        public required DbSet<task> Tasks { get; set; }

        protected AppDBContex()
        {
        }
    }
}
