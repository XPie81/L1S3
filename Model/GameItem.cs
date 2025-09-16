using System;

namespace Model
{
    public class GameItem
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Идентификатор
        public string Name { get; set; } = string.Empty; // Имя
        public string Type { get; set; } = string.Empty; // Тип
        public int Rarity { get; set; } = 1; // Редкость (1-5)
        public decimal Price { get; set; } = 0m; // Цена
        public int Quantity { get; set; } = 0; // Количество
        public string Description { get; set; } = string.Empty; // Описание
    }
}