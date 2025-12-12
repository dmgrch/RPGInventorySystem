using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;

namespace RPGInventorySystem.Domain.Models
{
    public class Weapon : Item, IEquippable
    {
        public override ItemType Type => ItemType.Weapon;
        public EquipmentSlot Slot { get; private set; }
        public int Damage { get; private set; }
        public int Level { get; private set; } = 1;

        public Weapon(string name, float weight, ItemRarity rarity, int value, int damage, EquipmentSlot slot)
            : base(name, weight, rarity, value)
        {
            Damage = damage;
            Slot = slot;
        }

        public void Equip()
        {
            Console.WriteLine($"Экипировано: {Name} (Урон: {GetCurrentDamage()})");
        }

        public int GetCurrentDamage()
        {
            return (int)(Damage * (1 + (Level - 1) * 0.1f));
        }

        public void Upgrade(int additionalDamage = 0)
        {
            Level++;
            if (additionalDamage > 0)
                Damage += additionalDamage;

            Console.WriteLine($"{Name} улучшен до уровня {Level}. Новый урон: {GetCurrentDamage()}");    
        }

        public override string GetDescription()
        {
            return base.GetDescription() + $", Урон: {GetCurrentDamage()}, Уровень: {Level}, Слот: {Slot}";
        }
    }
}