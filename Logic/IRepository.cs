using System;
using System.Collections.Generic;

namespace Model
{
    public interface IRepository<T>
    {
        /// <summary>
        /// Возвращает список всех сущностей
        /// </summary>
        /// <returns>Список всех сущностей</returns>
        IEnumerable<T> GetAll();
        /// <summary>
        /// Возвращает одну сущность по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности</param>
        /// <returns>Сущность</returns>
        T? GetById(Guid id);
        /// <summary>
        /// Добавляет новую сущность в хранилище
        /// </summary>
        /// <param name="item">Сущность</param>
        void Add(T item);
        /// <summary>
        /// Обновляет существующую сущность
        /// </summary>
        /// <param name="item">Сущность с изменёнными данными</param>
        void Update(T item);
        /// <summary>
        /// Удаляет сущность по идентификатору
        /// </summary>
        /// <param name="id">Уникальный идентификатор сущности</param>
        void Delete(Guid id);
    }
}