# KOF 2006 PS2 Recomp

**v0.9.1 beta, by GodVictor** | [Português abaixo](#português)

<a href="https://recomplauncher.com"><picture><source media="(prefers-color-scheme: dark)" srcset="https://recomplauncher.com/assets/press/launcher/badge-light.svg"><img alt="Get it on RecompLauncher" src="https://recomplauncher.com/assets/press/launcher/badge-dark.svg" height="48"></picture></a>

Turns your own disc of *The King of Fighters 2006* (PS2, US version, SLUS-21365) into a native PC game, with a launcher, 16:9 widescreen, a Brazilian Portuguese translation and more options.

**Just want to play?** Get the ready package on the *Releases* page: it works offline and nothing needs to be compiled by hand. This repository is the source code only. It has no programs (`.exe`, `.dll`) and nothing from the disc.

## What it adds

- 16:9 widescreen and internal resolution up to 8x
- 120 fps (experimental)
- Launcher in English, Portuguese and Spanish
- Texts and menus in Brazilian Portuguese
- English or Japanese voices, chosen in the launcher
- Configurable keyboard and mouse, with the right icons on screen for keyboard, Xbox and PlayStation
- Photo mode with a free camera
- Shader compilation before playing, to avoid stutters

## RecompLauncher

From v0.9.1, the package works with [RecompLauncher](https://github.com/elripalda/RecompLauncher): pick your `.iso` or `.chd`, it builds the game in its own folder, shows the options and opens the game directly. It uses `recomplauncher.json` and two commands that anyone can run:

```powershell
.\KOF2006-Recomp.exe --prepare "--game=C:\path\to\game.iso"   # builds in this folder, no window
.\KOF2006-Recomp.exe --play "--game=C:\path\to\game.iso"      # opens the game
```

## Building from the terminal

**You need:** 64-bit Windows 10 (1903 or newer) or 11, a processor with AVX2, about 5 GB of free space, an internet connection for steps 1 and 3, and the image of your own disc. Visual Studio is not needed: the launcher is built with the C# compiler that comes with Windows, and the rest with Clang (llvm-mingw).

Open PowerShell in the folder of the source code (a short path without `;`, `%`, `[` or `]`, such as `C:\src\KOF2006`) and run:

```powershell
# 1. Clang, CMake, Ninja, Python and bash (about 300 MB), into tools\portable
powershell -ExecutionPolicy Bypass -File scripts\portable.ps1

# 2. A window that uses only those tools; run the next commands in it
.\tools\portable\shell.cmd

# 3. The libraries wgpu-native, SDL2 and DXC, into third_party
bash scripts/fetch_wgpu.sh
bash scripts/fetch_sdl2.sh
bash scripts/fetch_dxc.sh

# 4. The launcher and installer: makes KOF2006-Recomp.exe
.\launcher-src\compilar.cmd direto

# 5. Open it, choose your .iso and click INSTALL
.\KOF2006-Recomp.exe
```

Step 5 translates the game's code to C++, compiles it, and installs everything in `C:\Games\KOF2006` (or the folder you choose). It takes 2 to 30 minutes, depending on the PC.

All downloads come from the authors' own pages and are checked against a fixed SHA-256 (see `scripts/portable.ps1` and `scripts/fetch_*.sh`).

### The commands behind it

`compilar.cmd` runs this, from a Command Prompt (`cmd`):

```bat
cd launcher-src
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /win32icon:launcher.ico /resource:fundo.png,fundo.png /r:System.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll /out:..\KOF2006-Recomp.exe Launcher.cs Visual.cs Prompts.cs Keys.cs Setup.cs Disco.cs Traducao.cs Remover.cs
```

And INSTALL runs these two, in the window of step 2:

```bash
bash scripts/setup.sh
bash scripts/port.sh The-King-of-Fighters-2006 "C:/path/to/game.iso" --native-only --pnach recursos/patch-wide/SLUS-21365_4EE93170.pnach --pnach-section "Widescreen 16:9"
```

The first builds the translator (`recomp`). The second translates and compiles the game into `build/native-The-King-of-Fighters-2006/ps2run.exe` and prints the command that opens it. The launcher also prepares the translated texts and pictures from `recursos`, so use INSTALL for the complete game.

### Making the package for Releases

After steps 1 to 4, `.\launcher-src\fazer-zip.cmd direto` makes a `.zip` next to the folder, with the program, the tools and the libraries, and without anything from the game.

## Folders

| Folder | What it is |
| --- | --- |
| `launcher-src` | Launcher, installer and uninstaller (C#) |
| `recursos` | Widescreen patch, translated texts (TXT) and pictures (PNG) |
| `recomp` | The translator: PS2 machine code to C++ |
| `runtime`, `host`, `pcsx2-gs` | What the game runs on: console, window, sound, controls and graphics (C++) |
| `scripts`, `cmake`, `CMakeLists.txt` | The build |
| `tests`, `docs` | Tests and documents of the original project |

**Never publish** `build`, `generated` or `games`: they appear when the game is built and hold the game's own code, translated, which belongs to SNK. The `.gitignore` already leaves them out.

Credits and license are at the end of this page. Free fan project, not affiliated with SNK. *The King of Fighters* is a trademark of SNK.

---

## Português

Transforma o seu disco de *The King of Fighters 2006* (PS2, versão americana, SLUS-21365) em um jogo nativo de PC, com launcher, widescreen 16:9, tradução para português e mais opções.

**Só quer jogar?** Baixe o pacote pronto na página de *Releases*: ele funciona sem internet e não precisa compilar nada à mão. Este repositório tem apenas o código-fonte, sem programas (`.exe`, `.dll`) e sem nada do disco.

### O que ele acrescenta

- Widescreen 16:9 e resolução interna de até 8x
- 120 fps (experimental)
- Launcher em português, inglês e espanhol
- Textos e menus em português do Brasil
- Dublagem em inglês ou japonês, escolhida no launcher
- Teclado e mouse configuráveis, com os ícones certos na tela para teclado, Xbox e PlayStation
- Modo foto com câmera livre
- Compilação de shaders antes de jogar, para evitar travadinhas

### RecompLauncher

A partir da v0.9.1, o pacote funciona com o [RecompLauncher](https://github.com/elripalda/RecompLauncher): você escolhe a sua `.iso` ou `.chd`, ele monta o jogo na própria pasta, mostra as opções e abre o jogo direto. Ele usa o `recomplauncher.json` e dois comandos que qualquer pessoa pode rodar:

```powershell
.\KOF2006-Recomp.exe --prepare "--game=C:\caminho\do\jogo.iso"   # monta nesta pasta, sem janela
.\KOF2006-Recomp.exe --play "--game=C:\caminho\do\jogo.iso"      # abre o jogo
```

### Compilar pelo terminal

**Você precisa de:** Windows 10 (1903 ou mais novo) ou 11 de 64 bits, processador com AVX2, cerca de 5 GB livres, internet nos passos 1 e 3 e a imagem do seu próprio disco. Não precisa do Visual Studio: o launcher usa o compilador de C# que já vem no Windows, e o resto usa o Clang (llvm-mingw).

Abra o PowerShell na pasta do código (um caminho curto e sem `;`, `%`, `[` ou `]`, como `C:\src\KOF2006`) e rode:

```powershell
# 1. Clang, CMake, Ninja, Python e bash (cerca de 300 MB), em tools\portable
powershell -ExecutionPolicy Bypass -File scripts\portable.ps1

# 2. Uma janela que usa so essas ferramentas; rode nela os proximos comandos
.\tools\portable\shell.cmd

# 3. As bibliotecas wgpu-native, SDL2 e DXC, em third_party
bash scripts/fetch_wgpu.sh
bash scripts/fetch_sdl2.sh
bash scripts/fetch_dxc.sh

# 4. O launcher e instalador: cria o KOF2006-Recomp.exe
.\launcher-src\compilar.cmd direto

# 5. Abra, escolha a sua .iso e clique em INSTALL
.\KOF2006-Recomp.exe
```

O passo 5 traduz o código do jogo para C++, compila e instala tudo em `C:\Games\KOF2006` (ou na pasta que você escolher). Leva de 2 a 30 minutos, conforme o PC.

Os downloads vêm das páginas dos próprios autores e são conferidos por um SHA-256 fixo (veja `scripts/portable.ps1` e `scripts/fetch_*.sh`).

**Os comandos por trás disso**

O `compilar.cmd` roda isto, no Prompt de Comando (`cmd`):

```bat
cd launcher-src
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /win32icon:launcher.ico /resource:fundo.png,fundo.png /r:System.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll /out:..\KOF2006-Recomp.exe Launcher.cs Visual.cs Prompts.cs Keys.cs Setup.cs Disco.cs Traducao.cs Remover.cs
```

E o INSTALL roda estes dois, na janela do passo 2:

```bash
bash scripts/setup.sh
bash scripts/port.sh The-King-of-Fighters-2006 "C:/caminho/do/jogo.iso" --native-only --pnach recursos/patch-wide/SLUS-21365_4EE93170.pnach --pnach-section "Widescreen 16:9"
```

O primeiro monta o tradutor (`recomp`). O segundo traduz e compila o jogo em `build/native-The-King-of-Fighters-2006/ps2run.exe` e mostra o comando que o abre. O launcher também prepara os textos e as imagens traduzidas da pasta `recursos`; por isso, use o INSTALL para ter o jogo completo.

**Fazer o pacote para Releases:** depois dos passos 1 a 4, `.\launcher-src\fazer-zip.cmd direto` cria um `.zip` ao lado da pasta, com o programa, as ferramentas e as bibliotecas, e sem nada do jogo.

**Nunca publique** `build`, `generated` nem `games`: elas surgem ao compilar e têm o código do jogo traduzido, que pertence à SNK. O `.gitignore` já deixa essas pastas de fora.

### Créditos e licença / Credits and license

- [ps2-native-recomp](https://github.com/exoteric33/ps2-native-recomp), de exoteric33 e colaboradores, a partir de [ps2-web-recomp](https://github.com/snuri00/ps2-web-recomp), de Samir Nuri
- Renderizador: PCSX2 Dev Team
- Patch widescreen: nemesis2000
- Launcher, tradução e novos recursos: GodVictor, com ajuda do Claude (Anthropic)

Licença GPL-3.0-or-later (veja `LICENSE`, `NOTICE.txt` e `LICENCAS.md`). Projeto de fã, gratuito e sem ligação com a SNK. *The King of Fighters* é marca da SNK.
