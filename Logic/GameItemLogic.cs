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

        public IEnumerable<GameItem> GetAll() => _repo.GetAll();

        public GameItem? Get(Guid id) => _repo.GetById(id);

        public void Add(GameItem item)
        {
            Validate(item);
            _repo.Add(item);
        }

        public void Update(GameItem item)
        {
            Validate(item);
            _repo.Update(item);
        }

        public void Delete(Guid id) => _repo.Delete(id);

        public IDictionary<string, List<GameItem>> GroupByType()
        {
            return _repo.GetAll()
                        .GroupBy(i => string.IsNullOrWhiteSpace(i.Type) ? "Unknown" : i.Type)
                        .ToDictionary(g => g.Key, g => g.ToList());
        }

        public IEnumerable<GameItem> GetByMinRarity(int minRarity)
        {
            return _repo.GetAll().Where(i => i.Rarity >= minRarity);
        }

        public decimal TotalInventoryValue()
        {
            return _repo.GetAll().Sum(i => i.Price * i.Quantity);
        }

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
