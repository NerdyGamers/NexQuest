using Server.Items;

namespace VitaNex.Modules.QuestSystem
{
    public class MasterpieceCommissionQuest : BaseQuest
    {
        public MasterpieceCommissionQuest()
        {
            Title = "The Master's Commission";
            Description = "Craft a legendary weapon for the guild hall.";
            Cooldown = TimeSpan.FromDays(2);

            Objectives.Add(new CraftingObjective(typeof(ValorousKatana), 100, "Craft a Valorous Katana with +20 DCI"));
            Objectives.Add(new CollectObjective(typeof(AncientRuby), 5, "Gather rare gems"));

            Rewards.Add(new ItemReward(new SpecialTitleDeed("Master Craftsman")));
            Rewards.Add(new GoldReward(5000));
        }
    }
}