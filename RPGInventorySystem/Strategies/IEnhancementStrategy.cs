using RPGInventorySystem.Domain.Models;

namespace RPGInventorySystem.Strategies
{
    public interface IEnhancementStrategy
    {
        bool Enhance(Weapon weapon);

        bool Enhance(Armor armor);
    }
}