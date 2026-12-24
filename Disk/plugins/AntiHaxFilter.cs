using System;
using MCGalaxy;
using MCGalaxy.Events.PlayerEvents;

namespace MCGalaxy {
    public class AntiHaxFilter : Plugin {
        public override string name { get { return "AntiHaxFilter"; } }
        public override string creator { get { return "AndresDMC"; } }
        public override string MCGalaxy_Version { get { return "1.9.5.3"; } }

        public override void Load(bool startup) {
            OnPlayerConnectEvent.Register(HandleConnect, Priority.High);
        }

        public override void Unload(bool shutdown) {
            OnPlayerConnectEvent.Unregister(HandleConnect);
        }

        void HandleConnect(Player p) {
            string software = p.Session.ClientName().ToLower();

            if (software.Contains("+hax")) {
                p.Leave("Clientes con Hacks no permitidos!", false);
                Logger.Log(LogType.Warning, "AntiHax: Se bloqueo a {0} (Software: {1})", p.name, software);
                return;
            }
            
            if (software.Contains("cef")) {
                p.Leave("El uso de CEF no esta permitido aqui!", false);
                Logger.Log(LogType.Warning, "AntiHax: {0} bloqueado por CEF ({1})", p.name, software);
            }
        }
    }
}