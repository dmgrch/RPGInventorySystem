using RPGInventorySystem.Domain.Interfaces;

namespace RPGInventorySystem.Domain
{
    public class Inventory
    {
        private readonly List<IItem> _items;

        public int Capacity { get; private set; }
        public float CurrentWeight => _items.Sum(item => item.Weight);

        public IEnumerable<IItem> Items => _items.AsReadOnly();

        public Inventory(int capacity = 20)
        {
            Capacity = capacity;
            _items = new List<IItem>();
        }

        public bool AddItem(IItem item)
        {
            if (CurrentWeight + item.Weight > Capacity)
            {
                Console.WriteLine("Недостаточно места в инвентаре");
                return false;
            }

            _items.Add(item);
            Console.WriteLine($"Предмет добавлен {item.Name}");
            return true;
        }

        public bool RemoveItem(IItem item)
        {
            if (_items.Remove(item))
            {
                Console.WriteLine($"Предмет удален: {item.Name}");
                return true;
            }

            Console.WriteLine($"Предмет не найден: {item.Name}");
            return false;
        }

        public void ShowInventory()
        {
            Console.WriteLine($"Инвентарь (Вес: {CurrentWeight}/{Capacity})");

            if (!_items.Any())
            {
                Console.WriteLine("Инвентарь пуст");
                return;
            }

            foreach (var item in _items)
            {
                Console.WriteLine($"- {item.GetDescription()}");
            }
        }
    }
}