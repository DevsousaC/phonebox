# Claude voice call keys (Windows)

Two keys for the Claude desktop app: one starts or ends a voice call, the other turns the call's microphone off and on.
Claude has no link or shortcut for this, so the program presses the app's own buttons through Windows accessibility.

1. Build it: `powershell -ExecutionPolicy Bypass -File build.ps1`
2. In **Settings › Shortcuts** add two keys with the full path of `ClaudeCall.exe` as the command and `call` or `mic`
   as the arguments.

## Limits

- Ending a call and the microphone need Claude open. With no call, `mic` does nothing.
- `mic` tries for up to 5 seconds and checks that the button changed. The sound on mute is made by Claude itself.
- **Starting a call is not confirmed yet**: the name of the start button is a guess in both languages. If it fails,
  `last-run.txt`, next to the program, says why; the names are at the top of `ClaudeCall.cs`.
- Starting a call opens a new session, so Claude may show for a moment before the window you were in comes back.
- It depends on the button names, in Portuguese or English: a Claude update can break it.

## Em português

Uma tecla começa ou encerra a chamada de voz do Claude e a outra liga e desliga o microfone dela. O começo da chamada
ainda não foi confirmado.
