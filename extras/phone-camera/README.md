# The phone as the PC's webcam

A **Câmera** key that opens [Iriun Webcam](https://iriun.com) on the PC and brings its window to the front. Iriun does the
video; PhoneBox itself has no webcam feature.

1. Install Iriun Webcam on the PC and on the phone, and allow the camera on the phone.
2. Build the opener: `powershell -ExecutionPolicy Bypass -File build.ps1`
3. In **Settings › Shortcuts** add a shortcut with the full path of `PhoneCamera.exe` as the command.
4. Open the Iriun app on the phone, on the same Wi-Fi network as the PC, and choose **Iriun Webcam** as the camera in Teams,
   OBS or the browser.

## Limits

- The key acts on the PC only: open the app on the phone yourself. While it is on the screen, the panel is not.
- Closing Iriun's window ends the program and the camera with it. Minimize it instead.
- It looks for Iriun in its default folder, `Program Files (x86)`.

## Em português

O botão Câmera abre o Iriun Webcam no PC, para usar o celular como webcam.
