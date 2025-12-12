using RPGInventorySystem.Domain;
using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;
using RPGInventorySystem.Domain.Models;
using RPGInventorySystem.Factories;
using RPGInventorySystem.Builders;
using RPGInventorySystem.Strategies;

namespace RPGInventorySystem
{
    class Program
    {
        static void Main(string[] args)
        {   
            // 1. СОЗДАНИЕ ИНВЕНТАРЯ
            Console.WriteLine("1. СОЗДАНИЕ ИНВЕНТАРЯ");
            var inventory = new Inventory(capacity: 50);
            Console.WriteLine($"Создан инвентарь с вместимостью {inventory.Capacity}");
            Console.WriteLine();
            
            // 2. СОЗДАНИЕ ПРЕДМЕТОВ ЧЕРЕЗ ФАБРИКИ
            Console.WriteLine("2. СОЗДАНИЕ ПРЕДМЕТОВ ЧЕРЕЗ ФАБРИКИ");
            
            // Фабрика для одноручного меча
            IItemFactory swordFactory = new WeaponFactory(
                baseDamage: 15, 
                slot: EquipmentSlot.MainHand, 
                rarity: ItemRarity.Uncommon);
            
            // Фабрика для нагрудника
            IItemFactory chestArmorFactory = new ArmorFactory(
                baseDefense: 10,
                slot: EquipmentSlot.Chest,
                rarity: ItemRarity.Common);
            
            // Фабрика для зелья здоровья
            IItemFactory potionFactory = new PotionFactory(
                healAmount: 50,
                rarity: ItemRarity.Common);
            
            // Создаем предметы через фабрики
            var sword = swordFactory.CreateItem("Стальной меч", 8.5f, 150);
            var chestArmor = chestArmorFactory.CreateItem("Кожаный нагрудник", 12.0f, 80);
            var healthPotion = potionFactory.CreateItem("Зелье здоровья", 1.0f, 25);
            
            Console.WriteLine($"Создано оружие: {sword.GetDescription()}");
            Console.WriteLine($"Создана броня: {chestArmor.GetDescription()}");
            Console.WriteLine($"Создано зелье: {healthPotion.GetDescription()}");
            Console.WriteLine();
            
            // 3. СОЗДАНИЕ ПРЕДМЕТОВ ЧЕРЕЗ СТРОИТЕЛЕЙ
            Console.WriteLine("3. СОЗДАНИЕ ПРЕДМЕТОВ ЧЕРЕЗ СТРОИТЕЛЕЙ");
            
            // Создаем улучшенный лук через WeaponBuilder
            var weaponBuilder = new WeaponBuilder();
            weaponBuilder.SetName("Лук охотника");
            weaponBuilder.SetWeight(4.5f);
            weaponBuilder.SetRarity(ItemRarity.Rare);
            weaponBuilder.SetValue(300);
            weaponBuilder.SetDamage(12);
            weaponBuilder.SetSlot(EquipmentSlot.TwoHanded);
            
            var bow = (Weapon)weaponBuilder.Build();
            
            // Создаем шлем через ArmorBuilder
            var armorBuilder = new ArmorBuilder();
            armorBuilder.SetName("Шлем стражника");
            armorBuilder.SetWeight(5.0f);
            armorBuilder.SetRarity(ItemRarity.Uncommon);
            armorBuilder.SetValue(120);
            armorBuilder.SetDefense(8);
            armorBuilder.SetSlot(EquipmentSlot.Head);
            
            var helmet = (Armor)armorBuilder.Build();
            
            Console.WriteLine($"Создан лук: {bow.GetDescription()}");
            Console.WriteLine($"Создан шлем: {helmet.GetDescription()}");
            Console.WriteLine();
            
            // 4. ДОБАВЛЕНИЕ ПРЕДМЕТОВ В ИНВЕНТАРЬ
            Console.WriteLine("4. ДОБАВЛЕНИЕ ПРЕДМЕТОВ В ИНВЕНТАРЬ");
            
            inventory.AddItem(sword);
            inventory.AddItem(chestArmor);
            inventory.AddItem(healthPotion);
            inventory.AddItem(bow);
            inventory.AddItem(helmet);
            Console.WriteLine();
            
            // 5. СОДЕРЖИМОЕ ИНВЕНТАРЯ
            Console.WriteLine("5. СОДЕРЖИМОЕ ИНВЕНТАРЯ");
            inventory.ShowInventory();
            Console.WriteLine();
            
            // 6. УЛУЧШЕНИЕ ПРЕДМЕТОВ
            Console.WriteLine("8. УЛУЧШЕНИЕ ПРЕДМЕТОВ");
            
            // Создаем стратегии улучшения
            IEnhancementStrategy safeEnhancement = new SafeEnhancement();
            IEnhancementStrategy riskyEnhancement = new RiskyEnhancement();
            
            // Улучшаем лук безопасным способом
            Console.WriteLine($"Улучшаем {bow.Name} безопасным способом:");
            safeEnhancement.Enhance(bow);
            
            // Улучшаем шлем рискованным способом
            Console.WriteLine($"\nУлучшаем {helmet.Name} рискованным способом:");
            riskyEnhancement.Enhance(helmet);
            Console.WriteLine();
            
            // 7. ИНВЕНТАРЬ ПОСЛЕ УЛУЧШЕНИЙ
            Console.WriteLine("9. ИНВЕНТАРЬ ПОСЛЕ УЛУЧШЕНИЙ");
            inventory.ShowInventory();
            Console.WriteLine();
            
            // 8. УДАЛЕНИЕ ПРЕДМЕТА
            Console.WriteLine("10. УДАЛЕНИЕ ПРЕДМЕТА");
            inventory.RemoveItem(healthPotion);
            Console.WriteLine();
            
            // 9. ФИНАЛЬНОЕ СОСТОЯНИЕ ИНВЕНТАРЯ
            Console.WriteLine("11. ФИНАЛЬНОЕ СОСТОЯНИЕ ИНВЕНТАРЯ");
            inventory.ShowInventory();
        }
    }
}