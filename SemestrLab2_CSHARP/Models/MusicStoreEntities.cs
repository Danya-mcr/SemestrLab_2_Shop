// MusicStoreEntities.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SemestrLab2_CSHARP.login;

namespace SemestrLab2_CSHARP.Models
{
    public class MusicStoreEntities : IdentityDbContext<ApplicationUser>
    {
        public MusicStoreEntities(DbContextOptions<MusicStoreEntities> options)
            : base(options)
        {
        }

        // Ваши DbSet
        public DbSet<Album> Albums { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфигурация для OrderDetail
            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Album)
                .WithMany(a => a.OrderDetails) // ← Указываем обратную связь
                .HasForeignKey(od => od.AlbumId) // ← Явно указываем внешний ключ
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Конфигурация для Cart
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Album)
                .WithMany() // У Cart нет обратной связи в Album
                .HasForeignKey(c => c.AlbumId)
                .OnDelete(DeleteBehavior.Cascade);

            // Конфигурация для Album
            modelBuilder.Entity<Album>()
                .HasOne(a => a.Genre)
                .WithMany(g => g.Albums)
                .HasForeignKey(a => a.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}