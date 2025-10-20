using System;
using DataAccess;
using Logic;
using Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите тип репозитория:");
        Console.WriteLine("1 - Entity Framework");
        Console.WriteLine("2 - Dapper");
        Console.Write("Ваш выбор: ");
        var repoChoice = Console.ReadLine();

        IRepository<GameItem> repo = null;
        GameItemLogic logic = null;

        try
        {
            if (repoChoice == "1")
            {
                // EF Core репозиторий
                var connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=LabGameItemsDb;Integrated Security=True;TrustServerCertificate=true";
                var optionsBuilder = new DbContextOptionsBuilder<DBContext>();
                optionsBuilder.UseSqlServer(connStr);

                var context = new DBContext(optionsBuilder.Options);
                repo = new EfGameItemRepository(context);
                logic = new GameItemLogic(repo);
                Console.WriteLine("Используется Entity Framework Core");
            }
            else if (repoChoice == "2")
            {
                // Dapper репозиторий
                var connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=LabGameItemsDb;Integrated Security=True;TrustServerCertificate=true";
                repo = new DapperGameItemRepository(connStr);
                logic = new GameItemLogic(repo);
                Console.WriteLine("Используется Dapper");
            }
            else
            {
                Console.WriteLine("Неверный выбор. Используется Entity Framework по умолчанию.");
                var connStr = @"Server=(localdb)\MSSQLLocalDB;Database=LabGameItemsDb;Trusted_Connection=True;";
                var optionsBuilder = new DbContextOptionsBuilder<DBContext>();
                optionsBuilder.UseSqlServer(connStr);

                var context = new DBContext(optionsBuilder.Options);
                repo = new EfGameItemRepository(context);
                logic = new GameItemLogic(repo);
            }

            if (!logic.GetAll().Any())
            {
                logic.Add(new GameItem { Name = "Короткий меч", Type = "Оружие", Rarity = 2, Price = 10.5m, Quantity = 3 });
                logic.Add(new GameItem { Name = "Зелье здоровья", Type = "Используемое", Rarity = 1, Price = 2.0m, Quantity = 10 });
            }

            while (true)
            {
                Console.WriteLine("\n1. Список  2. Добавить  3. Изменить 4. Удалить");
                Console.WriteLine("5. Группировка по типу  6. Предметы по редкости  7. Цена инвентаря 0. Выход\n");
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
            Console.WriteLine($"Ошибка подключения к БД: {ex.Message}");
            Console.WriteLine("Убедитесь, что установлен SQL Server Express LocalDB");
            Console.ReadKey();
        }
    }
}