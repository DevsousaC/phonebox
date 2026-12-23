# Window switcher (Windows)

Pick an open window on the phone and it comes to the front on the PC. The list shows every window with its program and
title: the one in front has a green border, minimized ones are dimmed and are restored when tapped.

It is an add-on, not part of the agent: a small program (`WindowSwitcher.cs`), two shortcuts and a **Custom HTML**
widget. It uses only what PhoneBox 0.13 already offers: the push API and shortcuts that take a number.

## Set up

1. Build the program (it uses the compiler that comes with Windows, nothing is downloaded):

   ```powershell
   powershell -ExecutionPolicy Bypass -File build.ps1
   ```

2. In **Settings › Pages** add a page, for example *Choose window*, turn on **Sub page** for it and add a
   **Custom HTML** widget (12 × 6) with the contents of [widget.html](widget.html).
3. In **Settings › Shortcuts** add two keys. The command of both is the full path of `WindowSwitcher.exe`:

   | Key | Id | Arguments | Other settings |
   |---|---|---|---|
   | Show windows | any | none | **Opens sub page**: the page from step 2 |
   | Go to window | `window-go` | `{value}` | *Takes a number*: lowest `0`, highest `4294967295`, step `1` |

   The widget calls the second key by its id, so it has to be `window-go` (check it in **Advanced**, in the JSON). It
   doesn't have to be on a page.
4. Put **Show windows** on a page and save.

In the JSON, the second key looks like this:

```json
{ "id": "window-go", "label": "Go to window", "cmd": "C:\\path\\to\\WindowSwitcher.exe", "args": "{value}",
  "value": { "min": 0, "max": 4294967295, "step": 1 } }
```

### Optional: a real Maximize key

`Win+Up` only moves a window that is snapped to a side to the top half of the screen. For a key that always fills the
screen, use the same program with `max` as its argument: it maximizes the window in front.

## How it works

A tap on **Show windows** runs the program once: it reads the open windows, pushes them to
`/api/push/window-switcher` and exits, so nothing stays running in the background. A tap on a window sends its number;
the program checks that it is one of the windows in the list, brings it to the front and pushes the list again.

## Privacy and limits

- It talks only to the agent on `127.0.0.1`. **Window titles are sent to your PhoneBox panels**, and they can include
  the page open in a browser or the name of a document. The list expires after 10 minutes.
- The list is not live: tap **Refresh** after opening or closing a window. It shows up to 24 windows.
- Windows of a program running as administrator are listed, but Windows may refuse to bring them to the front.

## Em português

Escolha no celular uma janela aberta no PC e ela vem para a frente. Compile com `build.ps1`, crie uma subpágina com um
widget **HTML personalizado** usando o conteúdo de `widget.html` e crie os dois atalhos da tabela acima. O texto do
widget aparece em português quando o celular está em português. Um atalho com o argumento `max` maximiza de verdade a
janela da frente.
