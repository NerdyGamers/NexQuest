using System.Collections.Generic;
using Server;

namespace VitaNex.Modules.QuestSystem
{
    public static class QuestRegistry
    {
        public static Dictionary<string, BaseQuest> Quests { get; } = new Dictionary<string, BaseQuest>();

        public static void Register(BaseQuest quest)
        {
            Quests[quest.Title] = quest;
        }

        public static void Initialize()
        {
            Register(new ExampleKillAndCollectQuest());
        }

        public static void Serialize(GenericWriter writer)
        {
            writer.Write(Quests.Count);
            foreach (var kvp in Quests)
            {
                writer.Write(kvp.Key);
            }
        }

        public static void Deserialize(GenericReader reader)
        {
            int count = reader.ReadInt();
        }
    }
}