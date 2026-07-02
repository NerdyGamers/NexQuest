using Server.Mobiles;

namespace VitaNex.Modules.QuestSystem
{
    public class QuestGiver : BaseCreature
    {
        [Constructable]
        public QuestGiver() : base(AIType.AI_Vendor, FightMode.None, 10, 1, 0.2, 0.4)
        {
            Name = "Quest Master";
            Body = 400;
        }

        public override bool OnDragDrop(Mobile from, Item dropped)
        {
            // Handle quest turn-ins
            return base.OnDragDrop(from, dropped);
        }
    }
}