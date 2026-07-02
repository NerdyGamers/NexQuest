using Server.Items;

namespace VitaNex.Modules.QuestSystem
{
    public class QuestBoard : Item
    {
        [Constructable]
        public QuestBoard() : base(0x1E5E)
        {
            Name = "Quest Board";
            Movable = false;
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from is PlayerMobile pm)
                QuestLogGump.Open(pm);
        }
    }
}