// Launcher do The King of Fighters 2006 (ps2-native-recomp).
// Grava as opções nas linhas que o próprio jogo lê (keys.ini) e passa o resto por variáveis PS2_* só para o processo do jogo.
// C# 5 / .NET Framework 4: recompila com compilar.cmd, sem instalar nada.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

[assembly: AssemblyTitle("KOF 2006 Launcher")]
[assembly: AssemblyVersion("1.0.0.0")]

static class Native
{
    public struct RECT { public int L, T, R, B; }
    [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hgt, uint flags);
}

// Arquivo "nome = valor" que preserva comentários e as outras linhas. Como no jogo, a última linha com o nome vale.
// Os textos em português são as chaves; as outras línguas vêm daqui.
static class Words
{
    public static string Language = "pt";
    static readonly string[,] All = {
        { "Não usa internet: tudo o que é preciso já veio no pacote. Precisa de cerca de 3 GB livres e de um processador com AVX2. Leva de 2 a 30 minutos, conforme o PC.", "No internet is used: everything needed came in the package. Needs about 3 GB of free space and a processor with AVX2. Takes 2 to 30 minutes, depending on the PC.", "No usa internet: todo lo necesario ya vino en el paquete. Necesita unos 3 GB libres y un procesador con AVX2. Tarda de 2 a 30 minutos, según el PC." },
        { "Pasta de instalação", "Install folder", "Carpeta de instalación" },
        { "Mudar pasta", "Change folder", "Cambiar carpeta" },
        { "Onde instalar o recomp", "Where to install the recomp", "Dónde instalar el recomp" },
        { "Copiando os arquivos", "Copying the files", "Copiando los archivos" },
        { "O caminho da pasta é longo demais para as ferramentas. Escolha um mais curto, como C:\\Games\\KOF2006.", "The folder path is too long for the build tools. Choose a shorter one, such as C:\\Games\\KOF2006.", "La ruta de la carpeta es demasiado larga para las herramientas. Elige una más corta, como C:\\Games\\KOF2006." },
        { "As ferramentas não aceitam essa pasta. Escolha outra, como C:\\Games\\KOF2006.", "The build tools do not accept this folder. Choose another, such as C:\\Games\\KOF2006.", "Las herramientas no aceptan esa carpeta. Elige otra, como C:\\Games\\KOF2006." },
        { "Escolha uma pasta fora da pasta do instalador.", "Choose a folder outside the installer's own folder.", "Elige una carpeta fuera de la carpeta del instalador." },
        { "Essa pasta já tem outros arquivos. Escolha outra.", "This folder already has other files. Choose another.", "Esa carpeta ya tiene otros archivos. Elige otra." },
        { "Não é possível gravar nessa pasta. Escolha outra.", "This folder cannot be written to. Choose another.", "No se puede escribir en esa carpeta. Elige otra." },
        { "Instalação concluída", "Installation complete", "Instalación completa" },
        { "INSTALAÇÃO CONCLUÍDA", "INSTALLATION COMPLETE", "INSTALACIÓN COMPLETA" },
        { "Deseja criar um atalho na área de trabalho?", "Do you want to create a desktop shortcut?", "¿Quieres crear un acceso directo en el escritorio?" },
        { "Criar atalho", "Create shortcut", "Crear acceso directo" },
        { "Não criar", "No, thanks", "No crear" },
        { "DESINSTALAR", "UNINSTALL", "DESINSTALAR" },
        { "Desinstalar", "Uninstall", "Desinstalar" },
        { "O KOF 2006 Recomp será removido desta pasta. A sua .iso não será apagada.", "KOF 2006 Recomp will be removed from this folder. Your .iso will not be deleted.", "KOF 2006 Recomp se quitará de esta carpeta. Tu .iso no se borrará." },
        { "Manter os saves e as configurações", "Keep my saves and settings", "Conservar las partidas y los ajustes" },
        { "O recomp não está instalado nesta pasta:", "The recomp is not installed in this folder:", "El recomp no está instalado en esta carpeta:" },
        { "Feche antes este programa:", "Close this program first:", "Cierra antes este programa:" },
        { "Removendo...", "Removing...", "Quitando..." },
        { "O KOF 2006 Recomp foi removido.", "KOF 2006 Recomp was removed.", "KOF 2006 Recomp se ha quitado." },
        { "Os saves e as configurações ficaram em:", "Your saves and settings were kept in:", "Tus partidas y ajustes quedaron en:" },
        { "O jogo não vem junto. Escolha a imagem do seu próprio disco (versão americana, SLUS-21365) e ele será compilado neste PC, com o patch widescreen 16:9 já incluído.", "The game is not included. Choose the image of your own disc (US version, SLUS-21365) and it will be compiled on this PC, with the 16:9 widescreen patch already included.", "El juego no viene incluido. Elige la imagen de tu propio disco (versión americana, SLUS-21365) y se compilará en este PC, con el parche panorámico 16:9 ya incluido." },
        { "A instalação ainda não terminou. Parar agora? O que já foi compilado continua valendo.", "The installation is not finished yet. Stop now? What was already compiled is kept.", "La instalación aún no ha terminado. ¿Parar ahora? Lo ya compilado se conserva." },
        { "Instalação interrompida. O que já foi compilado continua valendo.", "Installation stopped. What was already compiled is kept.", "Instalación interrumpida. Lo ya compilado se conserva." },
        { "A pasta está incompleta. Extraia o pacote inteiro de novo. Falta:", "The folder is incomplete. Extract the whole package again. Missing:", "La carpeta está incompleta. Extrae el paquete entero de nuevo. Falta:" },
        { "O tradutor não pôde ser preparado. O registro tem os detalhes.", "The translator could not be prepared. The log has the details.", "No se pudo preparar el traductor. El registro tiene los detalles." },
        { "Há um erro na pasta recursos:", "There is an error in the recursos folder:", "Hay un error en la carpeta recursos:" },
        { "INSTALAR", "INSTALL", "INSTALAR" },
        { "ATUALIZAR", "UPDATE", "ACTUALIZAR" },
        { "Imagem do disco (.iso)", "Disc image (.iso)", "Imagen del disco (.iso)" },
        { "Escolher .iso", "Choose .iso", "Elegir .iso" },
        { "Ver registro", "View log", "Ver registro" },
        { "Projeto de fã, gratuito e sem ligação com a SNK. Código aberto (GPL-3.0).", "Free fan project, not affiliated with SNK. Open source (GPL-3.0).", "Proyecto de fans, gratuito y sin relación con SNK. Código abierto (GPL-3.0)." },
        { "Continuar", "Keep going", "Continuar" },
        { "Disco conferido: The King of Fighters 2006 (SLUS-21365).", "Disc checked: The King of Fighters 2006 (SLUS-21365).", "Disco comprobado: The King of Fighters 2006 (SLUS-21365)." },
        { "Nenhuma imagem escolhida", "No image chosen", "Ninguna imagen elegida" },
        { "Escolha a imagem do seu disco do KOF 2006", "Choose the image of your KOF 2006 disc", "Elige la imagen de tu disco de KOF 2006" },
        { "Imagem de disco", "Disc image", "Imagen de disco" },
        { "Este não é um disco de jogo de PS2.", "This is not a PS2 game disc.", "Este no es un disco de juego de PS2." },
        { "Este disco é {0}. O recomp só funciona com a versão americana, SLUS-21365.", "This disc is {0}. The recomp only works with the US version, SLUS-21365.", "Este disco es {0}. El recomp solo funciona con la versión americana, SLUS-21365." },
        { "A imagem do disco está incompleta.", "The disc image is incomplete.", "La imagen del disco está incompleta." },
        { "O jogo desta imagem foi modificado. Use uma cópia original do seu disco.", "The game in this image was modified. Use an original copy of your disc.", "El juego de esta imagen fue modificado. Usa una copia original de tu disco." },
        { "Este arquivo não é a imagem de um disco.", "This file is not a disc image.", "Este archivo no es la imagen de un disco." },
        { "O recomp precisa do Windows de 64 bits.", "The recomp needs 64-bit Windows.", "El recomp necesita Windows de 64 bits." },
        { "O processador deste PC não tem AVX2, que o recomp exige.", "This PC's processor does not have AVX2, which the recomp requires.", "El procesador de este PC no tiene AVX2, que el recomp exige." },
        { "Não há espaço livre suficiente no disco.", "There is not enough free disk space.", "No hay suficiente espacio libre en el disco." },
        { "Não deu certo", "It did not work", "No funcionó" },
        { "TENTAR DE NOVO", "TRY AGAIN", "INTENTAR DE NUEVO" }, { "CANCELAR", "CANCEL", "CANCELAR" },
        { "Preparando o tradutor", "Preparing the translator", "Preparando el traductor" },
        { "Lendo o disco", "Reading the disc", "Leyendo el disco" },
        { "Aplicando o patch widescreen", "Applying the widescreen patch", "Aplicando el parche panorámico" },
        { "Traduzindo o código do jogo", "Translating the game's code", "Traduciendo el código del juego" },
        { "Compilando o jogo", "Compiling the game", "Compilando el juego" },
        { "É a parte mais demorada. O jogo também é testado aqui, sem abrir janela.", "This is the longest part. The game is also tested here, without opening a window.", "Es la parte más larga. El juego también se prueba aquí, sin abrir ventana." },
        { "Traduzindo os programas gráficos", "Translating the graphics programs", "Traduciendo los programas gráficos" },
        { "Terminando de compilar", "Finishing the build", "Terminando de compilar" },
        { "Testando o jogo", "Testing the game", "Probando el juego" },
        { "Ele roda sozinho por alguns instantes, sem abrir janela.", "It runs by itself for a moment, without opening a window.", "Se ejecuta solo unos instantes, sin abrir ventana." },
        { "Parte {0} de {1}", "Part {0} of {1}", "Parte {0} de {1}" },
        { "Preparando textos e imagens", "Preparing texts and pictures", "Preparando textos e imágenes" },
        { "O jogo não pôde ser compilado. O registro tem os detalhes.", "The game could not be compiled. The log has the details.", "No se pudo compilar el juego. El registro tiene los detalles." },
        { "Algo deu errado. O registro tem os detalhes.", "Something went wrong. The log has the details.", "Algo salió mal. El registro tiene los detalles." },
        { "IMAGEM DO DISCO", "DISC IMAGE", "IMAGEN DEL DISCO" },
        { "A imagem do disco não está mais em:", "The disc image is no longer at:", "La imagen del disco ya no está en:" },
        { "Dublagem", "Voices", "Voces" }, { "Inglês", "English", "Inglés" }, { "Japonês", "Japanese", "Japonés" },
        { "Vozes dos personagens e do narrador. Dá para trocar também dentro do jogo, em OPÇÕES DE SOM.", "Voices of the characters and the announcer. You can also change them in the game, in SOUND OPTIONS.", "Voces de los personajes y del narrador. También puedes cambiarlas en el juego, en SOUND OPTIONS." },
        { "CONFIGURAÇÕES", "SETTINGS", "AJUSTES" },
        { "GRÁFICOS", "GRAPHICS", "GRÁFICOS" },
        { "ÁUDIO E CONTROLES", "AUDIO & CONTROLS", "AUDIO Y CONTROLES" },
        { "COMPILAR SHADERS", "COMPILE SHADERS", "COMPILAR SHADERS" },
        { "Fechar", "Close", "Cerrar" },
        { "Perfil aplicado.", "Profile applied.", "Perfil aplicado." },
        { "Configurar teclas e botões", "Set up keys and buttons", "Configurar teclas y botones" },
        { "Controle Xbox ou PlayStation é reconhecido automaticamente.\nNos menus as teclas são sempre setas ou WASD, Enter e Esc ou Backspace.\n\nF1  menu rápido\nF5  salvar rápido     F8  carregar rápido\nF9  marcar problema     F11  tela cheia", "Xbox and PlayStation gamepads are found by themselves.\nMenu keys are always arrows or WASD, Enter, Esc or Backspace.\n\nF1  quick menu\nF5  quick save     F8  quick load\nF9  mark a problem     F11  fullscreen", "Los mandos Xbox y PlayStation se reconocen solos.\nEn los menús las teclas son siempre flechas o WASD, Enter y Esc o Retroceso.\n\nF1  menú rápido\nF5  guardado rápido     F8  carga rápida\nF9  marcar problema     F11  pantalla completa" },
        { "Compilar os shaders antes de jogar evita travadinhas durante as lutas.\n\nO jogo luta sozinho, sem janela e sem som, em todos os cenários. Pode levar vários minutos, e você pode parar quando quiser: o que já foi feito continua valendo.", "Compiling the shaders before you play avoids small stutters in the fights.\n\nThe game fights by itself, with no window and no sound, on every stage. It can take several minutes, and you can stop at any time: what was done still counts.", "Compilar los shaders antes de jugar evita tirones en los combates.\n\nEl juego lucha solo, sin ventana ni sonido, en todos los escenarios. Puede tardar varios minutos y puedes pararlo cuando quieras: lo ya hecho sigue valiendo." },
        { "Compilar agora", "Compile now", "Compilar ahora" },
        { "Agora não", "Not now", "Ahora no" },
        { "COMPILANDO", "COMPILING", "COMPILANDO" },
        { "Compilando...", "Compiling...", "Compilando..." },
        { "Recompilação nativa de PS2   |   Aperte JOGAR para começar", "Native PS2 Recompilation   |   Press PLAY to start the game", "Recompilación nativa de PS2   |   Pulsa JUGAR para empezar" },
        { "Placa de vídeo:", "Video card:", "Tarjeta de vídeo:" },
        { "Os shaders ainda não foram compilados por completo.", "The shaders have not been fully compiled yet.", "Los shaders aún no se han compilado por completo." },
        { "Shaders já compilados para este driver.", "Shaders already compiled for this driver.", "Shaders ya compilados para este controlador." },
        { "O driver mudou: vale a pena compilar de novo.", "The driver changed: worth compiling again.", "El controlador cambió: conviene compilar de nuevo." },
        { "Deseja compilar os shaders agora? Isso evita travadinhas durante as lutas.\n\nPode levar vários minutos e dá para parar quando quiser. Você também pode fazer isso depois, em COMPILAR SHADERS.", "Compile the shaders now? It avoids small stutters in the fights.\n\nIt can take several minutes and you can stop at any time. You can also do it later, in COMPILE SHADERS.", "¿Compilar los shaders ahora? Evita tirones en los combates.\n\nPuede tardar varios minutos y puedes pararlo cuando quieras. También puedes hacerlo después, en COMPILAR SHADERS." },
        { "O driver de vídeo mudou desde a última vez, e os shaders precisam ser compilados de novo. Deseja fazer isso agora?\n\nPode levar vários minutos e dá para parar quando quiser.", "The video driver changed since last time, and the shaders need to be compiled again. Do it now?\n\nIt can take several minutes and you can stop at any time.", "El controlador de vídeo cambió desde la última vez y hay que volver a compilar los shaders. ¿Hacerlo ahora?\n\nPuede tardar varios minutos y puedes pararlo cuando quieras." },
        { "Compilando shaders: abrindo o jogo...", "Compiling shaders: opening the game...", "Compilando shaders: abriendo el juego..." },
        { "Compilando shaders: luta {0} de {1}. Pode deixar rodando.", "Compiling shaders: fight {0} of {1}. You can leave it running.", "Compilando shaders: combate {0} de {1}. Puedes dejarlo en marcha." },
        { "Shaders prontos. Bom jogo!", "Shaders ready. Have fun!", "Shaders listos. ¡A jugar!" },
        { "Compilação interrompida. O que já foi feito continua valendo.", "Stopped. What was done already still counts.", "Compilación interrumpida. Lo ya hecho sigue valiendo." },
        { "A compilação parou com erro. Veja a Pasta de logs em Configurações.", "The compilation stopped with an error. See the Logs folder in Settings.", "La compilación paró con un error. Mira la Carpeta de logs en Ajustes." },
        { "Nativa (com patches)", "Native (with patches)", "Nativa (con parches)" },
        { "Arquivo único", "Single file", "Archivo único" },
        { "Nitidez dos gráficos 3D. 3x combina com monitor 1080p, 4x com 1440p e 6x com 4K.", "Sharpness of the 3D graphics. 3x suits a 1080p monitor, 4x 1440p and 6x 4K.", "Nitidez de los gráficos 3D. 3x va bien con 1080p, 4x con 1440p y 6x con 4K." },
        { "No renderizador Clássico o máximo é 4x, e ele fica bem mais pesado a cada nível.", "The Classic renderer stops at 4x and gets much heavier with each step.", "El renderizador Clásico llega a 4x y cada nivel pesa mucho más." },
        { "só no Clássico", "Classic only", "solo en Clásico" },
        { "só no PCSX2", "PCSX2 only", "solo en PCSX2" },
        { "16:9 (patch do jogo)", "16:9 (game patch)", "16:9 (parche del juego)" },
        { "só na Nativa", "Native only", "solo en Nativa" },
        { "Versão do jogo", "Game version", "Versión del juego" },
        { "Nativa usa a ISO e os patches da compilação. Arquivo único dispensa a ISO, mas não tem patches. Cada uma tem seus próprios saves e opções.", "Native uses the ISO and the patches of the build. Single file needs no ISO but has no patches. Each has its own saves and options.", "Nativa usa la ISO y los parches de la compilación. Archivo único no necesita la ISO, pero no tiene parches. Cada una tiene sus guardados y opciones." },
        { "Renderizador", "Renderer", "Renderizador" },
        { "PCSX2 é muito mais rápido e aceita resoluções maiores. Clássico é o original do projeto: use se algo aparecer errado.", "PCSX2 is much faster and takes higher resolutions. Classic is the project's own: use it if something looks wrong.", "PCSX2 es mucho más rápido y admite resoluciones mayores. Clásico es el original del proyecto: úsalo si algo se ve mal." },
        { "PCSX2 (rápido)", "PCSX2 (fast)", "PCSX2 (rápido)" },
        { "Clássico", "Classic", "Clásico" },
        { "Resolução interna", "Internal resolution", "Resolución interna" },
        { "1x (original do PS2)", "1x (as the PS2)", "1x (original de PS2)" },
        { "API gráfica", "Graphics API", "API gráfica" },
        { "Automática costuma ser a melhor. Troque só se o jogo não abrir ou piscar.", "Automatic is usually best. Change it only if the game does not open or flickers.", "Automática suele ser la mejor. Cámbiala solo si el juego no abre o parpadea." },
        { "Automática", "Automatic", "Automática" },
        { "Sincronização vertical", "Vertical sync", "Sincronización vertical" },
        { "Mailbox evita cortes na imagem sem segurar o jogo. V-Sync espera o monitor. Desligada tem a menor espera, mas pode cortar a imagem.", "Mailbox avoids tearing without holding the game. V-Sync waits for the monitor. Off has the least delay but may tear.", "Mailbox evita cortes sin frenar el juego. V-Sync espera al monitor. Desactivada tiene la menor espera, pero puede cortar la imagen." },
        { "Mailbox (recomendado)", "Mailbox (recommended)", "Mailbox (recomendado)" },
        { "Desligada", "Off", "Desactivada" },
        { "Tela cheia", "Fullscreen", "Pantalla completa" },
        { "Janela padrão", "Default window", "Ventana estándar" },
        { "Modo de tela", "Display mode", "Modo de pantalla" },
        { "Tela cheia usa a resolução da área de trabalho. F11 alterna durante o jogo.", "Fullscreen uses the desktop resolution. F11 switches during the game.", "Pantalla completa usa la resolución del escritorio. F11 alterna durante el juego." },
        { "Proporção", "Aspect ratio", "Proporción" },
        { "Nesta versão não há patch de widescreen: 16:9 apenas estica a imagem.", "This version has no widescreen patch: 16:9 only stretches the picture.", "Esta versión no tiene parche panorámico: 16:9 solo estira la imagen." },
        { "4:3 (original)", "4:3 (original)", "4:3 (original)" },
        { "16:9 (esticado)", "16:9 (stretched)", "16:9 (estirado)" },
        { "Filtro de imagem", "Picture filter", "Filtro de imagen" },
        { "Como a imagem é ampliada para a janela. F2 alterna durante o jogo.", "How the picture is enlarged to the window. F2 switches during the game.", "Cómo se amplía la imagen a la ventana. F2 alterna durante el juego." },
        { "Nítido + suavização", "Sharp + smooth edges", "Nítido + suavizado" },
        { "Nítido", "Sharp", "Nítido" },
        { "Pixels + suavização", "Pixels + smooth edges", "Píxeles + suavizado" },
        { "Suave (TV antiga)", "Soft (old TV)", "Suave (TV antigua)" },
        { "Suave + suavização", "Soft + smooth edges", "Suave + suavizado" },
        { "Textos e menus", "Texts and menus", "Textos y menús" },
        { "Filtro dos elementos 2D quando a resolução interna é maior que 1x.", "Filter of the 2D parts when the internal resolution is above 1x.", "Filtro de los elementos 2D con resolución interna mayor que 1x." },
        { "Mais nítido", "Sharpest", "Más nítido" },
        { "Suave", "Soft", "Suave" },
        { "Precisão de efeitos", "Effects accuracy", "Precisión de efectos" },
        { "Precisão das transparências. Aumente só se houver efeitos errados: níveis altos pesam mais na placa de vídeo.", "Accuracy of transparency. Raise it only if effects look wrong: high levels need a better video card.", "Precisión de las transparencias. Súbela solo si hay efectos mal: los niveles altos exigen más a la tarjeta." },
        { "Padrão", "Default", "Estándar" },
        { "Mínima", "Lowest", "Mínima" },
        { "Média", "Medium", "Media" },
        { "Alta", "High", "Alta" },
        { "Máxima", "Highest", "Máxima" },
        { "Volume", "Volume", "Volumen" },
        { "Volume geral do jogo.", "The game's overall volume.", "Volumen general del juego." },
        { "Silenciar em segundo plano", "Mute in background", "Silenciar en segundo plano" },
        { "Corta o som quando outra janela está na frente.", "No sound while another window is in front.", "Corta el sonido cuando otra ventana está delante." },
        { "Não", "No", "No" },
        { "Sim", "Yes", "Sí" },
        { "Som quando o jogo fica lento", "Sound when the game is slow", "Sonido cuando el juego va lento" },
        { "Contínuo desacelera o som sem falhas. Direto pode ter cortes.", "Continuous slows the sound without gaps. Direct may have gaps.", "Continuo ralentiza el sonido sin fallos. Directo puede tener cortes." },
        { "Contínuo", "Continuous", "Continuo" },
        { "Direto", "Direct", "Directo" },
        { "Ícones dos botões", "Button icons", "Iconos de los botones" },
        { "Automático acompanha o último controle ou teclado usado. Funciona no renderizador PCSX2 da versão Nativa.", "Automatic follows the last gamepad or keyboard used. Works with the PCSX2 renderer of the Native version.", "Automático sigue el último mando o teclado usado. Funciona con el renderizador PCSX2 de la versión Nativa." },
        { "Automático", "Automatic", "Automático" },
        { "Teclado", "Keyboard", "Teclado" },
        { "Gráficos", "Graphics", "Gráficos" },
        { "Áudio e controles", "Audio and controls", "Audio y controles" },
        { "Leve", "Light", "Ligero" },
        { "Ultra", "Ultra", "Ultra" },
        { "Perfil aplicado. As opções são salvas ao clicar em Jogar ou Salvar.", "Profile applied. The options are saved by Play or Save.", "Perfil aplicado. Las opciones se guardan con Jugar o Guardar." },
        { "Controles\nControle Xbox ou PlayStation é reconhecido automaticamente. Troque as teclas da luta no botão abaixo ou em OPÇÕES > CONTROLES no jogo.\nNos menus elas são sempre setas ou WASD, Enter e Esc ou Backspace.\n\nF1 menu   F5 salvar rápido   F8 carregar rápido   F9 marcar problema   F11 tela cheia\nF7 capturar os ícones de botão da tela atual", "Controls\nXbox and PlayStation gamepads are found by themselves. Change the fight keys with the button below or in OPTIONS > BUTTON CONFIG.\nIn the menus they are always arrows or WASD, Enter, and Esc or Backspace.\n\nF1 menu   F5 quick save   F8 quick load   F9 mark a problem   F11 fullscreen\nF7 capture the button icons of this screen", "Controles\nLos mandos Xbox y PlayStation se reconocen solos. Cambia las teclas del combate con el botón de abajo o en OPTIONS > BUTTON CONFIG.\nEn los menús son siempre flechas o WASD, Enter y Esc o Retroceso.\n\nF1 menú   F5 guardado rápido   F8 carga rápida   F9 marcar problema   F11 pantalla completa\nF7 capturar los iconos de esta pantalla" },
        { "Configurar teclas", "Set up keys", "Configurar teclas" },
        { "Pasta de saves", "Saves folder", "Carpeta de guardados" },
        { "Pasta de logs", "Logs folder", "Carpeta de logs" },
        { "JOGAR", "PLAY", "JUGAR" },
        { "Salvar", "Save", "Guardar" },
        { "Opções salvas.", "Options saved.", "Opciones guardadas." },
        { "Sair", "Exit", "Salir" },
        { "EM JOGO", "PLAYING", "EN JUEGO" },
        { "Enter inicia o jogo. Passe o mouse sobre uma opção para ver o que ela faz.", "Enter starts the game. Point at an option to see what it does.", "Enter inicia el juego. Pasa el ratón sobre una opción para ver qué hace." },
        { "Jogo iniciado. O primeiro carregamento pode levar alguns segundos.", "Game started. The first load may take a few seconds.", "Juego iniciado. La primera carga puede tardar unos segundos." },
        { "O arquivo de teclas é criado na primeira vez que o jogo abre.", "The key file is made when the game first opens.", "El archivo de teclas se crea la primera vez que se abre el juego." },
        { "Essa pasta é criada na primeira vez que o jogo abre.", "This folder is made when the game first opens.", "Esta carpeta se crea la primera vez que se abre el juego." },
        { "O jogo fechou logo ao abrir. Se não foi você, veja a Pasta de logs.", "The game closed right after opening. If that was not you, see the Logs folder.", "El juego se cerró al abrir. Si no fuiste tú, mira la Carpeta de logs." },
        { "não encontrado", "not found", "no encontrado" },
        { "Teclas salvas.", "Keys saved.", "Teclas guardadas." },
        { "Teclas e botões", "Keys and buttons", "Teclas y botones" }, { "Estas teclas valem na luta.", "These keys work in the fight.", "Estas teclas valen en el combate." }, { "Cancelar", "Cancel", "Cancelar" },
        { "Clique em um lugar e aperte a nova tecla. Botão direito limpa.", "Click a place and press the new key. Right click clears it.", "Haz clic en un lugar y pulsa la nueva tecla. El botón derecho limpia." },
        { "{0}: aperte a tecla ou o botão do mouse. Esc cancela.", "{0}: press the key or mouse button. Esc cancels.", "{0}: pulsa la tecla o el botón del ratón. Esc cancela." },
        { "Essa tecla não pode ser usada aqui.", "This key cannot be used here.", "Esa tecla no se puede usar aquí." }, { "{0} já tem função no programa. Escolha outra tecla.", "{0} belongs to the program. Choose another key.", "{0} ya la usa el programa. Elige otra tecla." },
        { "{0} ficou sem essa tecla.", "{0} lost that key.", "{0} se quedó sin esa tecla." }, { "{0} recebeu a tecla antiga.", "{0} got the old key.", "{0} recibió la tecla anterior." }, { "{0} recebeu o botão antigo.", "{0} got the old button.", "{0} recibió el botón anterior." },
        { "limpo.", "cleared.", "vacío." }, { "Nada mudou.", "Nothing changed.", "Nada cambió." }, { "Teclas e botões originais de volta. Clique em Salvar para valer.", "The original keys and buttons are back. Click Save to keep them.", "Teclas y botones originales. Haz clic en Guardar para aplicarlos." },
        { "aperte...", "press...", "pulsa..." }, { "NOS MENUS (FIXAS)", "IN THE MENUS (FIXED)", "EN LOS MENÚS (FIJAS)" }, { "mover", "move", "mover" }, { "escolher", "select", "elegir" }, { "voltar", "back", "volver" },
        { "MOVIMENTO", "MOVEMENT", "MOVIMIENTO" }, { "OUTROS COMANDOS", "OTHERS", "OTROS" }, { "GOLPES", "ATTACKS", "GOLPES" }, { "COMBOS E ESQUIVA", "COMBOS AND DODGE", "COMBOS Y ESQUIVA" },
        { "SETAS", "ARROWS", "FLECHAS" }, { "ANDAR", "WALK", "ANDAR" }, { "TECLA 1", "KEY 1", "TECLA 1" }, { "TECLA 2", "KEY 2", "TECLA 2" }, { "CONTROLE", "GAMEPAD", "MANDO" },
        { "Cima", "Up", "Arriba" }, { "Baixo", "Down", "Abajo" }, { "Esquerda", "Left", "Izquierda" }, { "Direita", "Right", "Derecha" }, { "Provocação", "Provocation", "Provocación" }, { "Aparar (Sabaki)", "Deflect (Sabaki)", "Desviar (Sabaki)" },
        { "Pausa", "Pause", "Pausa" }, { "Modo foto", "Photo mode", "Modo foto" }, { "Soco fraco", "Light punch", "Puño débil" }, { "Soco forte", "Strong punch", "Puño fuerte" }, { "Chute fraco", "Light kick", "Patada débil" }, { "Chute forte", "Strong kick", "Patada fuerte" },
        { "Soco + chute fracos", "Light punch + kick", "Débiles juntos" }, { "Soco + chute fortes", "Strong punch + kick", "Fuertes juntos" }, { "Esquiva (fundo)", "Side step (back)", "Esquiva (fondo)" }, { "Esquiva (frente)", "Side step (front)", "Esquiva (frente)" },
        { "Idioma", "Language", "Idioma" },
        { "Idioma do launcher e do jogo: textos, menus e legendas. As vozes mudam em OPÇÕES DE JOGO.", "Language of the launcher and the game: texts, menus and subtitles. Voices change in GAME OPTIONS.", "Idioma del launcher y del juego: textos y subtítulos. Las voces cambian en GAME OPTIONS." },
        { "Quadros por segundo", "Frame rate", "Fotogramas por segundo" },
        { "120 calcula uma imagem entre cada duas do jogo. Experimental: precisa de Direct3D 12 e monitor de 120 Hz ou mais.", "120 works out a picture between every two of the game. Experimental: needs Direct3D 12 and a monitor of 120 Hz or more.", "120 calcula una imagen entre cada dos del juego. Experimental: necesita Direct3D 12 y un monitor de 120 Hz o más." },
        { "120 (experimental)", "120 (experimental)", "120 (experimental)" },
        { "A imagem .chd não pôde ser aberta. O registro tem os detalhes.", "The .chd image could not be opened. The log has the details.", "No se pudo abrir la imagen .chd. El registro tiene los detalles." },
        { "Preparar shaders", "Prepare shaders", "Preparar shaders" },
        { "Parar", "Stop", "Parar" },
        { "O jogo luta sozinho, sem janela e sem som, em todos os cenários para compilar os shaders antes de você jogar.", "The game fights by itself, with no window and no sound, on every stage, to compile the shaders before you play.", "El juego lucha solo, sin ventana ni sonido, en todos los escenarios para compilar los shaders antes de jugar." },
        { "Preparando shaders: abrindo o jogo...", "Preparing shaders: opening the game...", "Preparando shaders: abriendo el juego..." },
        { "Preparando shaders: luta {0} de {1}. Pode deixar rodando.", "Preparing shaders: fight {0} of {1}. You can leave it running.", "Preparando shaders: combate {0} de {1}. Puedes dejarlo en marcha." },
        { "Shaders prontos. Bom jogo!", "Shaders ready. Do it again after a new video card, driver or graphics options.", "Shaders listos. Repítelo si cambias de tarjeta, controlador u opciones gráficas." },
        { "Compilação interrompida. O que já foi feito continua valendo.", "Stopped. What was done already still counts.", "Preparación interrumpida. Lo ya hecho sigue valiendo." },
        { "A compilação parou com erro. Veja a Pasta de logs em Configurações.", "The preparation stopped with an error. See the Logs folder.", "La preparación paró con un error. Mira la Carpeta de logs." },
        { "Isto precisa da versão Nativa com o renderizador PCSX2.", "This needs the Native version with the PCSX2 renderer.", "Esto necesita la versión Nativa con el renderizador PCSX2." }
    };
    public static string T(string s)
    {
        if (Language == "pt" || s == null) return s;
        for (int i = 0; i < All.GetLength(0); i++) if (All[i, 0] == s) return All[i, Language == "es" ? 2 : 1];
        if (s.StartsWith("Janela ")) return (Language == "es" ? "Ventana " : "Window ") + s.Substring(7);
        return s;
    }
    public static string Default()
    {
        return "en";   // a pessoa troca no botão do canto
    }
}

class IniFile
{
    static readonly Encoding Latin1 = Encoding.GetEncoding(28591);  // cada byte volta como era
    readonly string path;
    public IniFile(string p) { path = p; }

    static string Squash(string s) { return Regex.Replace(s.ToLowerInvariant(), "[^a-z0-9]", ""); }

    static int Find(List<string> rows, string name)
    {
        for (int i = rows.Count - 1; i >= 0; i--)
        {
            string t = rows[i].Trim();
            int eq = t.IndexOf('=');
            if (eq > 0 && t[0] != '#' && t[0] != ';' && Squash(t.Substring(0, eq)) == Squash(name)) return i;
        }
        return -1;
    }

    List<string> Read()
    {
        if (!File.Exists(path)) return new List<string>();
        return new List<string>(File.ReadAllText(path, Latin1).Split('\n'));
    }

    public string Get(string name, string fallback)
    {
        List<string> rows = Read();
        int i = Find(rows, name);
        if (i < 0) return fallback;
        string v = rows[i].Substring(rows[i].IndexOf('=') + 1);
        int hash = v.IndexOf(" #");
        if (hash >= 0) v = v.Substring(0, hash);
        return v.Trim().ToLowerInvariant();
    }

    public void Set(IDictionary<string, string> values, string headerIfNew)
    {
        bool isNew = !File.Exists(path);
        List<string> rows = Read();
        if (isNew) { rows.Add(headerIfNew); rows.Add(""); }
        string before = string.Join("\n", rows.ToArray());
        foreach (KeyValuePair<string, string> kv in values)
        {
            string line = kv.Key + " = " + kv.Value;
            int i = Find(rows, kv.Key);
            if (i >= 0) rows[i] = line + (rows[i].EndsWith("\r") ? "\r" : "");
            else if (rows.Count > 0 && rows[rows.Count - 1].Trim() == "") rows.Insert(rows.Count - 1, line);
            else { rows.Add(line); rows.Add(""); }
        }
        string after = string.Join("\n", rows.ToArray());
        if (!isNew && after == before) return;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string temp = path + ".tmp";
        File.WriteAllText(temp, after, Latin1);
        if (isNew) File.Move(temp, path); else File.Replace(temp, path, null);
    }
}

// Uma das duas formas do jogo: a pasta do projeto ("nativa") ou o arquivo único.
class GameVersion
{
    public string Id, Title, Exe, Arguments, WorkDir, SaveDir, Problem;
    public bool WideBuiltIn, NoDisc;   // NoDisc: a ISO saiu do lugar
    public string Root, Source = "", Disc_ = "";
    public string KeysPath { get { return Path.Combine(SaveDir, "keys.ini"); } }
}

static class Finder
{
    public const string Name = "The-King-of-Fighters-2006";

    static string Json(string text, string key)
    {
        Match m = Regex.Match(text, "\"" + key + "\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\"");
        if (!m.Success) return "";
        return Regex.Replace(m.Groups[1].Value, @"\\(u[0-9a-fA-F]{4}|.)", delegate(Match e)
        {
            string c = e.Groups[1].Value;
            if (c.Length == 5) return ((char)Convert.ToInt32(c.Substring(1), 16)).ToString();
            return c == "n" ? "\n" : c == "t" ? "\t" : c;
        });
    }

    static string Full(string root, string p) { return Path.IsPathRooted(p) ? p : Path.Combine(root, p); }

    public static List<GameVersion> All(string start)
    {
        List<GameVersion> found = new List<GameVersion>();
        for (DirectoryInfo d = new DirectoryInfo(start); d != null; d = d.Parent)
        {
            if (!d.Exists) continue;
            string game = Path.Combine(Path.Combine(d.FullName, "games"), Name);
            string json = Path.Combine(game, "app.json");
            if (!File.Exists(json)) continue;
            string text = File.ReadAllText(json, Encoding.UTF8);
            GameVersion v = new GameVersion();
            v.Id = "nativa"; v.Title = "Nativa (com patches)"; v.Root = d.FullName;
            v.Exe = Path.Combine(d.FullName, "build\\native-" + Name + "\\ps2run.exe");
            v.WorkDir = v.SaveDir = game;
            v.Source = Json(text, "source");
            string elf = Full(d.FullName, Json(text, "elf")), iso = Json(text, "iso"), patches = Json(text, "patches");
            if (iso != "") iso = Full(d.FullName, iso);
            v.Disc_ = iso;
            v.WideBuiltIn = Json(text, "widescreen") == "1";
            v.Arguments = "\"" + elf + "\" --disc \"" + iso + "\" --window";
            if (v.WideBuiltIn) v.Arguments += " --widescreen";
            if (patches != "") v.Arguments += " --patches \"" + Full(d.FullName, patches) + "\"";
            v.Arguments += " --memcard \"" + Path.Combine(game, Name + ".ps2") + "\"";
            if (!File.Exists(v.Exe) || !File.Exists(elf)) v.Problem = "O jogo não está compilado. Abra o Start.cmd e clique em Build.";
            else if (!File.Exists(iso)) { v.NoDisc = true; v.Problem = iso; }
            found.Add(v);
            break;
        }
        string single = Path.Combine(start, Name + ".exe");
        if (File.Exists(single))
        {
            GameVersion v = new GameVersion();
            v.Id = "unico"; v.Title = "Arquivo único";
            v.Exe = single; v.Arguments = "--window"; v.WorkDir = start; v.SaveDir = Path.Combine(start, "saves");
            found.Add(v);
        }
        return found;
    }
}

// A placa de vídeo principal e a versão do driver dela, lidas do registro.
static class Driver
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct DISPLAY_DEVICE { public int Size; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Text; public int Flags; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key; }
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplayDevices(string device, int number, ref DISPLAY_DEVICE d, int flags);

    public static string Read()
    {
        try
        {
            DISPLAY_DEVICE d = new DISPLAY_DEVICE(); d.Size = Marshal.SizeOf(typeof(DISPLAY_DEVICE));
            for (int i = 0; EnumDisplayDevices(null, i, ref d, 0); i++)
            {
                const string root = "\\Registry\\Machine\\";
                if ((d.Flags & 4) != 0 && d.Key != null && d.Key.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                    using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(d.Key.Substring(root.Length)))
                    { string v = k == null ? null : k.GetValue("DriverVersion") as string; if (!string.IsNullOrEmpty(v)) return d.Text.Trim() + "  " + v.Trim(); }
                d.Size = Marshal.SizeOf(typeof(DISPLAY_DEVICE));
            }
        }
        catch { }
        return "";
    }
}

class LauncherForm : Form
{
    readonly string home;
    List<GameVersion> versions;
    readonly IniFile own;
    readonly string ownPath, driver;
    readonly Selector version, renderer, scale, api, vsync, screen, wide, look, text2d, blend, volume, mute, slow, prompts, frames, voices;
    readonly Selector[] general, video, audio;
    readonly Page[] pages;
    readonly NavButton[] tabs;
    readonly ArtLabel[] hints = new ArtLabel[4];
    readonly ArtLabel status = new ArtLabel(), shaderState = new ArtLabel();
    readonly ProgressLine line = new ProgressLine();
    readonly PlayButton play = new PlayButton();
    readonly LanguageButton language = new LanguageButton();
    readonly Timer watch = new Timer();
    int open = -1;           // a página aberta; -1: só a imagem
    string speech = Words.Language, idle;
    Process game;
    DateTime started;
    bool sized, warming, stopped, dirty;
    public bool Again;       // reabrir com o outro idioma
    static Point? where;     // no mesmo lugar
    readonly FlatButton warm;
    string progress;
    Dictionary<string, string> fresh;   // opções gravadas num keys.ini novo: o jogo refaz esse arquivo ao abrir e só mantém o renderizador

    static string[] A(params string[] s) { return s; }

    public LauncherForm(string folder)
    {
        home = folder;
        versions = Finder.All(home);
        ownPath = Path.Combine(home, "launcher.ini");
        own = new IniFile(ownPath);
        speech = Words.Language = own.Get("idioma", Words.Default());
        driver = Driver.Read();

        Text = "The King of Fighters 2006 Recomp  v" + Kit.Version;
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(Theme.S(Scene.W), Theme.S(Scene.H));
        FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
        if (where != null) { StartPosition = FormStartPosition.Manual; Location = where.Value; }
        BackColor = Theme.Back; ForeColor = Theme.Ink; DoubleBuffered = true; KeyPreview = true; Font = Theme.Font(14, false);
        Theme.DarkTitle(this);
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        List<string> ids = new List<string>(), titles = new List<string>();
        foreach (GameVersion v in versions) { ids.Add(v.Id); titles.Add(v.Title); }
        bool one = ids.Count == 1;
        if (ids.Count == 0) { ids.Add(""); titles.Add("não encontrado"); }
        version = new Selector("Versão do jogo", "Nativa usa a ISO e os patches da compilação. Arquivo único dispensa a ISO, mas não tem patches. Cada uma tem seus próprios saves e opções.", ids.ToArray(), titles.ToArray());
        renderer = new Selector("Renderizador", "PCSX2 é muito mais rápido e aceita resoluções maiores. Clássico é o original do projeto: use se algo aparecer errado.", A("pcsx2", "classic"), A("PCSX2 (rápido)", "Clássico"));
        scale = new Selector("Resolução interna", "", A("1", "2", "3", "4", "5", "6", "7", "8"), A("1x (original do PS2)", "2x (~720p)", "3x (~1080p)", "4x (~1440p)", "5x", "6x (~4K)", "7x", "8x"));
        api = new Selector("API gráfica", "Automática costuma ser a melhor. Troque só se o jogo não abrir ou piscar.", A("auto", "d3d12", "vulkan", "d3d11"), A("Automática", "Direct3D 12", "Vulkan", "Direct3D 11"));
        vsync = new Selector("Sincronização vertical", "Mailbox evita cortes na imagem sem segurar o jogo. V-Sync espera o monitor. Desligada tem a menor espera, mas pode cortar a imagem.", A("mailbox", "fifo", "immediate"), A("Mailbox (recomendado)", "V-Sync", "Desligada"));
        List<string> sk = new List<string>(A("full", "auto")), sn = new List<string>(A("Tela cheia", "Janela padrão"));
        Rectangle area = Screen.PrimaryScreen.Bounds;
        foreach (int h in new int[] { 720, 900, 1080, 1440, 2160 })
            if (h < area.Height && h * 16 / 9 < area.Width) { sk.Add((h * 16 / 9) + "x" + h); sn.Add("Janela " + (h * 16 / 9) + " x " + h); }
        string chosen = own.Get("tela", "full");   // um tamanho escolhido dentro do jogo
        if (Regex.IsMatch(chosen, @"^\d+x\d+$") && !sk.Contains(chosen)) { sk.Add(chosen); sn.Add("Janela " + chosen.Replace("x", " x ")); }
        screen = new Selector("Modo de tela", "Tela cheia usa a resolução da área de trabalho. F11 alterna durante o jogo.", sk.ToArray(), sn.ToArray());
        wide = new Selector("Proporção", "Nesta versão não há patch de widescreen: 16:9 apenas estica a imagem.", A("off", "on"), A("4:3 (original)", "16:9 (esticado)"));
        look = new Selector("Filtro de imagem", "Como a imagem é ampliada para a janela. F2 alterna durante o jogo.", A("sharp_edges", "sharp", "crisp", "crisp_edges", "soft", "soft_edges"), A("Nítido + suavização", "Nítido", "Pixels", "Pixels + suavização", "Suave (TV antiga)", "Suave + suavização"));
        text2d = new Selector("Textos e menus", "Filtro dos elementos 2D quando a resolução interna é maior que 1x.", A("sharp", "sharpest", "soft"), A("Nítido", "Mais nítido", "Suave"));
        blend = new Selector("Precisão de efeitos", "Precisão das transparências. Aumente só se houver efeitos errados: níveis altos pesam mais na placa de vídeo.", A("", "0", "2", "3", "5"), A("Padrão", "Mínima", "Média", "Alta", "Máxima"));
        List<string> vk = new List<string>(), vn = new List<string>();
        for (int i = 0; i <= 100; i += 5) { vk.Add(i.ToString()); vn.Add(i + "%"); }
        volume = new Selector("Volume", "Volume geral do jogo.", vk.ToArray(), vn.ToArray());
        mute = new Selector("Silenciar em segundo plano", "Corta o som quando outra janela está na frente.", A("off", "on"), A("Não", "Sim"));
        slow = new Selector("Som quando o jogo fica lento", "Contínuo desacelera o som sem falhas. Direto pode ter cortes.", A("stretched", "as_it_comes"), A("Contínuo", "Direto"));

        prompts = new Selector("Ícones dos botões", "Automático acompanha o último controle ou teclado usado. Funciona no renderizador PCSX2 da versão Nativa.", A("auto", "keyboard", "xbox", "playstation"), A("Automático", "Teclado", "Xbox", "PlayStation"));

        voices = new Selector("Dublagem", "Vozes dos personagens e do narrador. Dá para trocar também dentro do jogo, em OPÇÕES DE SOM.", A("en", "jp"), A("Inglês", "Japonês"));
        frames = new Selector("Quadros por segundo", "120 calcula uma imagem entre cada duas do jogo. Experimental: precisa de Direct3D 12 e monitor de 120 Hz ou mais.", A("60", "120"), A("60", "120 (experimental)"));
        general = new Selector[] { version, screen, wide, frames, vsync, prompts };
        video = new Selector[] { renderer, scale, api, blend, look, text2d };
        audio = new Selector[] { voices, volume, mute, slow };

        // a barra de cima, encostada à direita como na arte
        tabs = new NavButton[] { new NavButton("gear", "CONFIGURAÇÕES"), new NavButton("sliders", "GRÁFICOS"), new NavButton("phones", "ÁUDIO E CONTROLES"), new NavButton("spark", "COMPILAR SHADERS") };
        int total = 0; foreach (NavButton t in tabs) total += t.Wanted;
        Rectangle bar = new Rectangle(Theme.S(1164) - Math.Max(total, Theme.S(642)), Theme.S(26), Math.Max(total, Theme.S(642)), Theme.S(42));
        Scene.Paint(ClientSize, bar);
        int left = bar.X, more = (bar.Width - total) / tabs.Length;
        for (int i = 0; i < tabs.Length; i++)
        {
            int me = i; NavButton t = tabs[i]; t.First = i == 0;
            t.SetBounds(left + 1, bar.Y + 1, (i == tabs.Length - 1 ? bar.Right - left : t.Wanted + more) - 2, bar.Height - 2); left += t.Wanted + more;
            t.Click += delegate { Open(open == me ? -1 : me); }; Controls.Add(t);
        }

        pages = new Page[] { new Page("CONFIGURAÇÕES"), new Page("GRÁFICOS"), new Page("ÁUDIO E CONTROLES"), new Page("COMPILAR SHADERS") };
        for (int i = 0; i < pages.Length; i++)
        {
            CloseButton x = new CloseButton(); x.Bounds = Theme.R(508, 12, 34, 34); x.AccessibleName = Words.T("Fechar"); x.Click += delegate { Open(-1); }; x.TabIndex = 90;
            hints[i] = new ArtLabel(); hints[i].Font = Theme.Font(14, false); hints[i].Low = true; hints[i].Bounds = Theme.R(22, 410, 516, 74);
            pages[i].Controls.Add(x); pages[i].Controls.Add(hints[i]); Controls.Add(pages[i]);
        }
        hints[2].Bounds = Theme.R(22, 442, 516, 46);
        Fill(pages[0], general, 66, 44); Fill(pages[1], video, 112, 44); Fill(pages[2], audio, 66, 44);

        double px = 22;
        foreach (string[] preset in new string[][] { A("Leve", "1"), A("Alta", "3"), A("Ultra", "6") })
        {
            string s = preset[1];
            FlatButton b = Place(1, new FlatButton(preset[0], 14.5, false), px, 66, 165, 36); px += 175.5;
            b.Click += delegate { Preset(s); dirty = true; Hint("Perfil aplicado."); };
        }
        FlatButton saves = Place(0, new FlatButton("Pasta de saves", 14.5, false), 22, 344, 253, 40), logs = Place(0, new FlatButton("Pasta de logs", 14.5, false), 285, 344, 253, 40);
        saves.Click += delegate { OpenPlace("saves"); }; logs.Click += delegate { OpenPlace("logs"); };
        FlatButton keySetup = Place(2, new FlatButton("Configurar teclas e botões", 16, true), 22, 254, 516, 44);
        keySetup.Click += delegate { OpenPlace("keys"); };
        ArtLabel about = new ArtLabel(); about.Font = Theme.Font(14, false); about.Bounds = Theme.R(22, 312, 516, 124); pages[2].Controls.Add(about);
        about.Text = Words.T("Controle Xbox ou PlayStation é reconhecido automaticamente.\nNos menus as teclas são sempre setas ou WASD, Enter e Esc ou Backspace.\n\nF1  menu rápido\nF5  salvar rápido     F8  carregar rápido\nF9  marcar problema     F11  tela cheia");

        ArtLabel why = new ArtLabel(); why.Font = Theme.Font(15, false); why.Color = Theme.Ink; why.Bounds = Theme.R(22, 72, 516, 150); pages[3].Controls.Add(why);
        why.Text = Words.T("Compilar os shaders antes de jogar evita travadinhas durante as lutas.\n\nO jogo luta sozinho, sem janela e sem som, em todos os cenários. Pode levar vários minutos, e você pode parar quando quiser: o que já foi feito continua valendo.");
        shaderState.Font = Theme.Font(14, false); shaderState.Bounds = Theme.R(22, 236, 516, 66); pages[3].Controls.Add(shaderState);
        line.Bounds = Theme.R(22, 318, 516, 14); pages[3].Controls.Add(line);
        warm = Place(3, new FlatButton("Compilar agora", 16, true), 22, 352, 516, 46);
        warm.Click += delegate { if (warming) StopWarm(); else StartWarm(); };

        play.Text = Words.T("JOGAR"); play.Bounds = Theme.R(28, 656, 380, 84); play.Click += delegate { Play(); }; Controls.Add(play);
        idle = Words.T("Recompilação nativa de PS2   |   Aperte JOGAR para começar");
        status.Font = Theme.Font(14, false); status.Shadow = true; status.Color = Color.FromArgb(196, 200, 212); status.Bounds = Theme.R(33, 743, 960, 40); Controls.Add(status);

        language.Text = speech == "pt" ? "PT-BR" : speech.ToUpperInvariant(); language.Bounds = Theme.R(1041, 720, 122, 42); language.AccessibleName = Words.T("Idioma"); Controls.Add(language);
        language.Click += delegate { Languages(); };
        AcceptButton = play;

        foreach (Selector s in All())
        {
            Selector me = s;
            s.GotFocus += delegate { if (open >= 0) hints[open].Text = me.Hint; };
            s.Changed += delegate { dirty = true; };
        }
        version.Changed += delegate { string v = version.Value; LoadValues(); version.Value = v; };
        renderer.Changed += delegate { Refresh_(); };
        FormClosing += delegate { if (warming) StopWarm(); if (dirty && game == null) Save(); where = Location; };
        watch.Interval = 400; watch.Tick += delegate { Watch(); };

        version.Value = own.Get("versao", ids[0]); if (one) version.Lock(titles[0]);
        LoadValues(); ShaderState();
        if (versions.Count == 0) { play.Enabled = false; Say("Jogo não encontrado. Deixe o launcher na pasta do " + Finder.Name + ".exe ou dentro da pasta do projeto."); }
        else Say("");
        Shown += delegate { play.Focus(); BeginInvoke((MethodInvoker)AskShaders); };
    }

    void Open(int page)
    {
        if (page == open) return;
        if (open >= 0 && dirty && game == null && Save()) dirty = false;
        if (page >= 0) { pages[page].Visible = true; pages[page].BringToFront(); hints[page].Text = ""; }
        for (int i = 0; i < pages.Length; i++) { if (i != page) pages[i].Visible = false; tabs[i].On = i == page; tabs[i].Invalidate(); }
        open = page;
        if (page < 0) play.Focus(); else if (page == 3) { ShaderState(); warm.Focus(); }
    }

    protected override bool ProcessCmdKey(ref Message m, Keys k)
    {
        if (k == Keys.Escape && open >= 0) { Open(-1); return true; }
        return base.ProcessCmdKey(ref m, k);
    }

    void Languages()
    {
        ContextMenuStrip m = new ContextMenuStrip(); m.Font = Theme.Font(15, false); m.BackColor = Theme.Panel; m.ForeColor = Theme.Ink; m.ShowImageMargin = false; m.Renderer = new ToolStripProfessionalRenderer(new DarkMenu());
        foreach (string[] l in new string[][] { A("pt", "Português (Brasil)"), A("en", "English"), A("es", "Español") })
        {
            string code = l[0]; ToolStripMenuItem item = new ToolStripMenuItem(l[1]); item.ForeColor = code == speech ? Theme.Gold : Theme.Ink; item.Padding = new Padding(0, Theme.S(4), 0, Theme.S(4));
            item.Click += delegate { if (code == speech || game != null) return; speech = code; if (Save()) { dirty = false; Again = true; Close(); } };
            m.Items.Add(item);
        }
        m.Show(language, new Point(language.Width, -Theme.S(4)), ToolStripDropDownDirection.AboveLeft);
    }

    // Na primeira vez, e quando o driver de vídeo muda, pergunta se é para compilar. Uma pergunta por driver.
    void AskShaders()
    {
        if (driver == "" || !CanWarm()) return;
        string seen = own.Get("driver_perguntado", "");
        if (seen == driver.ToLowerInvariant()) return;
        Remember("driver_perguntado");
        string text = seen == "" ? "Deseja compilar os shaders agora? Isso evita travadinhas durante as lutas.\n\nPode levar vários minutos e dá para parar quando quiser. Você também pode fazer isso depois, em COMPILAR SHADERS."
                                 : "O driver de vídeo mudou desde a última vez, e os shaders precisam ser compilados de novo. Deseja fazer isso agora?\n\nPode levar vários minutos e dá para parar quando quiser.";
        using (AskForm f = new AskForm(Words.T("COMPILAR SHADERS"), Words.T(text), "Compilar agora", "Agora não"))
            if (f.ShowDialog(this) == DialogResult.Yes) { Open(3); StartWarm(); }
    }

    void Remember(string name)
    {
        Dictionary<string, string> o = new Dictionary<string, string>(); o[name] = driver;
        try { own.Set(o, "# Opcoes do launcher (as demais ficam no keys.ini de cada versao)"); } catch { }
    }

    bool CanWarm()
    {
        GameVersion v = Current;
        return v != null && v.Problem == null && renderer.Value == "pcsx2" && File.Exists(Path.Combine(Path.Combine(Path.Combine(v.SaveDir, "prompts"), "ui"), "ui.bin"));
    }

    void ShaderState()
    {
        string done = own.Get("driver_shaders", "");
        shaderState.Text = (driver == "" ? "" : Words.T("Placa de vídeo:") + " " + driver + "\n") +
            Words.T(warming ? "Compilando..." : done == "" ? "Os shaders ainda não foram compilados por completo." : done == driver.ToLowerInvariant() ? "Shaders já compilados para este driver." : "O driver mudou: vale a pena compilar de novo.");
        shaderState.Color = !warming && done != "" && done == driver.ToLowerInvariant() ? Color.FromArgb(140, 226, 160) : Theme.Dim; shaderState.Invalidate();
    }

    void Hint(string s) { if (open >= 0) hints[open].Text = Words.T(s); }

    T_ Place<T_>(int page, T_ c, double x, double y, double w, double h) where T_ : Control { c.Bounds = Theme.R(x, y, w, h); pages[page].Controls.Add(c); return c; }

    IEnumerable<Selector> All() { foreach (Selector[] g in new Selector[][] { general, video, audio }) foreach (Selector s in g) yield return s; }

    static void Fill(Panel p, Selector[] rows, double y, double step)
    {
        foreach (Selector s in rows) { s.Bounds = Theme.R(22, y, 516, step - 6); p.Controls.Add(s); y += step; }
    }

    void Say(string s) { status.Text = s == "" ? idle : Words.T(s); }

    GameVersion Current { get { foreach (GameVersion v in versions) if (v.Id == version.Value) return v; return null; } }

    void Preset(string s) { renderer.Value = "pcsx2"; scale.Value = s; vsync.Value = "mailbox"; api.Value = "auto"; blend.Value = ""; Refresh_(); }

    void LoadValues()
    {
        GameVersion v = Current;
        if (v == null) return;
        IniFile k = new IniFile(v.KeysPath);
        // Primeira vez nesta versão: sugere o perfil Alta. Depois vale o que está no keys.ini, inclusive o que mudou pelo F1.
        bool first = own.Get("pronto_" + v.Id, "") == "";
        renderer.Value = first ? "pcsx2" : k.Get("renderer", "classic");
        scale.Value = first ? "3" : k.Get("scale", "1");
        look.Value = "sharp_edges"; look.Value = k.Get("look", "sharp_edges").Replace(' ', '_');
        text2d.Value = "sharp"; text2d.Value = k.Get("sharp_2d", "sharp");
        wide.Value = "off"; wide.Value = k.Get("widescreen", "off");
        int vol; if (!int.TryParse(k.Get("volume", "100").TrimEnd('%', ' '), out vol)) vol = 100;
        volume.Value = ((int)Math.Round(vol / 5.0) * 5).ToString();
        mute.Value = k.Get("mute_in_background", "off");
        slow.Value = k.Get("sound_when_slow", "stretched");
        screen.Value = own.Get("tela", "full");
        vsync.Value = own.Get("vsync", "mailbox");
        api.Value = own.Get("api", "auto");
        blend.Value = own.Get("efeitos", "");
        prompts.Value = own.Get("icones", "auto");
        frames.Value = own.Get("quadros", "60");
        voices.Value = own.Get("vozes", "en");
        Refresh_();
    }

    // O que o renderizador e a versão escolhidos não usam aparece apagado, para nenhuma opção fingir que funciona.
    void Refresh_()
    {
        GameVersion v = Current;
        bool pc = renderer.Value == "pcsx2";
        if (!pc && int.Parse(scale.Value) > 4) scale.Value = "4";
        scale.Hint = Words.T(pc ? "Nitidez dos gráficos 3D. 3x combina com monitor 1080p, 4x com 1440p e 6x com 4K."
                        : "No renderizador Clássico o máximo é 4x, e ele fica bem mais pesado a cada nível.");
        look.Lock(pc ? "só no Clássico" : null);
        text2d.Lock(pc ? "só no Clássico" : null);
        prompts.Lock(pc ? null : "só no PCSX2");
        blend.Lock(pc ? null : "só no PCSX2");
        frames.Lock(pc ? null : "só no PCSX2");
        voices.Lock(!pc ? "só no PCSX2" : v != null && v.Id != "nativa" ? "só na Nativa" : null);
        wide.Lock(v != null && v.WideBuiltIn ? "16:9 (patch do jogo)" : null);
        string old = api.Value;
        if (!pc && old == "d3d11") api.Value = "auto";
        if (open >= 0 && scale.Focused) hints[open].Text = scale.Hint;
    }

    bool Save()
    {
        GameVersion v = Current;
        if (v == null) return false;
        Refresh_();
        Dictionary<string, string> k = new Dictionary<string, string>();
        k["renderer"] = renderer.Value; k["scale"] = scale.Value;
        if (look.Fixed == null) { k["look"] = look.Value; k["sharp_2d"] = text2d.Value; }
        if (wide.Fixed == null) k["widescreen"] = wide.Value;
        k["volume"] = volume.Value; k["mute_in_background"] = mute.Value; k["sound_when_slow"] = slow.Value;
        Dictionary<string, string> o = new Dictionary<string, string>();
        o["versao"] = v.Id; o["tela"] = screen.Value; o["vsync"] = vsync.Value; o["api"] = api.Value; o["efeitos"] = blend.Value; o["icones"] = prompts.Value; o["quadros"] = frames.Value; o["vozes"] = voices.Value; o["idioma"] = speech; o["pronto_" + v.Id] = "1";
        fresh = File.Exists(v.KeysPath) && new IniFile(v.KeysPath).Get("cross", null) != null ? null : k;
        try
        {
            // o jogo reconhece esta primeira linha e completa o arquivo com as teclas padrão
            new IniFile(v.KeysPath).Set(k, "# written by the app before the first start");
            own.Set(o, "# Opcoes do launcher (as demais ficam no keys.ini de cada versao)");
            return true;
        }
        catch (Exception e) { MessageBox.Show(this, "Não foi possível salvar as opções:\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
    }

    static void Env(ProcessStartInfo p, string name, string value)
    {
        if (value == "") p.EnvironmentVariables.Remove(name); else p.EnvironmentVariables[name] = value;
    }

    void Play() { Start(false); }

    // O jogo joga sozinho, escondido: cada cenário e cada lutador passa uma vez pela placa de vídeo, e o que ela compilou fica guardado.
    void StartWarm()
    {
        GameVersion v = Current;
        if (v == null || game != null) return;
        if (v.Problem == null && !CanWarm()) { Hint("Isto precisa da versão Nativa com o renderizador PCSX2."); return; }
        progress = Path.Combine(v.SaveDir, "preparo.txt");
        try { File.Delete(progress); } catch { }
        Start(true);
    }

    // A ISO saiu do lugar: pergunta onde ela está agora
    bool FindDisc(GameVersion v)
    {
        using (AskForm f = new AskForm(Words.T("IMAGEM DO DISCO"), Words.T("A imagem do disco não está mais em:") + "\n" + v.Problem, "Escolher .iso", "Cancelar")) if (f.ShowDialog(this) != DialogResult.Yes) return false;
        string iso = Kit.PickDisc(this, v.Problem); if (iso == null) return false;
        string p = Disc.Problem(iso); if (p != null) { MessageBox.Show(this, Words.T(p), Text, MessageBoxButtons.OK, MessageBoxIcon.Information); return false; }
        try { Kit.Move(v.Root, iso); } catch (Exception e) { MessageBox.Show(this, e.Message, Text); return false; }
        versions = Finder.All(home); return true;
    }

    void StopWarm() { stopped = true; try { if (game != null && !game.HasExited) game.Kill(); } catch { } }

    void Start(bool alone)
    {
        GameVersion v = Current;
        if (v == null || game != null) return;
        if (v.NoDisc && !FindDisc(v)) return;
        v = Current;
        if (v.Problem != null) { MessageBox.Show(this, v.Problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (!Save()) return;
        bool pc = renderer.Value == "pcsx2";
        bool full = screen.Value == "full" || Environment.GetEnvironmentVariable("RECOMPLAUNCHER_MODE") == "bigpicture";
        ProcessStartInfo p = new ProcessStartInfo(v.Exe, v.Arguments + (!alone && full ? " --fullscreen" : ""));
        p.WorkingDirectory = v.WorkDir; p.UseShellExecute = false; p.CreateNoWindow = true;
        Env(p, "PS2_GS", ""); Env(p, "PS2_SCALE", "");   // senão ganhariam do keys.ini
        Env(p, "PS2_WINDOW_TITLE", "The King of Fighters 2006");
        Env(p, "PS2_PRESENT_MODE", vsync.Value);
        Env(p, "PS2_GS_API", pc && api.Value != "auto" ? api.Value : "");
        Env(p, "PS2_GPU_BACKEND", !pc && api.Value != "auto" ? (api.Value == "d3d12" ? "dx12" : api.Value) : "");
        Env(p, "PS2_GS_BLEND", pc ? blend.Value : "");
        string pictures = Path.Combine(v.SaveDir, "prompts");
        if (pc && Kit.Has(v.Root) && !Kit.Fresh(v.Root)) try { Say("Preparando textos e imagens"); status.Refresh(); Kit.Make(v.Root, v.Disc_); }
            catch (Exception e) { MessageBox.Show(this, Words.T("Há um erro na pasta recursos:") + "\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        if (pc) try { Directory.CreateDirectory(pictures); Prompts.Language = speech; Prompts.Build(pictures, new IniFile(v.KeysPath)); }
            catch (Exception e) { Say("Os ícones dos botões não foram refeitos: " + e.Message); }
        Env(p, "PS2_PROMPTS", pc && Directory.Exists(pictures) ? pictures : "");
        Env(p, "PS2_PROMPT_KIND", prompts.Value == "auto" ? "" : prompts.Value);
        bool pages = pc && File.Exists(Path.Combine(Path.Combine(pictures, "ui"), "ui.bin"));   // GRAPHICS e BUTTON CONFIG dentro do jogo
        Env(p, "PS2_KOF_UI", pages ? "1" : "");
        Env(p, "PS2_KOF_INI", pages ? ownPath : "");
        Env(p, "PS2_KOF_LAUNCHER", pages ? Application.ExecutablePath : "");
        Env(p, "PS2_KOF_TOUR", alone ? progress : "");
        // com Shift no clique, a janela aparece e dá para assistir
        Env(p, "PS2_WINDOW_HIDDEN", alone && (Control.ModifierKeys & Keys.Shift) == 0 ? "1" : ""); Env(p, "PS2_NO_LIMIT", alone ? "1" : ""); Env(p, "SDL_AUDIODRIVER", alone ? "dummy" : "");
        if (alone)
        {
            Env(p, "PS2_RECORD", "0"); Env(p, "PS2_PRESENT_MODE", "immediate");
            string card = Path.Combine(v.SaveDir, Finder.Name + ".ps2"), copy = Path.Combine(v.SaveDir, "preparo.ps2");
            try { if (File.Exists(card) && p.Arguments.Contains(Finder.Name + ".ps2")) { File.Copy(card, copy, true); p.Arguments = p.Arguments.Replace(Finder.Name + ".ps2", "preparo.ps2"); } } catch { }
        }
        try { game = Process.Start(p); }
        catch (Exception e) { MessageBox.Show(this, "O jogo não abriu:\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
        started = DateTime.Now;
        sized = full || screen.Value == "auto";
        warming = alone; stopped = false;
        if (alone) { warm.Text = Words.T("Parar"); play.Enabled = false; play.Arrow = false; play.Text = Words.T("COMPILANDO"); line.Part = 0.01; hints[3].Text = ""; ShaderState(); Say("Compilando shaders: abrindo o jogo..."); watch.Start(); return; }
        warm.Enabled = false;
        play.Enabled = false; play.Arrow = false; play.Text = Words.T("EM JOGO"); Open(-1);
        Say("Jogo iniciado. O primeiro carregamento pode levar alguns segundos.");
        watch.Start();
    }

    void WatchWarm()
    {
        if (!game.HasExited)
        {
            try
            {
                using (StreamReader r = new StreamReader(new FileStream(progress, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)))
                {
                    string[] f = r.ReadToEnd().Split(' ');
                    if (f.Length >= 2)
                    {
                        int now = int.Parse(f[0]), all = int.Parse(f[1]);
                        string say = string.Format(Words.T("Compilando shaders: luta {0} de {1}. Pode deixar rodando."), Math.Min(now + 1, all), all);
                        if (status.Text != say) { status.Text = say; line.Part = Math.Max(0.01, now / (double)all); }
                    }
                }
            }
            catch { }
            return;
        }
        watch.Stop();
        bool done = false;
        try { done = File.ReadAllText(progress).Contains("done"); } catch { }
        game.Dispose(); game = null; warming = false;
        warm.Text = Words.T("Compilar agora"); play.Enabled = true; play.Arrow = true; play.Text = Words.T("JOGAR"); line.Part = done ? 1 : 0;
        if (done) Remember("driver_shaders");
        ShaderState();
        try { File.Delete(progress); File.Delete(Path.Combine(Path.GetDirectoryName(progress), "preparo.ps2")); File.Delete(Path.Combine(Path.GetDirectoryName(progress), "preparo.ps2.lock")); } catch { }
        Say(done ? "Shaders prontos. Bom jogo!" : stopped ? "Compilação interrompida. O que já foi feito continua valendo." : "O preparo parou com erro. Veja a Pasta de logs.");
    }

    // Sem esta janela: grava as opções da primeira vez, para outro launcher poder mostrá-las
    public void FirstOptions() { if (Current != null && own.Get("pronto_" + Current.Id, "") == "") Save(); }

    // Sem esta janela: o jogo direto. Devolve o código com que ele fechou, ou -1 se não abriu.
    public int PlayNow()
    {
        Start(false); watch.Stop();
        if (game == null) return -1;
        while (!game.WaitForExit(200))
            if (!sized) try { game.Refresh(); if (game.MainWindowHandle != IntPtr.Zero) { sized = true; Resize_(game.MainWindowHandle, screen.Value); } } catch { sized = true; }
        int code = game.ExitCode; game.Dispose(); game = null;
        KeepFresh(); return code;
    }

    // As opções gravadas antes da primeira vez, que o jogo tirou ao completar o keys.ini
    void KeepFresh()
    {
        GameVersion v = Current;
        if (fresh == null || v == null || !File.Exists(v.KeysPath)) return;
        IniFile k = new IniFile(v.KeysPath);
        Dictionary<string, string> lost = new Dictionary<string, string>();
        foreach (KeyValuePair<string, string> kv in fresh) if (kv.Key == "look" || k.Get(kv.Key, null) == null) lost[kv.Key] = kv.Value;
        try { k.Set(lost, ""); } catch { }
        fresh = null;
    }

    void Watch()
    {
        if (warming) { WatchWarm(); return; }
        if (!sized && !game.HasExited)
            try { game.Refresh(); if (game.MainWindowHandle != IntPtr.Zero) { sized = true; Resize_(game.MainWindowHandle, screen.Value); WindowState = FormWindowState.Minimized; } } catch { sized = true; }
        else if (!game.HasExited)
            try { game.Refresh(); if (game.MainWindowHandle != IntPtr.Zero && WindowState != FormWindowState.Minimized && (DateTime.Now - started).TotalSeconds < 60) WindowState = FormWindowState.Minimized; } catch { }
        if (!game.HasExited) return;
        watch.Stop();
        int code = 0; try { code = game.ExitCode; } catch { }
        bool fast = (DateTime.Now - started).TotalSeconds < 15;
        game.Dispose(); game = null;
        play.Text = Words.T("JOGAR"); play.Arrow = true; play.Enabled = true; warm.Enabled = true;
        WindowState = FormWindowState.Normal; Activate();
        KeepFresh();
        LoadValues();   // o menu F1 pode ter mudado algo
        Say(code != 0 ? "O jogo terminou com erro (código " + code + "). Veja a Pasta de logs em Configurações." : fast ? "O jogo fechou logo ao abrir. Se não foi você, veja a Pasta de logs." : "");
    }

    static void Resize_(IntPtr h, string size)
    {
        string[] p = size.Split('x');
        Native.RECT c, w;
        if (!Native.GetClientRect(h, out c) || !Native.GetWindowRect(h, out w)) return;
        int wide = int.Parse(p[0]) + (w.R - w.L) - (c.R - c.L), high = int.Parse(p[1]) + (w.B - w.T) - (c.B - c.T);
        Rectangle a = Screen.FromHandle(h).WorkingArea;
        Native.SetWindowPos(h, IntPtr.Zero, a.Left + Math.Max(0, (a.Width - wide) / 2), a.Top + Math.Max(0, (a.Height - high) / 2), wide, high, 0x14);
    }

    void OpenPlace(string what)
    {
        GameVersion v = Current;
        if (v == null) return;
        try
        {
            if (what == "keys")
            {
                if (!File.Exists(v.KeysPath)) { Say("O arquivo de teclas é criado na primeira vez que o jogo abre."); return; }
                using (KeysForm f = new KeysForm(new IniFile(v.KeysPath))) if (f.ShowDialog(this) == DialogResult.OK) Say("Teclas salvas.");
                return;
            }
            string dir = what == "logs" ? Path.Combine(v.SaveDir, "logs") : v.SaveDir;
            if (!Directory.Exists(dir)) { Say("Essa pasta é criada na primeira vez que o jogo abre."); return; }
            Process.Start("explorer.exe", "\"" + dir + "\"");
        }
        catch (Exception e) { Say(e.Message); }
    }

    protected override void OnPaintBackground(PaintEventArgs e) { if (Scene.Home != null) e.Graphics.DrawImage(Scene.Home, new Rectangle(0, 0, Scene.Home.Width, Scene.Home.Height), 0, 0, Scene.Home.Width, Scene.Home.Height, GraphicsUnit.Pixel); }
}

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        if (args.Length == 3 && args[0] == "--icones")   // o jogo pede os ícones das teclas novas
            try { string mine = Environment.GetEnvironmentVariable("PS2_KOF_INI"); if (!string.IsNullOrEmpty(mine)) Prompts.Language = new IniFile(mine).Get("idioma", "en"); return Prompts.Build(args[1], new IniFile(args[2])) ? 0 : 1; } catch { return 2; }
        try { Native.SetProcessDPIAware(); } catch { }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) Theme.F = g.DpiX / 96f;
        Rectangle a = Screen.PrimaryScreen.WorkingArea;   // escala alta em tela pequena: cabe assim mesmo
        Theme.F = Math.Min(Theme.F, Math.Min(a.Width / 1210f, a.Height / 830f));
        string home = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
        if (Path.GetFileName(Application.ExecutablePath).Equals(Kit.Remover, StringComparison.OrdinalIgnoreCase)) return RemoverForm.Run(home, args);
        if (args.Length > 0 && (args[0] == "--prepare" || args[0] == "--play")) return Hosted.Run(home, args);
        if (Kit.Has(home))
        {
            // Dentro da pasta instalada é o launcher. No pacote baixado é o instalador.
            bool inside = Kit.Installed(home) != "", ready = false; string old = "", root;
            if (Kit.Hosted) inside = true;   // dentro de outro launcher, instala nesta pasta mesmo
            root = inside ? home : Kit.Folder;
            if (root == "") root = Path.Combine(Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System)), "Games\\KOF2006");
            foreach (GameVersion v in Finder.All(root)) if (v.Id == "nativa" && Kit.Same(v.Root, root)) { ready = v.Problem == null || v.NoDisc; old = v.Source; }
            if (!inside || !ready || Kit.Installed(home) != Kit.Version)
            {
                Words.Language = new IniFile(Path.Combine(root, "launcher.ini")).Get("idioma", Words.Default()); SetupForm f;
                do { f = new SetupForm(home, root, old, ready, inside); Application.Run(f); } while (f.Again);
                if (!f.Done || !inside) return 0;
            }
        }
        bool again;
        do
        {
            LauncherForm form = new LauncherForm(home);
            Application.Run(form);
            again = form.Again;
        } while (again);
        return 0;
    }
}
