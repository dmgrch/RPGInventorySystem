using RPGInventorySystem.Domain.Enums;

namespace RPGInventorySystem.Domain.Models
{
    public class QuestItem : Item
    {
        public override ItemType Type => ItemType.QuestItem;
        public string QuestId { get; private set; }

        public QuestItem(string name, float weight, ItemRarity rarity, int value, string questId)
            : base(name, weight, rarity, value)
        {
            QuestId = questId;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + $", Квест: {QuestId}";
        }
    }
}