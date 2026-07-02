using System.Collections.Generic;
using Server;
using VitaNex;

namespace VitaNex.Modules.QuestSystem
{
    public static class QuestPersistence
    {
        private static readonly string _FilePath = "Saves/QuestSystem.bin";

        public static void Initialize()
        {
            GenericPersistence.Register("QuestSystem", Serialize, Deserialize);
        }

        private static void Serialize(GenericWriter writer)
        {
            writer.Write(0); // version
            PlayerQuestProfile.SerializeAll(writer);
            QuestRegistry.Serialize(writer);
        }

        private static void Deserialize(GenericReader reader)
        {
            int version = reader.ReadInt();
            PlayerQuestProfile.DeserializeAll(reader);
            QuestRegistry.Deserialize(reader);
        }
    }
}