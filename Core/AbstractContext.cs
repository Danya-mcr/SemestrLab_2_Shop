using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var tableName = typeof(T).Name;
            modelBuilder.Entity<T>().ToTable(tableName);
        }

    }
}
