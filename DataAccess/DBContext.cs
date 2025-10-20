using Logic;
using Microsoft.EntityFrameworkCore;
using Model;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace DataAccess
{
    /// <summary>
    /// EF Core DbContext для хранения GameItem в SQL Server LocalDB.
    /// </summary>
    public class DBContext : DbContext
    {
        /// <summary>
        /// Набор предметов.
        /// </summary>
        public DbSet<GameItem> GameItems { get; set; } = null!;

        /// <summary>
        /// Конструктор с опциями.
        /// </summary>
        /// <param name="options">Опции контекста.</param>
        public DBContext(DbContextOptions<DBContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        /// <summary>
        /// Конфигурация сущностей (необязательно расширять).
        /// </summary>
        /// <param name="modelBuilder">Model builder.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GameItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Type).HasMaxLength(100);
                entity.Property(e => e.Rarity);
                entity.Property(e => e.Price);
                entity.Property(e => e.Quantity);
                entity.Property(e => e.Description);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
