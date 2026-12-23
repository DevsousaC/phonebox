# Focus mode on the panel (Windows 11)

A key that turns on **Do not disturb** in Windows for 25, 50 or 90 minutes, or until you stop it, with a countdown on the
panel. [WhatsApp notices](../whatsapp-notice/README.md) and Teams notices stay off the panel meanwhile. At the end, Do not
disturb goes back to how it was.

1. Build it: `powershell -ExecutionPolicy Bypass -File build.ps1`
2. In **Settings › Shortcuts** add two shortcuts with the full path of `FocusMode.exe` as the command: id `focus-start`
   with `{value}` as the arguments and a number from 0 to 600 (step 1), and id `focus-stop` with `stop`.
3. Add a page with a **Custom HTML** widget with the content of `widget.html`, and a key that opens it.

## Limits

- Windows keeps its own focus API for approved apps, so this presses the button in the notification center, which shows
  for a moment. With the screen locked, only the panel's notices are quieted.
- A Teams call still rings on the panel, and your Teams status does not change.
- If the program is ended by force, Do not disturb stays as it is: turn it off in Windows.

## Em português

O botão Modo foco silencia os avisos do Windows, do WhatsApp e do Teams pelo tempo que você escolher.
