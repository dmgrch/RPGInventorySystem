using RPGInventorySystem.Domain.Interfaces;

namespace RPGInventorySystem.Factories
{
    public interface IItemFactory
    {
        IItem CreateItem(string name, float weight, int value);
    }
}