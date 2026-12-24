using System;
using System.Collections.Generic;
using MCGalaxy;
using MCGalaxy.Events.PlayerEvents;

namespace MCGalaxy {
    public class WordBlocker : Plugin {
        public override string name { get { return "WordBlocker"; } }
        public override string creator { get { return "Pizzaclap43"; } }
        public override string MCGalaxy_Version { get { return "1.9.5.3"; } } 

        private readonly List<string> blockedWords = new List<string> {
            "insulto1", "insulto2", "palabrota", "mala_palabra"
        };

        public override void Load(bool startup) {
            OnPlayerChatEvent.Register(HandleChat, Priority.High);
        }

        public override void Unload(bool shutdown) {
            OnPlayerChatEvent.Unregister(HandleChat);
        }

        void HandleChat(Player p, string message, ref string evtMsg) {
            if (p.group.Permission >= Permission.Operator) return;
            if (evtMsg == null) return;

            string lowerMsg = message.ToLower();

            foreach (string word in blockedWords) {
                if (lowerMsg.Contains(word.ToLower())) {
                    p.Message("&W[Filtro] &cNo puedes usar ese lenguaje aquí.");
                    evtMsg = null; // Cancela el mensaje
                    return;
                }
            }
        }
    }
}