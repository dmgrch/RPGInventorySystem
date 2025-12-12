using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;
using RPGInventorySystem.Domain.Models;

namespace RPGInventorySystem.Factories
{
    public class PotionFactory : IItemFactory
    {
        private readonly int _healAmount;
        private readonly ItemRarity _rarity;

        public PotionFactory(int healAmount, ItemRarity rarity = ItemRarity.Common)
        {
            _healAmount = healAmount;
            _rarity = rarity;
        }

        public IItem CreateItem(string name, float weight, int value)
        {
            return new Potion(name, weight, _rarity, value, _healAmount);
        }
    }
}