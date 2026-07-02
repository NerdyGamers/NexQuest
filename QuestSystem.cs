using System;
using Server;
using VitaNex;

namespace VitaNex.Modules.QuestSystem
{
    public sealed class QuestSystem : Module<QuestSystem, QuestOptions>
    {
        public static QuestSystem Instance { get; private set; }

        public QuestSystem() : base("QuestSystem", "VitaNex", "1.0.0")
        {
            Instance = this;
        }

        protected override void OnInit()
        {
            base.OnInit();
            QuestRegistry.Initialize();
            QuestPersistence.Initialize();
        }

        protected override void OnEnabled()
        {
            base.OnEnabled();
            EventSink.Login += OnLogin;
            CommandSystem.Register("QuestLog", AccessLevel.Player, QuestCommands.QuestLog_OnCommand);
            CommandSystem.Register("QuestAdmin", AccessLevel.GameMaster, QuestCommands.QuestAdmin_OnCommand);
        }

        protected override void OnDisabled()
        {
            EventSink.Login -= OnLogin;
            base.OnDisabled();
        }

        private void OnLogin(LoginEventArgs e)
        {
            if (e.Mobile is PlayerMobile pm)
            {
                var profile = PlayerQuestProfile.Get(pm);
                profile?.ValidateActiveQuests();
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
            QuestRegistry.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            QuestRegistry.Deserialize(reader);
        }
    }
}