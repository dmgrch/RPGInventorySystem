using System;
using Xunit;
using RPGInventorySystem.Domain.Models;
using RPGInventorySystem.Domain.Enums;

namespace RPGInventorySystem.Tests
{
    public class ItemTests
    {
        [Fact]
        public void Weapon_Creation_ShouldHaveCorrectProperties()
        {
            var weapon = new Weapon("Меч", 5.0f, ItemRarity.Common, 100, 15, EquipmentSlot.MainHand);

            Assert.Equal("Меч", weapon.Name);
            Assert.Equal(5.0f, weapon.Weight);
            Assert.Equal(ItemRarity.Common, weapon.Rarity);
            Assert.Equal(100, weapon.Value);
            Assert.Equal(15, weapon.Damage);
            Assert.Equal(EquipmentSlot.MainHand, weapon.Slot);
            Assert.Equal(1, weapon.Level);
        }

        [Fact]
        public void Weapon_GetCurrentDamage_ShouldCalculateCorrectly()
        {
            var weapon = new Weapon("Меч", 5.0f, ItemRarity.Common, 100, 10, EquipmentSlot.MainHand);

            var damage = weapon.GetCurrentDamage();

            Assert.Equal(10, damage);
        }

        [Fact]
        public void Armor_Creation_ShouldHaveCorrectProperties()
        {
            var armor = new Armor("Шлем", 3.0f, ItemRarity.Uncommon, 50, 8, EquipmentSlot.Head);

            Assert.Equal("Шлем", armor.Name);
            Assert.Equal(3.0f, armor.Weight);
            Assert.Equal(ItemRarity.Uncommon, armor.Rarity);
            Assert.Equal(50, armor.Value);
            Assert.Equal(8, armor.Defense);
            Assert.Equal(EquipmentSlot.Head, armor.Slot);
            Assert.Equal(1, armor.Level);
        }

        [Fact]
        public void Potion_Use_ShouldReturnCorrectMessage()
        {
            var potion = new Potion("Зелье здоровья", 0.5f, ItemRarity.Common, 25, 50);

            var result = potion.Use();

            Assert.Equal("Использовано Зелье здоровья. Восстановлено 50 HP.", result);
        }

        [Fact]
        public void Weapon_Upgrade_ShouldIncreaseLevelAndDamage()
        {
            var weapon = new Weapon("Меч", 5.0f, ItemRarity.Common, 100, 10, EquipmentSlot.MainHand);
            var initialDamage = weapon.GetCurrentDamage();

            weapon.Upgrade(additionalDamage: 5);

            Assert.Equal(2, weapon.Level);
            Assert.Equal(10 + 5, weapon.Damage);
            Assert.True(weapon.GetCurrentDamage() > initialDamage);
        }

        [Fact]
        public void Armor_Upgrade_ShouldIncreaseLevelAndDefense()
        {
            var armor = new Armor("Шлем", 3.0f, ItemRarity.Common, 50, 5, EquipmentSlot.Head);
            var initialDefense = armor.GetCurrentDefense();

            armor.Upgrade(additionalDefense: 3);

            Assert.Equal(2, armor.Level);
            Assert.Equal(5 + 3, armor.Defense);
            Assert.True(armor.GetCurrentDefense() > initialDefense);
        }
    }
}