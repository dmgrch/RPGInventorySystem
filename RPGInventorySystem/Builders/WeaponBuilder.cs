using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;
using RPGInventorySystem.Domain.Models;

namespace RPGInventorySystem.Builders
{
    public class WeaponBuilder : IItemBuilder
    {
        private string _name = "Неизвестное оружие";
        private float _weight = 5.0f;
        private ItemRarity _rarity = ItemRarity.Common;
        private int _value = 10;
        private int _damage = 10;
        private EquipmentSlot _slot = EquipmentSlot.MainHand;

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

        public WeaponBuilder SetDamage(int damage)
        {
            _damage = damage;
            return this;
        }

        public WeaponBuilder SetSlot(EquipmentSlot slot)
        {
            _slot = slot;
            return this;
        }

        public IItem Build()
        {
            return new Weapon(_name, _weight, _rarity, _value, _damage, _slot);
        }
    }
}