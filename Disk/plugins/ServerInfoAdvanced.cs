//reference System.dll
using System;
using System.Diagnostics;
using MCGalaxy;

namespace MCGalaxy {
    public class ServerInfoAdvanced : Plugin {
        // Información básica del plugin
        public override string name { get { return "ServerInfoAdvanced"; } }
        public override string MCGalaxy_Version { get { return "1.9.4.0"; } } 
        public override string creator { get { return "Adib"; } }

        public override void Load(bool startup) {
            Command.Register(new CmdServerInfo());
        }

        public override void Unload(bool shutdown) {
            Command.Unregister(Command.Find("ServerInfo"));
        }
    }

    public class CmdServerInfo : Command2 {
        public override string name { get { return "ServerInfo"; } }
        public override string shortcut { get { return "sinfo"; } }
        public override string type { get { return "Information"; } }
        public override LevelPermission defaultRank { get { return LevelPermission.Guest; } }

        public override void Use(Player p, string message) {
            // Calcular el tiempo que lleva el servidor encendido
            TimeSpan uptime = DateTime.UtcNow - Server.StartTime;
            string uptimeStr = string.Format("{0}d {1}h {2}m", uptime.Days, uptime.Hours, uptime.Minutes);
            
            // Sacar el consumo de RAM del proceso actual (en MB)
            Process proc = Process.GetCurrentProcess();
            long ramUsageMb = proc.PrivateMemorySize64 / (1024 * 1024);

            // Imprimir la información en el chat
            p.Message("&8[&ePizzaInfo&8] &fEstadísticas del sistema:");
            p.Message("&b▶ Nombre: &f" + Server.Config.Name);
            p.Message("&b▶ Jugadores activos: &a" + PlayerInfo.Online.Count + "&f/&a" + Server.Config.MaxPlayers);
            p.Message("&b▶ Mapas cargados: &f" + LevelInfo.Loaded.Count);
            p.Message("&b▶ Tiempo en línea: &f" + uptimeStr);
            p.Message("&b▶ Consumo de RAM: &c" + ramUsageMb + " MB");
            p.Message("&b▶ Versión de MCGalaxy: &f" + Server.Version);
        }

        public override void Help(Player p) {
            p.Message("&T/ServerInfo &H- Muestra la información técnica y el estado actual del servidor.");
            p.Message("&HAtajos: &T/sinfo");
        }
    }
}