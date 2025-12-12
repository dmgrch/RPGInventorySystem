using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;
using RPGInventorySystem.Domain.Models;

namespace RPGInventorySystem.Factories
{
    public class ArmorFactory : IItemFactory
    {
        private readonly int _baseDefense;
        private readonly EquipmentSlot _slot;
        private readonly ItemRarity _rarity;

        public ArmorFactory(int baseDefense, EquipmentSlot slot, ItemRarity rarity = ItemRarity.Common)
        {
            _baseDefense = baseDefense;
            _slot = slot;
            _rarity = rarity;
        }

        public IItem CreateItem(string name, float weight, int value)
        {
            return new Armor(name, weight, _rarity, value, _baseDefense, _slot);
        }
    }
}