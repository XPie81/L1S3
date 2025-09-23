using System;
using System.Collections.Generic;
using System.Linq;
using Model;

namespace Logic
{
    public class GameItemLogic
    {
        private readonly IRepository<GameItem> _repo;

        public GameItemLogic(IRepository<GameItem> repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Возвращает все предметы
        /// </summary>
        public IEnumerable<GameItem> GetAll() => _repo.GetAll();

        /// <summary>
        /// Возвращает предмет по идентификатору
        /// </summary>
        /// <param name="id">Уникальный идентификатор</param>
        /// <returns>Предмет или null, если не найден</returns>
        public GameItem? Get(Guid id) => _repo.GetById(id);

        /// <summary>
        /// Добавляет новый предмет с проверкой данных
        /// </summary>
        /// <param name="item">Предмет</param>
        public void Add(GameItem item)
        {
            Validate(item);
            _repo.Add(item);
        }

        /// <summary>
        /// Обновляет существующий предмет с проверкой данных
        /// </summary>
        /// <param name="item">Предмет с изменёнными данными</param>
        public void Update(GameItem item)
        {
            Validate(item);
            _repo.Update(item);
        }

        /// <summary>
        /// Удаляет предмет по Id
        /// </summary>
        /// <param name="id">Уникальный идентификатор</param>
        public void Delete(Guid id) => _repo.Delete(id);

        /// <summary>
        /// Группирует предметы по типу
        /// </summary>
        /// <returns>Словарь: тип → список предметов</returns>
        public IDictionary<string, List<GameItem>> GroupByType()
        {
            return _repo.GetAll()
                        .GroupBy(i => string.IsNullOrWhiteSpace(i.Type) ? "Unknown" : i.Type)
                        .ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// Возвращает предметы с редкостью не ниже указанной
        /// </summary>
        /// <param name="minRarity">Минимальная редкость</param>
        public IEnumerable<GameItem> GetByMinRarity(int minRarity)
        {
            return _repo.GetAll().Where(i => i.Rarity >= minRarity);
        }

        /// <summary>
        /// Считает общую стоимость предметов в инвентаре
        /// </summary>
        /// <returns>Общую стоимость инвентаря</returns>
        public decimal TotalInventoryValue()
        {
            return _repo.GetAll().Sum(i => i.Price * i.Quantity);
        }

        /// <summary>
        /// Проверяет корректность данных предмета
        /// </summary>
        /// <param name="item">Предмет</param>
        private void Validate(GameItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (string.IsNullOrWhiteSpace(item.Name)) throw new ArgumentException("У предмета должно быть название");
            if (item.Rarity < 1 || item.Rarity > 5) throw new ArgumentException("Редкость предмета должна быть от 1 до 5");
            if (item.Quantity < 0) throw new ArgumentException("Количество не может быть отрицательным");
            if (item.Price < 0m) throw new ArgumentException("Цена не может быть отрицательной");
        }
    }
}
