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

        public DapperGameItemRepository(string connectionString)
        {
            _connectionString = connectionString;
            EnsureDatabaseAndTableCreated();
        }

        /// <summary>
        /// Создает базу данных и таблицу, если они не существуют
        /// </summary>
        private void EnsureDatabaseAndTableCreated()
        {
            try
            {
                // Сначала создаем БД если ее нет
                CreateDatabaseIfNotExists();

                // Затем создаем таблицу если ее нет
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
                throw new InvalidOperationException($"Не удалось создать БД и таблицу: {ex.Message}");
            }
        }

        /// <summary>
        /// Создает базу данных если она не существует
        /// </summary>
        private void CreateDatabaseIfNotExists()
        {
            // Подключаемся к master базе данных
            var masterConnStr = _connectionString.Replace("LabGameItemsDb", "master");

            using var conn = new SqlConnection(masterConnStr);
            conn.Open();

            var sql = @"
                IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'LabGameItemsDb')
                BEGIN
                    CREATE DATABASE LabGameItemsDb;
                END";

            conn.Execute(sql);
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        // Остальные методы остаются без изменений...
        public IEnumerable<GameItem> GetAll()
        {
            using var conn = CreateConnection();
            conn.Open();
            var sql = "SELECT * FROM GameItems";
            return conn.Query<GameItem>(sql).ToList();
        }

        public GameItem? GetById(Guid id)
        {
            using var conn = CreateConnection();
            conn.Open();
            var sql = "SELECT TOP 1 * FROM GameItems WHERE Id = @Id";
            return conn.QuerySingleOrDefault<GameItem>(sql, new { Id = id });
        }

        public void Add(GameItem item)
        {
            if (item.Id == Guid.Empty) item.Id = Guid.NewGuid();
            using var conn = CreateConnection();
            conn.Open();
            var sql = @"INSERT INTO GameItems (Id, Name, Type, Rarity, Price, Quantity, Description)
                        VALUES (@Id, @Name, @Type, @Rarity, @Price, @Quantity, @Description)";
            conn.Execute(sql, item);
        }

        public void Update(GameItem item)
        {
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
            using var conn = CreateConnection();
            conn.Open();
            var sql = "DELETE FROM GameItems WHERE Id = @Id";
            conn.Execute(sql, new { Id = id });
        }
    }
}