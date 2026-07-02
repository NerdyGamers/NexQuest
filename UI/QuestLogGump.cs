using VitaNex.SuperGumps;
using Server;

namespace VitaNex.Modules.QuestSystem
{
    public class QuestLogGump : SuperGump
    {
        public static void Open(PlayerMobile pm)
        {
            new QuestLogGump(pm).Send();
        }

        public QuestLogGump(PlayerMobile owner) : base(owner)
        {
        }

        protected override void CompileLayout(SuperGumpLayout layout)
        {
            base.CompileLayout(layout);
            layout.Add("bg", () => AddBackground(50, 50, 500, 400, 0x13BE));
            // Full UI would list quests, buttons to details
            AddHtml(100, 100, 400, 20, "<CENTER>Quest Log</CENTER>", false, false);
        }
    }
}