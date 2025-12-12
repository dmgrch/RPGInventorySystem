using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;
using RPGInventorySystem.Domain.Models;

namespace RPGInventorySystem.Factories
{
    public class WeaponFactory : IItemFactory
    {
        private readonly int _baseDamage;
        private readonly EquipmentSlot _slot;
        private readonly ItemRarity _rarity;

        public WeaponFactory(int baseDamage, EquipmentSlot slot, ItemRarity rarity = ItemRarity.Common)
        {
            _baseDamage = baseDamage;
            _slot = slot;
            _rarity = rarity;
        }

        public IItem CreateItem(string name, float weight, int value)
        {
            return new Weapon(name, weight, _rarity, value, _baseDamage, _slot);
        }
    }
}