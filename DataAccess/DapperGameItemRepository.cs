using Dapper;
using Microsoft.Data.SqlClient;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace DataAccess
{
    public class DapperGameItemRepository : IRepository<GameItem>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Инициализирует новый экземпляр репозитория Dapper.
        /// </summary>
        /// <param name="connectionString">Строка подключения к базе данных.</param>
        public DapperGameItemRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Создает и возвращает соединение с базой данных.
        /// </summary>
        /// <returns>Экземпляр соединения с БД.</returns>
        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        /// <summary>
        /// Создает таблицу при первом обращении к БД
        /// </summary>
        private void EnsureTableOnFirstAccess()
        {
            try
            {
                using var conn = CreateConnection();
                conn.Open();

                var sql = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='GameItems' and xtype='U')
                    CREATE TABLE GameItems (
                        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
                        Name NVARCHAR(255) NOT NULL,
                        Type NVARCHAR(100),
                        Rarity INT,
                        Price DECIMAL(18,2),
                        Quantity INT,
                        Description NVARCHAR(MAX)
                    )";

                conn.Execute(sql);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Не удалось создать таблицу: {ex.Message}");
            }
        }

        public IEnumerable<GameItem> GetAll()
        {
            EnsureTableOnFirstAccess();
            using var conn = CreateConnection();
            conn.Open();
            var sql = "SELECT * FROM GameItems";
            return conn.Query<GameItem>(sql).ToList();
        }

        public GameItem? GetById(Guid id)
        {
            EnsureTableOnFirstAccess();
            using var conn = CreateConnection();
            conn.Open();
            var sql = "SELECT TOP 1 * FROM GameItems WHERE Id = @Id";
            return conn.QuerySingleOrDefault<GameItem>(sql, new { Id = id });
        }

        public void Add(GameItem item)
        {
            EnsureTableOnFirstAccess();
            if (item.Id == Guid.Empty) item.Id = Guid.NewGuid();
            using var conn = CreateConnection();
            conn.Open();
            var sql = @"INSERT INTO GameItems (Id, Name, Type, Rarity, Price, Quantity, Description)
                        VALUES (@Id, @Name, @Type, @Rarity, @Price, @Quantity, @Description)";
            conn.Execute(sql, item);
        }

        public void Update(GameItem item)
        {
            EnsureTableOnFirstAccess();
            using var conn = CreateConnection();
            conn.Open();
            var sql = @"UPDATE GameItems SET Name = @Name, Type = @Type, Rarity = @Rarity, 
                        Price = @Price, Quantity = @Quantity, Description = @Description
                        WHERE Id = @Id";
            var affected = conn.Execute(sql, item);
            if (affected == 0) throw new InvalidOperationException("Элемент не найден");
        }

        public void Delete(Guid id)
        {
            EnsureTableOnFirstAccess();
            using var conn = CreateConnection();
            conn.Open();
            var sql = "DELETE FROM GameItems WHERE Id = @Id";
            conn.Execute(sql, new { Id = id });
        }
    }
}