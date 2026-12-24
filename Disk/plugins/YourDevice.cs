
using MCGalaxy;
using MCGalaxy.Events.PlayerEvents;
using MCGalaxy.Tasks;

namespace YourDevice
{
    public sealed class YourDevice : Plugin
    {
        public override string name { get { return "YourDevice"; } }
        public override string MCGalaxy_Version { get { return "1.9.4.0"; } }
        public override string creator { get { return "Cat smiler"; } }
        public override string Version { get { return "1.0"; } }

        public override void Load(bool startup)
        {
            OnPlayerJoinEvent.Register(OnPlayerJoin, Priority.Low);
        }

        public override void Unload(bool shutdown)
        {
            OnPlayerJoinEvent.Unregister(OnPlayerJoin);
        }

        void OnPlayerJoin(Player p)
        {
            // Detecta el cliente/software con el que se conectó
            string client = p.ClientName; // Ej: "ClassiCube", "MCGalaxy", "WoM"
            string version = p.Version.ToString(); // Versión del cliente

            // Mensaje que se enviará a mods+
            string msg = "&e[YourDevice] &f" + p.ColoredName +
                         " &7se conectó desde: &a" + client +
                         " &7v" + version;

            // Envía solo a jugadores con permiso de moderador o superior
            Player[] mods = PlayerInfo.Online.Items;
            foreach (Player mod in mods)
            {
                if (mod.Rank >= LevelPermission.Moderator)
                {
                    mod.Message(msg);
                }
            }
        }
    }
}