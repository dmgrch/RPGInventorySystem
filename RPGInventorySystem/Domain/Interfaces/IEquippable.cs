using RPGInventorySystem.Domain.Enums;

namespace RPGInventorySystem.Domain.Interfaces
{
    public interface IEquippable
    {
        EquipmentSlot Slot { get; }
        void Equip();
    }
}