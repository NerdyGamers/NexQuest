using System;
using Server;
using Server.Mobiles;

namespace VitaNex.Modules.QuestSystem
{
    public class WaveSurvivalObjective : IQuestObjective
    {
        public int DurationMinutes { get; set; }
        public int Waves { get; set; }
        public Type EliteMobType { get; set; }
        public string Description { get; set; }

        public WaveSurvivalObjective(int minutes, int waves, Type eliteType, string desc)
        {
            DurationMinutes = minutes;
            Waves = waves;
            EliteMobType = eliteType;
            Description = desc;
        }

        public bool IsComplete => false; // Tracked in instance

        public ObjectiveInstance CreateInstance() => new WaveSurvivalInstance(this);
    }

    public class WaveSurvivalInstance : ObjectiveInstance
    {
        private readonly WaveSurvivalObjective _Objective;
        private Timer _Timer;
        private int _CurrentWave;

        public WaveSurvivalInstance(WaveSurvivalObjective obj)
        {
            _Objective = obj;
        }

        public void StartDefense(PlayerMobile pm, Region region)
        {
            // Spawn initial wave logic here
            _Timer = Timer.DelayCall(TimeSpan.FromMinutes(_Objective.DurationMinutes), () => MarkComplete(pm));
        }

        private void MarkComplete(PlayerMobile pm)
        {
            IsComplete = true;
            // Notify quest instance
        }
    }
}