using Server.Commands;
using Server;

namespace VitaNex.Modules.QuestSystem
{
    public static class QuestCommands
    {
        public static void QuestLog_OnCommand(CommandEventArgs e)
        {
            if (e.Mobile is PlayerMobile pm)
                QuestLogGump.Open(pm);
        }

        public static void QuestAdmin_OnCommand(CommandEventArgs e)
        {
            e.Mobile.SendMessage("NexQuest Admin: Use gumps or [add QuestBoard / QuestGiver");
            // Extend with full SuperGump editor
        }
    }
}