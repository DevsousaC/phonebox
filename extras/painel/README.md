# Painel

As páginas e os atalhos que servem em todos os computadores, para usar com o PhoneBox 0.13 no Windows:

| Página | O que tem |
|---|---|
| Botões | Spotify, OBS, Claude, Brave, VS Code, print da tela e bloquear o PC |
| Meu painel (inicial) | Hora, clima, uso do PC, mídia tocando e volume do Spotify e do Brave |
| Janelas | Posição da janela, áreas de trabalho e **Ver janelas** |
| Escolher janela (subpágina) | A lista de janelas abertas: tocar em uma traz ela para a frente ([como funciona](../window-switcher/README.md)) |
| Claude (subpágina) | As sessões do Claude: tocar em uma abre ela no PC ([como funciona](../claude-sessions/README.md)). Ao lado, abrir o app, conversa por voz e microfone ([como funciona](../claude-call/README.md)) |
| Painel de áudio | Volume por programa, microfone e controle de mídia |

## Como usar

1. Compile os três programas com os `build.ps1` das pastas [window-switcher](../window-switcher),
   [claude-call](../claude-call) e [claude-sessions](../claude-sessions).
2. Em `painel.json`, troque `C:\\CAMINHO\\` pelos caminhos do seu PC.
3. Nas configurações do PhoneBox, abra **Avançado**, guarde uma cópia do JSON e coloque nele as `pages`, os
   `shortcuts` e o `homePage` (dentro de `display`) deste arquivo. Depois clique em **Aplicar JSON** e em **Salvar**.
4. Em **Atalhos**, envie as imagens dos botões das páginas Janelas e Claude: o nome do arquivo em [icones](icones) é o id do
   atalho.

O arquivo não tem chaves, endereços nem dados de conta. Não envie o seu `config.json` inteiro para um repositório: ele
guarda senhas e chaves.

## Branches

- `main`: a base, com o que é útil em todos os computadores.
- `pessoal`: a base e o que é só do computador de casa.
- `trabalho`: a base e o que é só do notebook do trabalho.

O que servir nos dois lados entra na `main` e depois vai para as outras com `git merge main`.
