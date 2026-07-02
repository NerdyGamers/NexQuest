using VitaNex;

namespace VitaNex.Modules.QuestSystem
{
    [CoreModule("QuestSystem", "VitaNex", "1.0.0", "Quest framework for ServUO")]
    public static class QuestSystem_Init
    {
        public static void Configure()
        {
            QuestSystem.Instance?.SetEnabled(true);
        }
    }
}