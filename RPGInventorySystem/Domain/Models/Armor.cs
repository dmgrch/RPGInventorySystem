using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;

namespace RPGInventorySystem.Domain.Models
{
    public class Armor : Item, IEquippable
    {
        public override ItemType Type => ItemType.Armor;
        public EquipmentSlot Slot { get; private set; }
        public int Defense { get; private set; }
        public int Level { get; private set; } = 1;

        public Armor(string name, float weight, ItemRarity rarity, int value,
                    int defense, EquipmentSlot slot)
            : base(name, weight, rarity, value)
        {
            Defense = defense;
            Slot = slot;
        }

        public void Equip()
        {
            Console.WriteLine($"Экипировано: {Name} (Защита: {GetCurrentDefense()})");
        }

        public int GetCurrentDefense()
        {
            return (int)(Defense * (1 + (Level - 1) * 0.1f));
        }

        public void Upgrade(int additionalDefense = 0)
        {
            Level++;
            if (additionalDefense > 0)
                Defense += additionalDefense;
            
            Console.WriteLine($"{Name} улучшен до уровня {Level}. Новая защита: {GetCurrentDefense()}");
        }

        public override string GetDescription()
        {
            return base.GetDescription() + $", Защита: {GetCurrentDefense()}, Уровень: {Level}, Слот: {Slot}";
        }
    }
}