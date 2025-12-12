using System;
using Xunit;
using RPGInventorySystem.Domain;
using RPGInventorySystem.Domain.Models;
using RPGInventorySystem.Domain.Enums;

namespace RPGInventorySystem.Tests
{
    public class InventoryTests
    {
        [Fact]
        public void Inventory_AddItem_ShouldAddItemWhenCapacityAllows()
        {
            var inventory = new Inventory(capacity: 10);
            var weapon = new Weapon("Меч", 3.0f, ItemRarity.Common, 100, 10, EquipmentSlot.MainHand);

            var result = inventory.AddItem(weapon);

            Assert.True(result);
            Assert.Contains(weapon, inventory.Items);
        }

        [Fact]
        public void Inventory_AddItem_ShouldNotAddWhenOverweight()
        {
            var inventory = new Inventory(capacity: 5);
            var heavyWeapon = new Weapon("Тяжелый меч", 6.0f, ItemRarity.Common, 100, 10, EquipmentSlot.MainHand);
            
            var result = inventory.AddItem(heavyWeapon);

            Assert.False(result);
            Assert.DoesNotContain(heavyWeapon, inventory.Items);
        }

        [Fact]
        public void Inventory_RemoveItem_ShouldRemoveExistingItem()
        {
            var inventory = new Inventory(capacity: 10);
            var weapon = new Weapon("Меч", 3.0f, ItemRarity.Common, 100, 10, EquipmentSlot.MainHand);
            inventory.AddItem(weapon);

            var result = inventory.RemoveItem(weapon);
            
            Assert.True(result);
            Assert.DoesNotContain(weapon, inventory.Items);
        }

        [Fact]
        public void Inventory_RemoveItem_ShouldReturnFalseForNonExistingItem()
        {
            var inventory = new Inventory(capacity: 10);
            var weapon = new Weapon("Меч", 3.0f, ItemRarity.Common, 100, 10, EquipmentSlot.MainHand);
            
            var result = inventory.RemoveItem(weapon);
            
            Assert.False(result);
        }

        [Fact]
        public void Inventory_CurrentWeight_ShouldCalculateCorrectly()
        {
            var inventory = new Inventory(capacity: 20);
            var weapon1 = new Weapon("Меч", 5.0f, ItemRarity.Common, 100, 10, EquipmentSlot.MainHand);
            var weapon2 = new Weapon("Лук", 3.0f, ItemRarity.Common, 80, 8, EquipmentSlot.TwoHanded);

            inventory.AddItem(weapon1);
            inventory.AddItem(weapon2);

            Assert.Equal(8.0f, inventory.CurrentWeight);
        }
    }
}