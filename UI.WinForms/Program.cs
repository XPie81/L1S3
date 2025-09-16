using System;
using System.Linq;
using System.Windows.Forms;
using DataAccess;
using Logic;
using Model;

namespace UI.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var repo = new InMemoryGameItemRepository();
            var logic = new GameItemLogic(repo);

            if (!logic.GetAll().Any())
            {
                logic.Add(new GameItem { Name = "Короткий меч", Type = "Оружие", Rarity = 2, Price = 10.5m, Quantity = 3 });
                logic.Add(new GameItem { Name = "Зелье здоровья", Type = "Используемое", Rarity = 1, Price = 2.0m, Quantity = 10 });
            }

            Application.Run(new FormMain(logic));
        }
    }
}
