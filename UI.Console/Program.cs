using DataAccess;
using Logic;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Model;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите тип репозитория:");
        Console.WriteLine("1 - Entity Framework");
        Console.WriteLine("2 - Dapper");
        Console.Write("Ваш выбор: ");

        var choice = Console.ReadLine();

        try
        {
            string connStr = @"Server=(LocalDB)\MSSQLLocalDB;Database=LabGameItemsDb;Trusted_Connection=True;TrustServerCertificate=True;";

            IRepository<GameItem> repo;
            GameItemLogic logic;

            if (choice == "1")
            {
                // Сначала создаем БД через EF Core
                Console.WriteLine("Создаем БД через EF Core...");
                var optionsBuilder = new DbContextOptionsBuilder<DBContext>();
                optionsBuilder.UseSqlServer(connStr);
                var context = new DBContext(optionsBuilder.Options);
                context.Database.EnsureCreated(); // Явно создаем БД

                repo = new EfGameItemRepository(context);
                logic = new GameItemLogic(repo);
                Console.WriteLine("Используется Entity Framework Core");
            }
            else
            {
                // Dapper - сначала гарантируем создание БД через EF
                Console.WriteLine("Используется Dapper (создаем БД через EF Core)...");

                // Создаем БД через EF Core
                var optionsBuilder = new DbContextOptionsBuilder<DBContext>();
                optionsBuilder.UseSqlServer(connStr);
                var context = new DBContext(optionsBuilder.Options);
                context.Database.EnsureCreated(); // Явно создаем БД

                // Теперь используем Dapper
                repo = new DapperGameItemRepository(connStr);
                logic = new GameItemLogic(repo);
            }

            // Проверяем подключение
            Console.WriteLine("Проверяем подключение...");
            var items = logic.GetAll();
            Console.WriteLine($"Успешно! Загружено {items.Count()} предметов");

            // Добавляем тестовые данные если таблица пуста
            if (!items.Any())
            {
                Console.WriteLine("Добавляем тестовые данные...");
                logic.Add(new GameItem { Name = "Короткий меч", Type = "Оружие", Rarity = 2, Price = 10.5m, Quantity = 3 });
                logic.Add(new GameItem { Name = "Зелье здоровья", Type = "Используемое", Rarity = 1, Price = 2.0m, Quantity = 10 });
                Console.WriteLine("Тестовые данные добавлены!");
            }

            while (true)
            {
                Console.WriteLine("\n1. Список  2. Добавить  3. Изменить  4. Удалить");
                Console.WriteLine("5. Группировка по типу  6. Предметы по редкости  7. Цена инвентаря");
                Console.WriteLine("8. Удалить базу данных  0. Выход\n");
                Console.Write("Выбор: ");
                var c = Console.ReadLine();
                if (c == "0") break;

                try
                {
                    switch (c)
                    {
                        case "1":
                            Console.Clear();
                            foreach (var it in logic.GetAll())
                                Console.WriteLine($"{it.Id} | {it.Name} | {it.Type} | R{it.Rarity} | Q:{it.Quantity} | {it.Price:C}");
                            break;

                        case "2":
                            Console.Clear();
                            var ni = new GameItem();
                            Console.Write("Имя: "); ni.Name = Console.ReadLine() ?? "";
                            Console.Write("Тип: "); ni.Type = Console.ReadLine() ?? "";
                            Console.Write("Редкость (1..5): "); ni.Rarity = int.Parse(Console.ReadLine() ?? "1");
                            Console.Write("Количество: "); ni.Quantity = int.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Цена: "); ni.Price = decimal.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Описание: "); ni.Description = Console.ReadLine() ?? "";
                            logic.Add(ni);
                            Console.WriteLine("Добавлено.");
                            break;

                        case "3":
                            Console.Write("\nВведите айди для изменения: "); var idStr = Console.ReadLine();
                            if (Guid.TryParse(idStr, out var idEdit))
                            {
                                var existing = logic.Get(idEdit);
                                if (existing == null) { Console.WriteLine("Не найдено."); break; }
                                Console.Write($"Имя ({existing.Name}): "); var n = Console.ReadLine(); if (!string.IsNullOrEmpty(n)) existing.Name = n;
                                Console.Write($"Тип ({existing.Type}): "); var t = Console.ReadLine(); if (!string.IsNullOrEmpty(t)) existing.Type = t;
                                Console.Write($"Редкость ({existing.Rarity}): "); var rStr = Console.ReadLine(); if (int.TryParse(rStr, out var rr)) existing.Rarity = rr;
                                Console.Write($"Количество ({existing.Quantity}): "); var qStr = Console.ReadLine(); if (int.TryParse(qStr, out var qq)) existing.Quantity = qq;
                                Console.Write($"Цена ({existing.Price}): "); var pStr = Console.ReadLine(); if (decimal.TryParse(pStr, out var pp)) existing.Price = pp;
                                Console.Write($"Описание ({existing.Description}): "); var d = Console.ReadLine(); if (!string.IsNullOrEmpty(d)) existing.Description = d;
                                logic.Update(existing);
                                Console.WriteLine("Обновлено.");
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("Неверный айди.");
                            }
                            break;

                        case "4":
                            Console.Write("\nВведите айди для удаления: ");
                            if (Guid.TryParse(Console.ReadLine(), out var idDel))
                            {
                                logic.Delete(idDel);
                                Console.WriteLine("Удалено.");
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("Неверный айди.");
                            }
                            break;

                        case "5":
                            Console.Clear();
                            var groups = logic.GroupByType();
                            foreach (var g in groups) Console.WriteLine($"{g.Key}: {g.Value.Count}");
                            break;

                        case "6":
                            Console.Clear();
                            Console.Write("Введите редкость (1-5): ");
                            if (int.TryParse(Console.ReadLine(), out var mr))
                            {
                                foreach (var it in logic.GetByMinRarity(mr))
                                    Console.WriteLine($"{it.Name} | R{it.Rarity}");
                            }
                            break;

                        case "7":
                            Console.Clear();
                            Console.WriteLine($"Общая стоимость инвентаря: {logic.TotalInventoryValue():C}");
                            break;

                        case "8":
                            Console.Clear();
                            Console.WriteLine("ВНИМАНИЕ: Это удалит всю базу данных и все данные!");
                            Console.Write("Вы уверены? (y/N): ");
                            var confirm = Console.ReadLine()?.ToLower();

                            if (confirm == "y" || confirm == "yes")
                            {
                                try
                                {
                                    DeleteDatabase(connStr);
                                    Console.WriteLine("База данных успешно удалена. Приложение будет закрыто.");
                                    Console.WriteLine("Запустите приложение снова для создания новой базы данных.");
                                    Console.ReadKey();
                                    return;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Ошибка при удалении базы данных: {ex.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Удаление отменено.");
                            }
                            break;

                        default:
                            Console.Clear();
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка подключения: {ex.Message}");
            Console.WriteLine("Убедитесь, что LocalDB установлен и запущен");
            Console.ReadKey();
        }
    }

    /// <summary>
    /// Удаляет базу данных
    /// </summary>
    private static void DeleteDatabase(string connectionString)
    {
        var masterConnStr = connectionString.Replace("LabGameItemsDb", "master");

        using (var conn = new SqlConnection(masterConnStr))
        {
            conn.Open();

            var sql = @"
                IF EXISTS (SELECT name FROM sys.databases WHERE name = 'LabGameItemsDb')
                BEGIN
                    ALTER DATABASE LabGameItemsDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE LabGameItemsDb;
                END";

            using (var command = new SqlCommand(sql, conn))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}