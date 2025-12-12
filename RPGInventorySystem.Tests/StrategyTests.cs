using Xunit;
using RPGInventorySystem.Strategies;
using RPGInventorySystem.Domain.Models;
using RPGInventorySystem.Domain.Enums;

namespace RPGInventorySystem.Tests
{
    public class StrategyTests
    {
        [Fact]
        public void SafeEnhancement_ShouldAlwaysSucceed()
        {
            var weapon = new Weapon("Меч", 5.0f, ItemRarity.Common, 100, 10, EquipmentSlot.MainHand);
            var strategy = new SafeEnhancement();

            var result = strategy.Enhance(weapon);

            Assert.True(result);
            Assert.Equal(2, weapon.Level);
            Assert.Equal(12, weapon.Damage);
        }

        [Fact]
        public void RiskyEnhancement_ShouldHaveChanceToFail()
        {
            var weapon = new Weapon("Меч", 5.0f, ItemRarity.Common, 100, 10, EquipmentSlot.MainHand);
            var strategy = new RiskyEnhancement();

            var result = strategy.Enhance(weapon);

            if (result)
            {
                Assert.Equal(2, weapon.Level);
                Assert.Equal(14, weapon.Damage);
            }
            else
            {
                Assert.Equal(1, weapon.Level);
                Assert.Equal(10, weapon.Damage);
            }
        }

        [Fact]
        public void SafeEnhancement_ShouldIncreaseArmorDefense()
        {
            var armor = new Armor("Шлем", 3.0f, ItemRarity.Common, 50, 5, EquipmentSlot.Head);
            var strategy = new SafeEnhancement();
            
            var result = strategy.Enhance(armor);

            Assert.True(result);
            Assert.Equal(2, armor.Level);
            Assert.Equal(6, armor.Defense);
        }
    }
}