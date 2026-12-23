# Painel

As páginas e os atalhos que servem em todos os computadores, para usar com o PhoneBox 0.13 no Windows:

| Página | O que tem |
|---|---|
| Botões | Spotify, OBS, Claude, Brave, VS Code, print da tela, bloquear o PC, modo foco e câmera |
| Meu painel (inicial) | Hora, clima, uso do PC, mídia tocando, volume do Spotify e do Brave e o som do PC no celular |
| Janelas | Posição da janela, áreas de trabalho e **Ver janelas** |
| Escolher janela (subpágina) | A lista de janelas abertas: tocar em uma traz ela para a frente ([como funciona](../window-switcher/README.md)) |
| Claude (subpágina) | As sessões do Claude: tocar em uma abre ela no PC ([como funciona](../claude-sessions/README.md)). Ao lado, abrir o app, conversa por voz e microfone ([como funciona](../claude-call/README.md)) |
| Modo foco (subpágina) | Silencia os avisos por 25, 50 ou 90 minutos, ou até você encerrar ([como funciona](../focus-mode/README.md)) |
| Painel de áudio | Volume por programa, microfone e controle de mídia |

## Como usar

1. Compile os cinco programas com os `build.ps1` das pastas [window-switcher](../window-switcher),
   [claude-call](../claude-call), [claude-sessions](../claude-sessions), [focus-mode](../focus-mode) e
   [phone-camera](../phone-camera).
2. Em `painel.json`, troque `C:\\CAMINHO\\` pelos caminhos do seu PC.
3. Nas configurações do PhoneBox, abra **Avançado**, guarde uma cópia do JSON e coloque nele as `pages`, os
   `shortcuts` e o `homePage` (dentro de `display`) deste arquivo. Depois clique em **Aplicar JSON** e em **Salvar**.
4. Em **Atalhos**, envie as imagens dos botões das páginas Botões, Janelas e Claude: o nome do arquivo em [icones](icones) é o id do
   atalho.

## Som do PC no celular

O cartão **Som do PC no celular**, no Meu painel, toca no celular o que toca no PC, por exemplo em um fone Bluetooth
conectado ao celular. Antes, ligue a permissão de ouvir o PC nas configurações do PhoneBox (`allowListening`, dentro de
`controls`, no JSON avançado). Ainda falta confirmar com um fone no celular.

## Celular como webcam

O botão Câmera abre o Iriun Webcam no PC: [como usar](../phone-camera/README.md).

## Aviso do WhatsApp

Mostra no painel só o nome de quem mandou mensagem: [como instalar](../whatsapp-notice/README.md).

## Chaves e senhas

O arquivo não tem chaves, endereços nem dados de conta. Não envie o seu `config.json` inteiro para um repositório: ele
guarda senhas e chaves.

## Branches

- `main`: a base, com o que é útil em todos os computadores.
- `pessoal`: a base e o que é só do computador de casa.
- `trabalho`: a base e o que é só do notebook do trabalho.

O que servir nos dois lados entra na `main` e depois vai para as outras com `git merge main`.
