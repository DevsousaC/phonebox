# Claude sessions on the panel (Windows)

A list of the latest 12 sessions of the Claude desktop app. Tap one and it opens on the PC.

1. Build it: `powershell -ExecutionPolicy Bypass -File build.ps1`
2. In **Settings › Shortcuts** add a key with the full path of `ClaudeSessions.exe` and no arguments: it refreshes the
   list. Let it open the page of step 4 as its sub page.
3. Add a second shortcut with the id `claude-session`, the same command, `{value}` as the arguments and a number from 0 to
   4294967295 (step 1).
4. On that page add a **Custom HTML** widget with the content of `widget.html`.

Orange is working, yellow is waiting for you, green is open and idle. These states come from PhoneBox itself; the other
sessions show when they were last used.

## Limits

- It shows only sessions saved on this PC, of the account with the latest activity, and leaves archived ones out.
- The titles are sent to PhoneBox on this PC, which keeps the last list in its own data folder. Conversations are not read.
- It depends on where Claude keeps its session files and on its `claude://` links: a Claude update can break it.

## Em português

O botão mostra as 12 sessões mais recentes do Claude neste PC, e tocar em uma abre ela no aplicativo.
