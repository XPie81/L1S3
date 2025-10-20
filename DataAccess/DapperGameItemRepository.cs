using Dapper;
using Logic;
using Microsoft.Data.SqlClient;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace DataAccess
{
    /// <summary>
    /// Репозиторий, реализующий CRUD через Dapper и ADO.NET (SqlClient).
    /// </summary>
    public class DapperGameItemRepository : IRepository<GameItem>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="connectionString">Строка подключения к SQL Server.</param>
        public DapperGameItemRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            EnsureTable();
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        private void EnsureTable()
        {
            using var conn = CreateConnection();
            conn.Open();
            var sql = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='GameItems' and xtype='U')
                        CREATE TABLE GameItems (
                          Id UNIQUEIDENTIFIER PRIMARY KEY,
                          Name NVARCHAR(255) NOT NULL,
                          Type NVARCHAR(100),
                          Rarity INT,
                          Price DECIMAL(18,2),
                          Quantity INT,
                          Description NVARCHAR(MAX)
                        )";
            conn.Execute(sql);
        }

        /// <summary>
        /// Возвращает все предметы.
        /// </summary>
        public IEnumerable<GameItem> GetAll()
        {
            using var conn = CreateConnection();
            conn.Open();
            var sql = "SELECT * FROM GameItems";
            return conn.Query<GameItem>(sql).ToList();
        }

        /// <summary>
        /// Возвращает предмет по Id.
        /// </summary>
        public GameItem? GetById(Guid id)
        {
            using var conn = CreateConnection();
            conn.Open();
            var sql = "SELECT TOP 1 * FROM GameItems WHERE Id = @Id";
            return conn.QuerySingleOrDefault<GameItem>(sql, new { Id = id });
        }

        /// <summary>
        /// Добавляет предмет.
        /// </summary>
        public void Add(GameItem item)
        {
            if (item.Id == Guid.Empty) item.Id = Guid.NewGuid();
            using var conn = CreateConnection();
            conn.Open();
            var sql = @"INSERT INTO GameItems (Id, Name, Type, Rarity, Price, Quantity, Description)
                        VALUES (@Id, @Name, @Type, @Rarity, @Price, @Quantity, @Description)";
            conn.Execute(sql, item);
        }

        /// <summary>
        /// Обновляет предмет.
        /// </summary>
        public void Update(GameItem item)
        {
            using var conn = CreateConnection();
            conn.Open();
            var sql = @"UPDATE GameItems SET Name = @Name, Type = @Type, Rarity = @Rarity, Price = @Price, Quantity = @Quantity, Description = @Description
                        WHERE Id = @Id";
            var affected = conn.Execute(sql, item);
            if (affected == 0) throw new InvalidOperationException("Элемент не найден");
        }

        /// <summary>
        /// Удаляет предмет по Id.
        /// </summary>
        public void Delete(Guid id)
        {
            using var conn = CreateConnection();
            conn.Open();
            var sql = "DELETE FROM GameItems WHERE Id = @Id";
            conn.Execute(sql, new { Id = id });
        }
    }
}
