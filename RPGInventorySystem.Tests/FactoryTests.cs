using Xunit;
using RPGInventorySystem.Factories;
using RPGInventorySystem.Domain.Enums;

namespace RPGInventorySystem.Tests
{
    public class FactoryTests
    {
        [Fact]
        public void WeaponFactory_CreateItem_ShouldCreateWeaponWithCorrectProperties()
        {
            var factory = new WeaponFactory(15, EquipmentSlot.MainHand, ItemRarity.Uncommon);
            
            var weapon = factory.CreateItem("Стальной меч", 8.5f, 150);

            Assert.NotNull(weapon);
            Assert.Equal("Стальной меч", weapon.Name);
            Assert.Equal(8.5f, weapon.Weight);
            Assert.Equal(150, weapon.Value);
            Assert.Equal(ItemRarity.Uncommon, weapon.Rarity);
        }

        [Fact]
        public void ArmorFactory_CreateItem_ShouldCreateArmorWithCorrectProperties()
        {
            var factory = new ArmorFactory(10, EquipmentSlot.Chest, ItemRarity.Common);

            var armor = factory.CreateItem("Кожаный нагрудник", 12.0f, 80);

            Assert.NotNull(armor);
            Assert.Equal("Кожаный нагрудник", armor.Name);
            Assert.Equal(12.0f, armor.Weight);
            Assert.Equal(80, armor.Value);
            Assert.Equal(ItemRarity.Common, armor.Rarity);
        }

        [Fact]
        public void PotionFactory_CreateItem_ShouldCreatePotionWithCorrectProperties()
        {
            var factory = new PotionFactory(50, ItemRarity.Common);
            
            var potion = factory.CreateItem("Зелье здоровья", 1.0f, 25);
            
            Assert.NotNull(potion);
            Assert.Equal("Зелье здоровья", potion.Name);
            Assert.Equal(1.0f, potion.Weight);
            Assert.Equal(25, potion.Value);
            Assert.Equal(ItemRarity.Common, potion.Rarity);
        }
    }
}