using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Interfaces;

namespace RPGInventorySystem.Builders
{
    public interface IItemBuilder
    {
        IItemBuilder SetName(string name);
        IItemBuilder SetWeight(float weight);
        IItemBuilder SetRarity(ItemRarity rarity);
        IItemBuilder SetValue(int value);
        IItem Build();
    }
}