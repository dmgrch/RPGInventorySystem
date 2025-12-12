using RPGInventorySystem.Domain.Enums;

namespace RPGInventorySystem.Domain.Interfaces
{
    public interface IItem
    {
        string Name { get; }
        float Weight { get; }
        ItemType Type { get; }
        ItemRarity Rarity { get; }
        int Value { get; }

        string GetDescription();
    }
}