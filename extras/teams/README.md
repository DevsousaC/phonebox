# Microsoft Teams on the panel (Windows)

A page with your next events, the Teams notices and, when somebody calls, **Accept** and **Decline** keys. The panel
goes to the page by itself when a call rings.

1. Build it: `powershell -ExecutionPolicy Bypass -File build.ps1`
2. In **Settings › Shortcuts** add two shortcuts with the full path of `TeamsPanel.exe` as the command: id `teams-accept`
   with the argument `accept`, and id `teams-decline` with `decline`.
3. Add a page with the id `teams`, a **Custom HTML** widget with the content of `widget.html` and an **Agenda** widget.
4. For the events, add the ICS link of your Outlook calendar in **Settings › General**. The link works like a password.
5. Run `TeamsPanel.exe` with no arguments; `TeamsPanel.exe stop` ends it. To start it with Windows, put a shortcut to it
   in the folder that opens with `shell:startup`.

## Limits

- **Not confirmed with a real Teams call yet**, only with a test window: the names of the buttons in Portuguese and
  English are a guess. While a call rings, `TeamsPanel.exe look` writes the real names to `last-run.txt`, and the lists to
  fix are at the top of `TeamsPanel.cs`.
- Notices need the Windows style in the Teams notification settings, and Windows has to allow reading notifications.
- Only who a notice is from is read, never the message. PhoneBox keeps the last list in its own data folder.
- A company can block the ICS link, or programs like this one, on its computers: ask IT before using it there.

## Em português

A página mostra a agenda e os avisos do Teams, e deixa aceitar ou recusar uma chamada pelo celular. Ainda falta confirmar
com uma chamada de verdade.
