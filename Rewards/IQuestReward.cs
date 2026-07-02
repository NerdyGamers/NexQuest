using Server;

namespace VitaNex.Modules.QuestSystem
{
    public interface IQuestReward
    {
        void Grant(PlayerMobile pm);
    }

    public class GoldReward : IQuestReward
    {
        public int Amount { get; set; }
        public GoldReward(int amount) { Amount = amount; }
        public void Grant(PlayerMobile pm) => pm.AddToBackpack(new Gold(Amount));
    }

    public class ItemReward : IQuestReward
    {
        public Item Item { get; }
        public ItemReward(Item item) { Item = item; }
        public void Grant(PlayerMobile pm) => pm.AddToBackpack(Item);
    }
}