using System;
using System.Collections.Generic;
using System.Linq;
using Model;

namespace DataAccess
{
    public class InMemoryGameItemRepository : IRepository<GameItem>
    {
        private readonly List<GameItem> _items = new();

        public IEnumerable<GameItem> GetAll()
        {
            return _items.ToList();
        }

        public GameItem? GetById(Guid id)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }

        public void Add(GameItem item)
        {
            if (item.Id == Guid.Empty) item.Id = Guid.NewGuid();
            _items.Add(item);
        }

        public void Update(GameItem item)
        {
            var idx = _items.FindIndex(i => i.Id == item.Id);
            if (idx >= 0) _items[idx] = item;
            else throw new InvalidOperationException("Предмет не найден.");
        }

        public void Delete(Guid id)
        {
            _items.RemoveAll(i => i.Id == id);
        }
    }
}
