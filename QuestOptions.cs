using VitaNex;

namespace VitaNex.Modules.QuestSystem
{
    public sealed class QuestOptions : ModuleOptions
    {
        [CommandProperty(AccessLevel.Administrator)]
        public bool EnableGeneratedQuests { get; set; } = true;

        [CommandProperty(AccessLevel.Administrator)]
        public TimeSpan DefaultCooldown { get; set; } = TimeSpan.FromHours(24);

        public QuestOptions() : base("QuestSystem") { }
    }
}