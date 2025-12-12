using Xunit;
using RPGInventorySystem.Builders;
using RPGInventorySystem.Domain.Enums;
using RPGInventorySystem.Domain.Models;

namespace RPGInventorySystem.Tests
{
    public class BuilderTests
    {
        [Fact]
        public void WeaponBuilder_ShouldBuildWeaponWithCustomProperties()
        {
            var builder = new WeaponBuilder();
            
            builder.SetName("Лук охотника");
            builder.SetWeight(4.5f);
            builder.SetRarity(ItemRarity.Rare);
            builder.SetValue(300);
            builder.SetDamage(12);
            builder.SetSlot(EquipmentSlot.TwoHanded);
            
            var weapon = (Weapon)builder.Build();
            
            Assert.Equal("Лук охотника", weapon.Name);
            Assert.Equal(4.5f, weapon.Weight);
            Assert.Equal(ItemRarity.Rare, weapon.Rarity);
            Assert.Equal(300, weapon.Value);
            Assert.Equal(12, weapon.Damage);
            Assert.Equal(EquipmentSlot.TwoHanded, weapon.Slot);
        }

        [Fact]
        public void ArmorBuilder_ShouldBuildArmorWithCustomProperties()
        {
            var builder = new ArmorBuilder();
            
            builder.SetName("Шлем стражника");
            builder.SetWeight(5.0f);
            builder.SetRarity(ItemRarity.Uncommon);
            builder.SetValue(120);
            builder.SetDefense(8);
            builder.SetSlot(EquipmentSlot.Head);
            
            var armor = (Armor)builder.Build();
            
            Assert.Equal("Шлем стражника", armor.Name);
            Assert.Equal(5.0f, armor.Weight);
            Assert.Equal(ItemRarity.Uncommon, armor.Rarity);
            Assert.Equal(120, armor.Value);
            Assert.Equal(8, armor.Defense);
            Assert.Equal(EquipmentSlot.Head, armor.Slot);
        }

        [Fact]
        public void Builder_ShouldUseDefaultValuesWhenNotSet()
        {
            var builder = new WeaponBuilder();
            
            var weapon = (Weapon)builder.Build();
            
            Assert.Equal("Неизвестное оружие", weapon.Name);
            Assert.Equal(5.0f, weapon.Weight);
            Assert.Equal(ItemRarity.Common, weapon.Rarity);
            Assert.Equal(10, weapon.Value);
            Assert.Equal(10, weapon.Damage);
            Assert.Equal(EquipmentSlot.MainHand, weapon.Slot);
        }

        [Fact]
        public void Builder_ShouldImplementFluentInterface()
        {
            var builder = new WeaponBuilder();
            
            var returnedBuilder = builder.SetName("Тестовый меч");
            Assert.Same(builder, returnedBuilder);
            
            returnedBuilder = builder.SetWeight(3.0f);
            Assert.Same(builder, returnedBuilder);
            
            returnedBuilder = builder.SetRarity(ItemRarity.Rare);
            Assert.Same(builder, returnedBuilder);
            
            returnedBuilder = builder.SetValue(200);
            Assert.Same(builder, returnedBuilder);
        }
    }
}