using Microsoft.EntityFrameworkCore;

namespace SemestrLab2_CSHARP.Context
{
    public class AbstractContext<T> : DbContext where T : class
    {
        public string DataSource { get; }
        public DbSet<T> Entities { get; set; }

        public AbstractContext(string connection)
        {
            DataSource = connection;
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(DataSource);
        }
    }
}
