# WhatsApp notices on the panel (Windows)

When a message arrives in WhatsApp for Windows, the panel shows **who** sent it, the person or the group. The message
itself is never read, sent or saved.

1. Build it: `powershell -ExecutionPolicy Bypass -File build.ps1`
2. Start it now and with Windows: `powershell -ExecutionPolicy Bypass -File start-with-windows.ps1`
3. `WhatsAppNotice.exe stop` ends it.

## Limits

- WhatsApp has to be open on the PC, with its Windows notifications on, and Windows has to allow reading notifications.
  `status.txt`, next to the program, says when it does not.
- Tested with a made-up notification, not yet confirmed with a real WhatsApp message.
- It uses PhoneBox on its usual port, 8765.

## Em português

O painel mostra o nome de quem mandou mensagem no WhatsApp, sem o texto. Ainda falta confirmar com uma mensagem de verdade.
