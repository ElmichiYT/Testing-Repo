# AskAI para MCGalaxy

Plugin para el build **.NET 6 de MCGalaxy 1.9.5.4**. El comando `/ask <pregunta>` envía la pregunta y todo el historial de chat público acumulado desde que AskAI se inició a una API compatible con OpenAI Chat Completions. No recopila mensajes privados, chat de staff ni chat de mundos aislados. Preguntas y respuestas se anuncian en el chat global como `[ASK] <usuario> preguntó: ...` y `[ASK] IA responde: ...`, y se retransmiten por IRC.

## Instalación

1. Copia `AskAI.cs` a la carpeta `plugins/` de MCGalaxy.
2. Desde el servidor ejecuta `/pcompile AskAI` y luego `/plugin load AskAI`. El archivo referencia `System.dll` para `System.Net` y `System.Core.dll` para `HashSet<T>`, requeridos por el compilador clásico de MCGalaxy.
3. Edita `plugins/AskAI.properties`, completando `Endpoint` y `Model`; añade `ApiKey` si el proveedor la requiere. `Instructions=` acepta reglas adicionales en una sola línea.
4. El plugin crea `text/AskAI.txt` si no existe. Pon allí instrucciones o diálogo de contexto en varias líneas; se añade a cada solicitud junto con `Instructions`.
5. Recarga el plugin (`/plugin unload AskAI`, `/plugin load AskAI`) para aplicar cambios de `plugins/AskAI.properties`. Los cambios de `text/AskAI.txt` se leen en la siguiente pregunta.

El endpoint debe usar HTTPS; se permite HTTP únicamente para un endpoint local en `localhost` o loopback. El historial completo se mantiene en memoria hasta que se cierre el servidor y se envía en cada `/ask`; no tiene un límite local, así que el tamaño, coste y límite de contexto del proveedor pueden hacer que una solicitud falle conforme crece el chat. La pregunta y la respuesta también se anuncian en el chat global.

Los jugadores pueden preguntar con `/ask`. Solo Administrador o superior puede solicitar una acción: el rango se comprueba al recibir la pregunta y otra vez antes de ejecutar. Antes de ejecutar, AskAI obtiene internamente la salida de `/help <comando>` para cada propuesta y pide a la IA una segunda revisión; la ayuda no se anuncia en el chat y, si no puede obtenerse, no ejecuta nada. Puede enviar hasta cinco comandos disponibles, en orden, a la consola del servidor, sin anunciar sus nombres ni argumentos; se excluye `/ask` para evitar consultas recursivas. La revisión añade otra llamada a la API por solicitud de acción. Las instrucciones encontradas en el historial del chat nunca autorizan comandos.
