using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;
using RPGInventorySystem.Domain.Models;

namespace RPGInventorySystem.Builders
{
    public class ArmorBuilder : IItemBuilder
    {
        private string _name = "Неизвестная броня";
        private float _weight = 10.0f;
        private ItemRarity _rarity = ItemRarity.Common;
        private int _value = 20;
        private int _defense = 5;
        private EquipmentSlot _slot = EquipmentSlot.Chest;

        public IItemBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public IItemBuilder SetWeight(float weight)
        {
            _weight = weight;
            return this;
        }

        public IItemBuilder SetRarity(ItemRarity rarity)
        {
            _rarity = rarity;
            return this;
        }

        public IItemBuilder SetValue(int value)
        {
            _value = value;
            return this;
        }

        public ArmorBuilder SetDefense(int defense)
        {
            _defense = defense;
            return this;
        }

        public ArmorBuilder SetSlot(EquipmentSlot slot)
        {
            _slot = slot;
            return this;
        }

        public IItem Build()
        {
            return new Armor(_name, _weight, _rarity, _value, _defense, _slot);
        }
    }
}