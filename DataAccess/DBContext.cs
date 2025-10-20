using Microsoft.EntityFrameworkCore;
using Model;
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
        /// Конструктор с опциями (для Dependency Injection).
        /// </summary>
        public DBContext(DbContextOptions<DBContext> options) : base(options)
        {
        }

        /// <summary>
        /// Конструктор без параметров для ручного создания контекста.
        /// </summary>
        public DBContext()
        {
        }

        /// <summary>
        /// Настройка подключения к БД при использовании конструктора без параметров.
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(LocalDB)\MSSQLLocalDB;Database=LabGameItemsDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        /// <summary>
        /// Конфигурация сущностей.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GameItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Type).HasMaxLength(100);
                entity.Property(e => e.Rarity);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Quantity);
                entity.Property(e => e.Description);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}