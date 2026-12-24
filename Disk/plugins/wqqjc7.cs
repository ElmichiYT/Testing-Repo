using System;
using MCGalaxy;
using MCGalaxy.Tasks;

// Un pedido que tardó días en llegarle a un usuario que en el juego ClassiCube
// se conoce como jose_120
// Lo siento :'v
namespace MCGalaxy
{
    public class CoordsPlus : Plugin
    {
        public override string creator { get { return "ElmichiYT"; } }
        public override string MCGalaxy_Version { get { return "1.9.3.8"; } }
        public override string name { get { return "BuilderTool"; } }

        static SchedulerTask task;

        public override void Load(bool startup)
        {
            // 1s de update
            task = Server.MainScheduler.QueueRepeat(UpdateHUD, null, TimeSpan.FromSeconds(1));
        }

        void UpdateHUD(SchedulerTask task)
        {
            Player[] players = PlayerInfo.Online.Items;
            foreach (Player p in players)
            {
                if (!p.Supports(CpeExt.MessageTypes)) continue;
                if (p.level == null) continue;

                int x = p.Pos.X / 32;
                int y = p.Pos.Y / 32;
                int z = p.Pos.Z / 32;

                int yaw = Orientation.PackedToDegrees(p.Rot.RotY);
                string dir = GetDirection(yaw);

                // Esto lee bloques en la mano
                ushort held = p.GetHeldBlock();
                string blockName = Block.GetName(p, held);

                // Línea superior
                p.SendCpeMessage(
                    CpeMessageType.Status1,
                    "&e(X:" + x + " Y:" + y + " Z:" + z + ") &c[" + dir + "]"
                );

                // Línea inferior
                p.SendCpeMessage(
                    CpeMessageType.Status2,
                    "&eBlock: &f" + blockName + " &eID: &f" + held
                );
            }
        }

        string GetDirection(int yaw)
        {
            if (yaw >= 337 || yaw < 22) return "N";
            if (yaw < 67) return "NE";
            if (yaw < 112) return "E";
            if (yaw < 157) return "SE";
            if (yaw < 202) return "S";
            if (yaw < 247) return "SW";
            if (yaw < 292) return "W";
            return "NW";
        }

        public override void Unload(bool shutdown)
        {
            Server.MainScheduler.Cancel(task);
        }
    }
}
