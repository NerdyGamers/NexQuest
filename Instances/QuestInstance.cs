using System;
using System.Collections.Generic;
using Server;

namespace VitaNex.Modules.QuestSystem
{
    [Serializable]
    public class QuestInstance
    {
        public BaseQuest Template { get; set; }
        public PlayerMobile Owner { get; set; }
        public List<ObjectiveInstance> Objectives { get; set; } = new List<ObjectiveInstance>();
        public bool IsComplete => Objectives.TrueForAll(o => o.IsComplete);
        public DateTime CompletionTime { get; set; }

        public QuestInstance(BaseQuest template, PlayerMobile owner)
        {
            Template = template;
            Owner = owner;
        }

        public void UpdateProgress()
        {
            if (IsComplete)
            {
                Complete();
            }
        }

        public void Complete()
        {
            CompletionTime = DateTime.UtcNow;
            Template.OnComplete(this);
            foreach (var reward in Template.Rewards)
                reward.Grant(Owner);
            PlayerQuestProfile.Get(Owner).CompleteQuest(this);
        }
    }
}