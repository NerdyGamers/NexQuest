using Server;
using Server.Items;

namespace VitaNex.Modules.QuestSystem
{
    public class CraftingObjective : IQuestObjective
    {
        public Type ItemType { get; set; }
        public int SkillRequired { get; set; }
        public string Description { get; set; }

        public CraftingObjective(Type itemType, int minSkill, string desc)
        {
            ItemType = itemType;
            SkillRequired = minSkill;
            Description = desc;
        }

        public bool IsComplete => false; // Verified on craft attempt via hooks

        public ObjectiveInstance CreateInstance() => new CraftingInstance(this);
    }

    public class CraftingInstance : ObjectiveInstance
    {
        public CraftingInstance(CraftingObjective obj) { }
        // Hook into crafting events or check backpack on turn-in
    }
}