using Server.Items;
using Server.Mobiles;

namespace VitaNex.Modules.QuestSystem
{
    public class ExampleKillAndCollectQuest : BaseQuest
    {
        public ExampleKillAndCollectQuest()
        {
            Title = "Goblin Menace";
            Description = "Clear goblins and collect their ears.";
            Cooldown = TimeSpan.FromHours(12);

            Objectives.Add(new KillObjective(typeof(Goblin), 5, "Kill Goblins"));
            Objectives.Add(new CollectObjective(typeof(GoblinEar), 5, "Collect Goblin Ears"));

            Rewards.Add(new GoldReward(500));
            Rewards.Add(new ItemReward(new Bandage(20)));
        }
    }
}