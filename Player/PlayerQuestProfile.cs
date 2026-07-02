using System;
using System.Collections.Generic;
using Server;
using VitaNex;

namespace VitaNex.Modules.QuestSystem
{
    public class PlayerQuestProfile : PropertyObject
    {
        private static readonly Dictionary<PlayerMobile, PlayerQuestProfile> _Profiles = new Dictionary<PlayerMobile, PlayerQuestProfile>();

        public PlayerMobile Owner { get; private set; }
        public List<QuestInstance> ActiveQuests { get; set; } = new List<QuestInstance>();
        public List<string> CompletedQuests { get; set; } = new List<string>();
        public Dictionary<string, DateTime> Cooldowns { get; set; } = new Dictionary<string, DateTime>();

        public static PlayerQuestProfile Get(PlayerMobile pm)
        {
            if (pm == null) return null;
            if (!_Profiles.TryGetValue(pm, out var profile))
            {
                profile = new PlayerQuestProfile(pm);
                _Profiles[pm] = profile;
            }
            return profile;
        }

        public PlayerQuestProfile(PlayerMobile owner)
        {
            Owner = owner;
        }

        public void AssignQuest(BaseQuest quest)
        {
            if (Cooldowns.ContainsKey(quest.Title) && DateTime.UtcNow < Cooldowns[quest.Title]) return;
            var instance = quest.CreateInstance(Owner);
            ActiveQuests.Add(instance);
        }

        public void CompleteQuest(QuestInstance instance)
        {
            ActiveQuests.Remove(instance);
            CompletedQuests.Add(instance.Template.Title);
            Cooldowns[instance.Template.Title] = DateTime.UtcNow + instance.Template.Cooldown;
        }

        public void ValidateActiveQuests()
        {
            ActiveQuests.RemoveAll(q => q.IsComplete);
        }

        public static void SerializeAll(GenericWriter writer)
        {
            writer.Write(_Profiles.Count);
            foreach (var kvp in _Profiles)
            {
                writer.Write(kvp.Key);
                kvp.Value.Serialize(writer);
            }
        }

        public static void DeserializeAll(GenericReader reader)
        {
            int count = reader.ReadInt();
            for (int i = 0; i < count; i++)
            {
                var pm = reader.ReadMobile() as PlayerMobile;
                if (pm != null)
                {
                    var profile = new PlayerQuestProfile(pm);
                    profile.Deserialize(reader);
                    _Profiles[pm] = profile;
                }
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int v = reader.ReadInt();
        }
    }
}