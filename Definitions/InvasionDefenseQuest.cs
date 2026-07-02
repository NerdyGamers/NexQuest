using Server.Mobiles;

namespace VitaNex.Modules.QuestSystem
{
    public class InvasionDefenseQuest : BaseQuest
    {
        public InvasionDefenseQuest()
        {
            Title = "Hold the Breach";
            Description = "Defend the outpost from the demonic invasion waves!";
            Cooldown = TimeSpan.FromHours(6);

            Objectives.Add(new WaveSurvivalObjective(15, 5, typeof(Daemon), "Survive 5 waves and defeat the elite demon"));
            Rewards.Add(new GoldReward(2000));
            Rewards.Add(new ItemReward(new PowerScroll(SkillName.Tactics, 120)));
        }
    }
}