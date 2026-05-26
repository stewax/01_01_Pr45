using API_Osennikov.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Osennikov.Contexts
{
    public class UsersContext : DbContext
    {
        public DbSet<Users> Users { get; set; }

        public UsersContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=localhost;uid=root;pwd=;database=TaskManager",
                new MySqlServerVersion(new Version(8, 0, 11)));
        }
    }
}
