using Server;

namespace VitaNex.Modules.QuestSystem
{
    public interface IQuestObjective
    {
        string Description { get; }
        bool IsComplete { get; }
        ObjectiveInstance CreateInstance();
    }

    public abstract class ObjectiveInstance
    {
        public bool IsComplete { get; protected set; }
        public virtual void OnEvent(object context) { }
    }

    // Placeholder for concrete - full Kill/Collect would hook EventSink
    public class KillObjective : IQuestObjective
    {
        public Type MobType { get; }
        public int Amount { get; }
        public string Description { get; }
        public KillObjective(Type type, int amount, string desc)
        {
            MobType = type; Amount = amount; Description = desc;
        }
        public bool IsComplete => false; // tracked in instance
        public ObjectiveInstance CreateInstance() => new ObjectiveInstance(); // stub for demo
    }

    public class CollectObjective : IQuestObjective
    {
        public Type ItemType { get; }
        public int Amount { get; }
        public string Description { get; }
        public CollectObjective(Type type, int amount, string desc)
        {
            ItemType = type; Amount = amount; Description = desc;
        }
        public bool IsComplete => false;
        public ObjectiveInstance CreateInstance() => new ObjectiveInstance();
    }
}