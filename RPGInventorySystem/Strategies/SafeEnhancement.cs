using RPGInventorySystem.Domain.Models;

namespace RPGInventorySystem.Strategies
{
    public class SafeEnhancement : IEnhancementStrategy
    {
        public bool Enhance(Weapon weapon)
        {
            weapon.Upgrade(additionalDamage: 2);
            return true;
        }

        public bool Enhance(Armor armor)
        {
            armor.Upgrade(additionalDefense: 1);
            return true;
        }
    }
}