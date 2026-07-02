namespace VitaNex.Modules.QuestSystem
{
    public class LostArtifactHuntQuest : BaseQuest
    {
        public LostArtifactHuntQuest()
        {
            Title = "The Lost Artifact";
            Description = "Follow the clues to recover the ancient relic.";
            Cooldown = TimeSpan.FromHours(24);

            Objectives.Add(new LocationObjective(new Point3D(1000, 1000, 0), "Search the ruins"));
            Objectives.Add(new ExamineObjective(typeof(AncientTablet), "Examine the tablet for clues"));
            Rewards.Add(new ItemReward(new Artifact()));
        }
    }
}