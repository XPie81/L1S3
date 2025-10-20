using Logic;
using System;

namespace Model
{
    public class GameItem : IDomainObject
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Идентификатор предмета
        public string Name { get; set; } = string.Empty; // Название предмета
        public string Type { get; set; } = string.Empty; // Тип предмета
        public int Rarity { get; set; } = 1; // Редкость предмета (1-5)
        public decimal Price { get; set; } = 0m; // Стоимость
        public int Quantity { get; set; } = 0; // Количество
        public string Description { get; set; } = string.Empty; // Описание
    }
}