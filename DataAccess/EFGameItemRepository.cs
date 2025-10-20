using Logic;
using Microsoft.EntityFrameworkCore;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess
{
    /// <summary>
    /// Репозиторий, реализующий CRUD через Entity Framework Core.
    /// </summary>
    public class EfGameItemRepository : IRepository<GameItem>
    {
        private readonly DBContext _context;

        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="context">EF DbContext.</param>
        public EfGameItemRepository(DBContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Возвращает все предметы.
        /// </summary>
        public IEnumerable<GameItem> GetAll()
        {
            return _context.GameItems.AsNoTracking().ToList();
        }

        /// <summary>
        /// Возвращает предмет по Id.
        /// </summary>
        public GameItem? GetById(Guid id)
        {
            return _context.GameItems.Find(id);
        }

        /// <summary>
        /// Добавляет предмет в базу и сохраняет изменения.
        /// </summary>
        public void Add(GameItem item)
        {
            if (item.Id == Guid.Empty) item.Id = Guid.NewGuid();
            _context.GameItems.Add(item);
            _context.SaveChanges();
        }

        /// <summary>
        /// Обновляет предмет и сохраняет изменения.
        /// </summary>
        public void Update(GameItem item)
        {
            var existing = _context.GameItems.Find(item.Id);
            if (existing == null) throw new InvalidOperationException("Элемент не найден");
            _context.Entry(existing).CurrentValues.SetValues(item);
            _context.SaveChanges();
        }

        /// <summary>
        /// Удаляет предмет по Id и сохраняет изменения.
        /// </summary>
        public void Delete(Guid id)
        {
            var existing = _context.GameItems.Find(id);
            if (existing != null)
            {
                _context.GameItems.Remove(existing);
                _context.SaveChanges();
            }
        }
    }
}
