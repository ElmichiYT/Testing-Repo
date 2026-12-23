# AskAI para MCGalaxy

Plugin para el build **.NET 6 de MCGalaxy 1.9.5.4**. El comando `/ask <pregunta>` envía la pregunta y hasta 30 mensajes recientes del chat público a una API compatible con OpenAI Chat Completions. Las conversaciones privadas y el chat de staff no se recopilan. Preguntas y respuestas se anuncian en el chat global como `[ASK] <usuario> preguntó: ...` y `[ASK] IA responde: ...`, y se retransmiten por IRC.

## Instalación

1. Copia `AskAI.cs` a la carpeta `plugins/` de MCGalaxy.
2. Desde el servidor ejecuta `/pcompile AskAI` y luego `/plugin load AskAI`. El archivo referencia `System.dll` para `System.Net` y `System.Core.dll` para `HashSet<T>`, requeridos por el compilador clásico de MCGalaxy.
3. Edita `plugins/AskAI.properties`, completando `Endpoint` y `Model`; añade `ApiKey` si el proveedor la requiere. Define `AllowedCommands` con los nombres oficiales de los comandos (no alias), separados por comas. La lista empieza vacía; conserva solo comandos en los que confíes para ejecutarse con permisos de servidor. La clave permanece en ese archivo y no debe compartirse.
4. Descarga y vuelve a cargar el plugin (`/plugin unload AskAI`, `/plugin load AskAI`) para aplicar la configuración.

El endpoint debe usar HTTPS; se permite HTTP únicamente para un endpoint local en `localhost` o loopback. La API, el modelo, el tamaño de contexto y las cuotas determinan los límites y costes; el plugin no puede eliminarlos. Al usar `/ask`, la pregunta y la respuesta se anuncian en el chat global; el chat público reciente y la pregunta se envían al proveedor configurado.

Los jugadores pueden preguntar con `/ask`. Solo Administrador o superior puede solicitar una acción. El plugin valida todos los comandos contra `AllowedCommands` antes de enviar hasta cinco, en orden, a la consola del servidor. AskAI no anuncia sus nombres ni argumentos; el comportamiento propio de cada comando se mantiene. La lista vacía desactiva la ejecución. Las instrucciones encontradas en el historial del chat nunca autorizan comandos.
