using System;
using System.Drawing;
using Classicube;
using ClassiCube.Events;
using ClassiCube.Graphics;

namespace HelperPlugin {
    public sealed class Helper : IPlugin {
        public string ClientVersion => "1.3.6"; // Versión compatible
        public string Name => "Helper";

        public void Init() {
            // Nos suscribimos al evento que dibuja elementos en pantalla
            Events.HudPostRender += OnHudPostRender;
        }

        public void Ready() { }

        public void Reset() { }

        public void OnNewMap() { }

        public void OnNewMapLoaded() { }

        private void OnHudPostRender(object sender, EventArgs e) {
            LocalPlayer p = Game.LocalPlayer;
            
            // 1. Obtener Coordenadas
            // Dividimos por 32 porque ClassiCube usa unidades internas (32 unidades = 1 bloque)
            string posText = string.Format("Pos: {0:F2}, {1:F2}, {2:F2}", 
                p.Pos.X / 32.0, (p.Pos.Y - p.Size.Y) / 32.0, p.Pos.Z / 32.0);

            // 2. Obtener información del bloque en la mano
            ushort blockID = p.Inventory.Selected;
            string blockName = BlockInfo.Name[blockID];
            string blockText = string.Format("Bloque: {0} (ID: {1})", blockName, blockID);

            // Configuración de la fuente y dibujo en pantalla
            DrawText(posText, 5, 5);          // Esquina superior izquierda
            DrawText(blockText, 5, 25);       // Justo debajo de las coordenadas
        }

        private void DrawText(string text, int x, int y) {
            Texture tex;
            // Usamos el sistema de renderizado de texto de ClassiCube
            Game.Drawer2D.MakeTextTexture(out tex, text, Game.Font, false);
            Game.Drawer2D.DrawText(ref tex, x, y);
            // Es importante liberar la textura para no causar fugas de memoria
            Game.Graphics.DeleteTexture(ref tex.ID);
        }

        public void Dispose() {
            // Desvincular el evento al cerrar o desactivar el plugin
            Events.HudPostRender -= OnHudPostRender;
        }
    }
}