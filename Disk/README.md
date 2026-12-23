# AskAI para MCGalaxy

Plugin para el build **.NET 6 de MCGalaxy 1.9.5.4**. El comando `/ask <pregunta>` envía la pregunta y hasta 30 mensajes recientes del chat público a una API compatible con OpenAI Chat Completions. Las conversaciones privadas y el chat de staff no se recopilan. Las respuestas se anuncian como `[ASK]: ...` en el chat global y se retransmiten por IRC.

## Instalación

1. Copia `AskAI.cs` a la carpeta `plugins/` de MCGalaxy.
2. Desde el servidor ejecuta `/pcompile AskAI` y luego `/plugin load AskAI`. Si tu compilación no incluye `/pcompile`, compila el archivo contra el ensamblado de MCGalaxy y los ensamblados de referencia de .NET 6 indicados al principio de `AskAI.cs`.
3. Edita `plugins/AskAI.properties`, completando `Endpoint` y `Model`; añade `ApiKey` si el proveedor la requiere. La clave permanece en ese archivo y no debe compartirse.
4. Descarga y vuelve a cargar el plugin (`/plugin unload AskAI`, `/plugin load AskAI`) para aplicar la configuración.

El endpoint debe usar HTTPS; se permite HTTP únicamente para un endpoint local en `localhost` o loopback. La API, el modelo, el tamaño de contexto y las cuotas determinan los límites y costes; el plugin no puede eliminarlos. El chat público y las preguntas se envían al proveedor configurado cuando se usa `/ask`.

Los jugadores pueden preguntar con `/ask`. Solo Administrador o superior puede solicitar una acción: el plugin ejecuta como máximo un comando, siempre usando el jugador que lo pidió y el flujo de permisos nativo de MCGalaxy. Las instrucciones encontradas en el historial del chat nunca autorizan comandos.
