using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;

namespace RPGInventorySystem.Domain.Models
{
    public abstract class Item : IItem
    {
        public string Name { get; protected set; }

        public float Weight { get; protected set; }
        public abstract ItemType Type { get; }
        public ItemRarity Rarity { get; protected set; }
        public int Value { get; protected set; }

        protected Item(string name, float weight, ItemRarity rarity, int value)
        {
            Name = name;
            Weight = weight;
            Rarity = rarity;
            Value = value;
        }

        public virtual string GetDescription()
        {
            return $"{Name} ({Type}) - Редкость: {Rarity}, Вес: {Weight}, Стоимость: {Value}";
        }

        public override string ToString()
        {
            return GetDescription();
        }
    }
}