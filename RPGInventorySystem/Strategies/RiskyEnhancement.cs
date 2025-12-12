using RPGInventorySystem.Domain.Models;

namespace RPGInventorySystem.Strategies
{
    public class RiskyEnhancement : IEnhancementStrategy
    {
        private readonly Random _random = new Random();

        public bool Enhance(Weapon weapon)
        {
            if (_random.Next(100) < 70)
            {
                weapon.Upgrade(additionalDamage: 4);
                return true;
            }

            Console.WriteLine($"Не удалось улучшить {weapon.Name}");
            return false;
        }

        public bool Enhance(Armor armor)
        {
            if (_random.Next(100) < 70)
            {
                armor.Upgrade(additionalDefense: 2);
                return true;
            }

            Console.WriteLine($"Не удалось улучшить {armor.Name}");
            return false;
        }
    }
}