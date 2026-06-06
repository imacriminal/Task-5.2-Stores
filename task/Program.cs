using System;
using System.Collections.Generic;

namespace Warehouse
{
    class Good
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    class Store
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class Storekeeper
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int StoreId { get; set; } = 0; // к какому складу привязан
    }

    class Program
    {
        static List<Good> goods = new List<Good>();
        static List<Store> stores = new List<Store>();
        static List<Storekeeper> keepers = new List<Storekeeper>();

        static int goodId = 1;
        static int storeId = 1;
        static int keeperId = 1;

        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== СКЛАД ===\n");
                Console.WriteLine("1. Добавить товар");
                Console.WriteLine("2. Добавить склад");
                Console.WriteLine("3. Добавить кладовщика");
                Console.WriteLine("4. Привязать кладовщика к складу");
                Console.WriteLine("5. Поступление товара");
                Console.WriteLine("6. Показать все товары");
                Console.WriteLine("7. Инфо о складе");
                Console.WriteLine("0. Выход");

                Console.Write("\nВыбери: ");
                string choice = Console.ReadLine();

                if (choice == "1") AddGood();
                else if (choice == "2") AddStore();
                else if (choice == "3") AddKeeper();
                else if (choice == "4") LinkKeeper();
                else if (choice == "5") AddQuantity();
                else if (choice == "6") ShowGoods();
                else if (choice == "7") ShowStoreInfo();
                else if (choice == "0") break;
                else Console.WriteLine("Неверный выбор!");

                Console.WriteLine("\nНажми Enter...");
                Console.ReadLine();
            }
        }

        static void AddGood()
        {
            Console.Write("Название товара: ");
            string name = Console.ReadLine();
            Console.Write("Цена: ");
            decimal price = decimal.Parse(Console.ReadLine());

            goods.Add(new Good { Id = goodId++, Name = name, Quantity = 0, Price = price });
            Console.WriteLine("Товар добавлен!");
        }

        static void AddStore()
        {
            Console.Write("Название склада: ");
            string name = Console.ReadLine();

            stores.Add(new Store { Id = storeId++, Name = name });
            Console.WriteLine("Склад добавлен!");
        }

        static void AddKeeper()
        {
            Console.Write("ФИО кладовщика: ");
            string name = Console.ReadLine();

            keepers.Add(new Storekeeper { Id = keeperId++, Name = name });
            Console.WriteLine("Кладовщик добавлен!");
        }

        static void LinkKeeper()
        {
            Console.Write("ID кладовщика: ");
            int kid = int.Parse(Console.ReadLine());
            Console.Write("ID склада: ");
            int sid = int.Parse(Console.ReadLine());

            var keeper = keepers.Find(k => k.Id == kid);
            if (keeper != null)
            {
                keeper.StoreId = sid;
                Console.WriteLine("Кладовщик привязан!");
            }
        }

        static void AddQuantity()
        {
            Console.Write("ID товара: ");
            int gid = int.Parse(Console.ReadLine());
            Console.Write("Количество: ");
            int qty = int.Parse(Console.ReadLine());

            var good = goods.Find(g => g.Id == gid);
            if (good != null)
            {
                good.Quantity += qty;
                Console.WriteLine("Товар поступил!");
            }
            else Console.WriteLine("Товар не найден!");
        }

        static void ShowGoods()
        {
            Console.WriteLine("\n=== Все товары ===");
            foreach (var g in goods)
            {
                Console.WriteLine($"ID:{g.Id} | {g.Name} | Цена: {g.Price} | На складе: {g.Quantity}");
            }
        }

        static void ShowStoreInfo()
        {
            Console.Write("ID склада: ");
            int id = int.Parse(Console.ReadLine());

            var store = stores.Find(s => s.Id == id);
            if (store == null) 
            {
                Console.WriteLine("Склад не найден!");
                return;
            }

            Console.WriteLine($"\nСклад: {store.Name}");

            var keeper = keepers.Find(k => k.StoreId == id);
            if (keeper != null)
                Console.WriteLine($"Кладовщик: {keeper.Name}");
            else
                Console.WriteLine("Кладовщик не назначен");
        }
    }
}