using System;
using System.Collections.Generic;
using Server;

namespace VitaNex.Modules.QuestSystem
{
    [Serializable]
    public abstract class BaseQuest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<IQuestObjective> Objectives { get; set; } = new List<IQuestObjective>();
        public List<IQuestReward> Rewards { get; set; } = new List<IQuestReward>();
        public TimeSpan Cooldown { get; set; }
        public List<string> Prerequisites { get; set; } = new List<string>();

        public virtual bool CanAssignTo(PlayerMobile pm) => true;

        public QuestInstance CreateInstance(PlayerMobile pm)
        {
            var instance = new QuestInstance(this, pm);
            foreach (var obj in Objectives)
                instance.Objectives.Add(obj.CreateInstance());
            return instance;
        }

        public virtual void OnComplete(QuestInstance instance) { }
    }
}