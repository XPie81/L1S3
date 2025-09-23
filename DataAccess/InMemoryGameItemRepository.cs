using System;
using System.Collections.Generic;
using System.Linq;
using Model;

namespace DataAccess
{
    public class InMemoryGameItemRepository : IRepository<GameItem>
    {
        private readonly List<GameItem> _items = new();

        /// <summary>
        /// Возвращает копию списка всех предметов
        /// </summary>
        public IEnumerable<GameItem> GetAll()
        {
            return _items.ToList();
        }

        /// <summary>
        /// Возвращает предмет по идентификатору
        /// </summary>
        /// <param name="id">Уникальный идентификатор</param>
        /// <returns>Предмет или null, если не найден</returns>
        public GameItem? GetById(Guid id)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }

        /// <summary>
        /// Добавляет новый предмет в список
        /// </summary>
        /// <param name="item">Предмет</param>
        public void Add(GameItem item)
        {
            if (item.Id == Guid.Empty) item.Id = Guid.NewGuid();
            _items.Add(item);
        }

        /// <summary>
        /// Обновляет существующий предмет по идентификатору
        /// </summary>
        /// <param name="item">Предмет с изменёнными данными</param>
        public void Update(GameItem item)
        {
            var idx = _items.FindIndex(i => i.Id == item.Id);
            if (idx >= 0) _items[idx] = item;
            else throw new InvalidOperationException("Предмет не найден.");
        }

        /// <summary>
        /// Удаляет предмет по идентификатору
        /// </summary>
        /// <param name="id">Уникальный идентификатор</param>
        public void Delete(Guid id)
        {
            _items.RemoveAll(i => i.Id == id);
        }
    }
}
