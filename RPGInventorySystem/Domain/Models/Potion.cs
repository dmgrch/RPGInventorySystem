using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;

namespace RPGInventorySystem.Domain.Models
{
    public class Potion : Item, IUsable
    {
        public override ItemType Type => ItemType.Potion;
        public int HealAmount { get; private set; }

        public Potion(string name, float weight, ItemRarity rarity, int value, int healAmount)
            : base(name, weight, rarity, value)
        {
            HealAmount = healAmount;
        }

        public string Use()
        {
            return $"Использовано {Name}. Восстановлено {HealAmount} HP.";
        }

        public override string GetDescription()
        {
            return base.GetDescription() + $", Лечение: {HealAmount} HP";
        }
    }
}