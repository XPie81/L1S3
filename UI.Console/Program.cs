using DataAccess;
using Logic;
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
                Console.WriteLine("Используется Entity Framework Core");
                var context = new DBContext();
                context.Database.EnsureCreated();
                repo = new EfGameItemRepository(context);
                logic = new GameItemLogic(repo);
            }
            else
            {
                Console.WriteLine("Используется Dapper");
                repo = new DapperGameItemRepository(connStr);
                logic = new GameItemLogic(repo);
            }

            Console.WriteLine("Проверяем подключение...");
            var items = logic.GetAll();
            Console.WriteLine($"Успешно! Загружено {items.Count()} предметов");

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

                            Console.Write("Имя: ");
                            ni.Name = Console.ReadLine() ?? "";

                            Console.Write("Тип: ");
                            ni.Type = Console.ReadLine() ?? "";

                            // Валидация редкости
                            ni.Rarity = ReadValidatedInt("Редкость (1..5): ", 1, 5);

                            // Валидация количества
                            ni.Quantity = ReadValidatedInt("Количество: ", 0, 1000000);

                            // Валидация цены
                            ni.Price = ReadValidatedDecimal("Цена: ", 0, 1000000);

                            Console.Write("Описание: ");
                            ni.Description = Console.ReadLine() ?? "";

                            logic.Add(ni);
                            Console.WriteLine("Добавлено.");
                            break;

                        case "3":
                            Console.Write("\nВведите айди для изменения: ");
                            var idStr = Console.ReadLine();
                            if (Guid.TryParse(idStr, out var idEdit))
                            {
                                var existing = logic.Get(idEdit);
                                if (existing == null)
                                {
                                    Console.WriteLine("Не найдено.");
                                    break;
                                }

                                Console.Write($"Имя ({existing.Name}): ");
                                var n = Console.ReadLine();
                                if (!string.IsNullOrEmpty(n)) existing.Name = n;

                                Console.Write($"Тип ({existing.Type}): ");
                                var t = Console.ReadLine();
                                if (!string.IsNullOrEmpty(t)) existing.Type = t;

                                // Валидация редкости
                                Console.Write($"Редкость ({existing.Rarity}): ");
                                var rStr = Console.ReadLine();
                                if (!string.IsNullOrEmpty(rStr))
                                {
                                    if (int.TryParse(rStr, out var rr) && rr >= 1 && rr <= 5)
                                        existing.Rarity = rr;
                                    else
                                        Console.WriteLine("Ошибка: редкость должна быть числом от 1 до 5. Значение не изменено.");
                                }

                                // Валидация количества
                                Console.Write($"Количество ({existing.Quantity}): ");
                                var qStr = Console.ReadLine();
                                if (!string.IsNullOrEmpty(qStr))
                                {
                                    if (int.TryParse(qStr, out var qq) && qq >= 0)
                                        existing.Quantity = qq;
                                    else
                                        Console.WriteLine("Ошибка: количество должно быть неотрицательным числом. Значение не изменено.");
                                }

                                // Валидация цены
                                Console.Write($"Цена ({existing.Price}): ");
                                var pStr = Console.ReadLine();
                                if (!string.IsNullOrEmpty(pStr))
                                {
                                    if (decimal.TryParse(pStr, out var pp) && pp >= 0)
                                        existing.Price = pp;
                                    else
                                        Console.WriteLine("Ошибка: цена должна быть неотрицательным числом. Значение не изменено.");
                                }

                                Console.Write($"Описание ({existing.Description}): ");
                                var d = Console.ReadLine();
                                if (!string.IsNullOrEmpty(d)) existing.Description = d;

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
                            var minRarity = ReadValidatedInt("Введите редкость (1-5): ", 1, 5);
                            foreach (var it in logic.GetByMinRarity(minRarity))
                                Console.WriteLine($"{it.Name} | R{it.Rarity}");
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

        using (var conn = new Microsoft.Data.SqlClient.SqlConnection(masterConnStr))
        {
            conn.Open();

            var sql = @"
                IF EXISTS (SELECT name FROM sys.databases WHERE name = 'LabGameItemsDb')
                BEGIN
                    ALTER DATABASE LabGameItemsDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE LabGameItemsDb;
                END";

            using (var command = new Microsoft.Data.SqlClient.SqlCommand(sql, conn))
            {
                command.ExecuteNonQuery();
            }
        }
    }

    /// <summary>
    /// Читает и проверяет целое число с заданным диапазоном
    /// </summary>
    private static int ReadValidatedInt(string prompt, int minValue, int maxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (int.TryParse(input, out int result) && result >= minValue && result <= maxValue)
            {
                return result;
            }

            Console.WriteLine($"Ошибка: введите целое число от {minValue} до {maxValue}");
        }
    }

    /// <summary>
    /// Читает и проверяет десятичное число с заданным диапазоном
    /// </summary>
    private static decimal ReadValidatedDecimal(string prompt, decimal minValue, decimal maxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (decimal.TryParse(input, out decimal result) && result >= minValue && result <= maxValue)
            {
                return result;
            }

            Console.WriteLine($"Ошибка: введите число от {minValue} до {maxValue}");
        }
    }
}