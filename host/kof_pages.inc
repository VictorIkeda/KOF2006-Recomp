// The King of Fighters 2006: the GRAPHICS and BUTTON CONFIG pages (ps2/kof2006.hpp), drawn over the game with pictures of its own menus
// (<PS2_PROMPTS>/ui/ui.bin). Part of window.cpp, inside its unnamed namespace. The game goes on behind them, without its controllers.
namespace kofui {

using ps2::kof::Page;

struct Sprite { int w = 0, h = 0; std::vector<std::uint8_t> rgba; };
std::map<std::string, Sprite> g_art;
Page g_page = Page::none;
int g_row = 0, g_col = 0;
bool g_capture = false;
Uint32 g_capture_until = 0;
int g_capture_left = 0;
std::string g_note;
Uint32 g_note_end = 0;
SDL_JoystickID g_stick_id = -1;
int g_stick = 0;  // the direction the left stick is held in: 1 up, 2 down, 3 left, 4 right

// --- the language of these pages: English, Portuguese, Spanish (what the game itself says stays as it is on the disc) ---
int g_language = 0;
constexpr const char *kLanguageWords[] = {"en", "pt", "es"}, *kLanguageNames[] = {"ENGLISH", "PORTUGUÊS", "ESPAÑOL"};

struct Phrase { const char *en, *pt, *es; };
constexpr Phrase kPhrases[] = {
    {"GRAPHICS", "GRÁFICOS", "GRÁFICOS"}, {"BUTTON CONFIG", "CONTROLES", "CONTROLES"},
    {"DISPLAY MODE", "MODO DE TELA", "MODO DE PANTALLA"}, {"WINDOW SIZE", "TAMANHO DA JANELA", "TAMAÑO DE VENTANA"}, {"RESOLUTION", "RESOLUÇÃO", "RESOLUCIÓN"},
    {"FRAME RATE", "QUADROS POR SEGUNDO", "FOTOGRAMAS"}, {"EFFECTS QUALITY", "QUALIDADE DOS EFEITOS", "CALIDAD DE EFECTOS"}, {"TEXTURE FILTER", "FILTRO DE TEXTURA", "FILTRO DE TEXTURA"},
    {"ANISOTROPIC FILTER", "FILTRO ANISOTRÓPICO", "FILTRO ANISOTRÓPICO"}, {"SHARPNESS", "NITIDEZ", "NITIDEZ"}, {"SCREEN EFFECT", "EFEITO DE TELA", "EFECTO DE PANTALLA"},
    {"BRIGHTNESS", "BRILHO", "BRILLO"}, {"CONTRAST", "CONTRASTE", "CONTRASTE"}, {"SATURATION", "SATURAÇÃO", "SATURACIÓN"}, {"BUTTON ICONS", "ÍCONES DOS BOTÕES", "ICONOS DE BOTONES"},
    {"LANGUAGE", "IDIOMA", "IDIOMA"}, {"DEFAULT", "PADRÃO", "PREDETERMINADO"}, {"EXIT", "SAIR", "SALIR"},
    {"FULLSCREEN", "TELA CHEIA", "PANTALLA COMPLETA"}, {"WINDOW", "JANELA", "VENTANA"}, {"OFF", "DESLIGADO", "NO"}, {"ON", "LIGADO", "SÍ"}, {"FAST (MAILBOX)", "RÁPIDO (MAILBOX)", "RÁPIDO (MAILBOX)"},
    {"120 EXPERIMENTAL", "120 EXPERIMENTAL", "120 EXPERIMENTAL"}, {"AUTO", "AUTOMÁTICO", "AUTOMÁTICO"}, {"FASTEST", "MÍNIMA", "MÍNIMA"}, {"BASIC", "BÁSICA", "BÁSICA"}, {"MEDIUM", "MÉDIA", "MEDIA"}, {"HIGH", "ALTA", "ALTA"},
    {"FULL", "COMPLETA", "COMPLETA"}, {"ULTRA", "ULTRA", "ULTRA"}, {"HARD PIXELS", "PIXELS", "PÍXELES"}, {"ALL SMOOTH", "TUDO SUAVE", "TODO SUAVE"}, {"ORIGINAL", "ORIGINAL", "ORIGINAL"},
    {"SMOOTH 3D ONLY", "SUAVE SÓ NO 3D", "SUAVE SOLO EN 3D"}, {"SCANLINES", "LINHAS DE TV", "LÍNEAS DE TV"}, {"CRT TV", "TV DE TUBO", "TV DE TUBO"}, {"NORMAL", "NORMAL", "NORMAL"}, {"KEYBOARD", "TECLADO", "TECLADO"},
    {"Fullscreen or a window. F11 does the same at any time.", "Tela cheia ou janela. F11 faz o mesmo a qualquer momento.", "Pantalla completa o ventana. F11 hace lo mismo."},
    {"The size of the window when it is not fullscreen.", "O tamanho da janela fora da tela cheia.", "El tamaño de la ventana sin pantalla completa."},
    {"How finely the fighters and stages are drawn. Higher needs a better video card.", "Definição dos lutadores e cenários. Mais alto pesa na placa de vídeo.", "Definición de luchadores y escenarios. Más alto exige más."},
    {"ON waits for the monitor. FAST shows no torn picture and does not wait.", "LIGADO espera o monitor. RÁPIDO não corta a imagem nem espera.", "SÍ espera al monitor. RÁPIDO no corta la imagen ni espera."},
    {"120 works out a picture between every two. For monitors of 120 Hz or more.", "120 calcula uma imagem entre cada duas. Para monitores de 120 Hz ou mais.", "120 calcula una imagen entre cada dos. Para monitores de 120 Hz o más."},
    {"This needs Direct3D 12: choose it in the launcher.", "Precisa do Direct3D 12: escolha no launcher.", "Necesita Direct3D 12: elígelo en el launcher."},
    {"Your monitor shows less than 100 pictures a second: no difference here.", "Seu monitor está abaixo de 100 Hz: não fará diferença.", "Tu monitor está por debajo de 100 Hz: no se notará."},
    {"How exact lights and transparency are. Higher needs a better video card.", "Precisão das luzes e transparências. Mais alto pesa na placa de vídeo.", "Precisión de luces y transparencias. Más alto exige más."},
    {"How textures are smoothed.", "Como as texturas são suavizadas.", "Cómo se suavizan las texturas."}, {"Keeps floors sharp when seen at an angle.", "Deixa o chão nítido quando visto de lado.", "Mantiene nítido el suelo visto en ángulo."},
    {"Makes the finished picture crisper.", "Deixa a imagem final mais nítida.", "Hace más nítida la imagen final."}, {"The look of an old television.", "A aparência de uma TV antiga.", "El aspecto de un televisor antiguo."},
    {"How bright the picture is.", "A claridade da imagem.", "La claridad de la imagen."}, {"The difference between light and dark.", "A diferença entre claro e escuro.", "La diferencia entre claro y oscuro."},
    {"How strong the colors are.", "A força das cores.", "La fuerza de los colores."},
    {"The buttons that the game shows: by the device in use, or always one kind.", "Os botões que o jogo mostra: pelo controle em uso ou sempre um tipo.", "Los botones que muestra el juego: según el mando o siempre un tipo."},
    {"The language of these pages and of the launcher.", "O idioma destas páginas e do launcher.", "El idioma de estas páginas y del launcher."},
    {"All of this page back to the recommended values.", "Volta tudo desta página ao recomendado.", "Todo lo de esta página al valor recomendado."}, {"Takes you to previous screen.", "Volta à tela anterior.", "Vuelve a la pantalla anterior."},
    {"UP", "CIMA", "ARRIBA"}, {"DOWN", "BAIXO", "ABAJO"}, {"LEFT", "ESQUERDA", "IZQUIERDA"}, {"RIGHT", "DIREITA", "DERECHA"}, {"L-PUNCH", "SOCO FRACO", "PUÑO DÉBIL"}, {"S-PUNCH", "SOCO FORTE", "PUÑO FUERTE"},
    {"L-KICK", "CHUTE FRACO", "PATADA DÉBIL"}, {"S-KICK", "CHUTE FORTE", "PATADA FUERTE"}, {"L.P+L.K", "SOCO+CHUTE FRACOS", "DÉBILES JUNTOS"}, {"S.P+S.K", "SOCO+CHUTE FORTES", "FUERTES JUNTOS"},
    {"SIDE STEP(BACK)", "ESQUIVA (FUNDO)", "ESQUIVA (FONDO)"}, {"SIDE STEP(FRONT)", "ESQUIVA (FRENTE)", "ESQUIVA (FRENTE)"}, {"PROVOCATION", "PROVOCAÇÃO", "PROVOCACIÓN"}, {"SABAKI", "APARAR", "SABAKI"},
    {"START/PAUSE", "START/PAUSA", "START/PAUSA"}, {"PHOTO MODE", "MODO FOTO", "MODO FOTO"}, {"VIBRATION", "VIBRAÇÃO", "VIBRACIÓN"}, {"KEY 1", "TECLA 1", "TECLA 1"}, {"KEY 2", "TECLA 2", "TECLA 2"}, {"GAMEPAD", "CONTROLE", "MANDO"},
    {"PRESS BUTTON", "APERTE", "PULSA"}, {"PRESS A KEY", "APERTE A TECLA", "PULSA LA TECLA"},
    {"Press the button for ", "Aperte o botão para ", "Pulsa el botón para "}, {"Press any key or mouse button for ", "Aperte uma tecla ou botão do mouse para ", "Pulsa una tecla o botón del ratón para "},
    {"Choose a place and press OK, then the new key.", "Escolha um lugar, aperte OK e depois a nova tecla.", "Elige un lugar, pulsa OK y luego la nueva tecla."}, {"The vibration of the gamepad.", "A vibração do controle.", "La vibración del mando."},
    {"All keys and buttons back to the first ones.", "Todas as teclas e botões voltam ao original.", "Todas las teclas y botones al original."},
    {"The recommended values are back.", "Os valores recomendados voltaram.", "Han vuelto los valores recomendados."}, {"The first keys and buttons are back.", "As teclas originais voltaram.", "Han vuelto las teclas originales."},
    {"Connect a gamepad first.", "Conecte um controle primeiro.", "Conecta un mando primero."}, {" belongs to the program. Press another key.", " é do programa. Aperte outra tecla.", " es del programa. Pulsa otra tecla."},
    {" had it and changed too.", " usava essa tecla e trocou também.", " la usaba y también cambió."}, {": cleared.", ": sem tecla.", ": sin tecla."},
    {"ARROWS-SELECTION/CHANGE   ESC-EXIT", "SETAS-ESCOLHER/MUDAR   ESC-SAIR", "FLECHAS-ELEGIR/CAMBIAR   ESC-SALIR"},
    {"ARROWS-SELECTION  ENTER-OK  DEL-CLEAR  ESC-EXIT", "SETAS-ESCOLHER  ENTER-OK  DEL-LIMPAR  ESC-SAIR", "FLECHAS-ELEGIR  ENTER-OK  DEL-BORRAR  ESC-SALIR"},
    {"D-PAD-SELECTION/CHANGE   ", "D-PAD-ESCOLHER/MUDAR   ", "D-PAD-ELEGIR/CAMBIAR   "}, {"D-PAD-SELECTION  ", "D-PAD-ESCOLHER  ", "D-PAD-ELEGIR  "}, {"-EXIT", "-SAIR", "-SALIR"},
    {"CLOSE THE GAME?", "FECHAR O JOGO?", "¿CERRAR EL JUEGO?"}, {"YES", "SIM", "SÍ"}, {"NO", "NÃO", "NO"},
    {"What was not saved will be lost.", "O que não foi salvo será perdido.", "Se perderá lo que no se haya guardado."},
    {"Space", "Espaço", "Espacio"}, {"Left Shift", "Shift esq", "Shift izq"}, {"Right Shift", "Shift dir", "Shift der"}, {"Left Ctrl", "Ctrl esq", "Ctrl izq"}, {"Right Ctrl", "Ctrl dir", "Ctrl der"},
    {"Left Alt", "Alt esq", "Alt izq"}, {"Right Alt", "Alt dir", "Alt der"}, {"Left Mouse", "Mouse esq", "Ratón izq"}, {"Right Mouse", "Mouse dir", "Ratón der"}, {"Middle Mouse", "Mouse meio", "Ratón centro"},
    {"Wheel Up", "Roda cima", "Rueda arriba"}, {"Wheel Down", "Roda baixo", "Rueda abajo"}, {"Up", "Cima", "Arriba"}, {"Down", "Baixo", "Abajo"}, {"Left", "Esquerda", "Izquierda"}, {"Right", "Direita", "Derecha"}};

std::string tr(const std::string &s) {
    if (g_language)
        for (const Phrase &p : kPhrases)
            if (s == p.en) return g_language == 1 ? p.pt : p.es;
    return s;
}

// The letters' places in the pictures: 32 to 127 as they are, then the ones with accents, capitals first.
std::vector<int> places(const std::string &s, bool capitals) {
    static const std::u32string accents = U"ÁÀÂÃÇÉÊÍÓÔÕÚÑÜ¿¡";
    std::vector<int> list;
    for (std::size_t i = 0; i < s.size(); ++i) {
        unsigned c = static_cast<unsigned char>(s[i]);
        if (c >= 0xC0 && i + 1 < s.size()) c = (c & 0x1Fu) << 6 | (static_cast<unsigned char>(s[++i]) & 0x3Fu);
        if (c < 128) {
            list.push_back((capitals ? std::toupper(static_cast<int>(c)) : static_cast<int>(c)) - 32);
            continue;
        }
        const bool small = c >= 0xE0 && c < 0xFF;
        const auto at = accents.find(static_cast<char32_t>(small ? c - 0x20 : c));
        if (at != std::u32string::npos) list.push_back((small && !capitals ? 112 : 96) + static_cast<int>(at));
    }
    return list;
}

// --- the launcher's file, which keeps what is not in keys.ini ---
std::string trim(const std::string &s) {
    const auto a = s.find_first_not_of(" \t\r\n"), b = s.find_last_not_of(" \t\r\n");
    return a == std::string::npos ? std::string() : s.substr(a, b - a + 1);
}

std::vector<std::string> read_lines(const std::string &path) {
    std::string text;
    if (std::FILE *f = ps2::os::open(path, "rb")) {
        char buffer[4096];
        std::size_t n;
        while ((n = std::fread(buffer, 1, sizeof buffer, f)) > 0) text.append(buffer, n);
        std::fclose(f);
    }
    std::vector<std::string> lines;
    for (std::size_t a = 0; a < text.size();) {
        const std::size_t b = std::min(text.find('\n', a), text.size());
        lines.push_back(text.substr(a, b - a));
        a = b + 1;
    }
    return lines;
}

const std::string &store_path() {
    static const std::string path = ps2::os::env("PS2_KOF_INI");
    return path;
}

std::string stored(const char *name, const char *otherwise) {
    std::string value = otherwise;
    for (const std::string &line : read_lines(store_path()))
        if (const auto eq = line.find('='); eq != std::string::npos && trim(line.substr(0, eq)) == name) value = trim(line.substr(eq + 1));
    return value;
}

int stored_number(const char *name, int otherwise, int low, int high) {
    const std::string text = stored(name, "");
    return text.empty() ? otherwise : std::clamp(std::atoi(text.c_str()), low, high);
}

void store(const std::vector<std::pair<std::string, std::string>> &values) {
    if (store_path().empty()) return;
    std::vector<std::string> lines = read_lines(store_path());
    for (const auto &[name, value] : values) {
        bool found = false;
        for (std::string &line : lines)
            if (const auto eq = line.find('='); eq != std::string::npos && trim(line.substr(0, eq)) == name) line = name + " = " + value, found = true;
        if (!found) lines.push_back(name + " = " + value);
    }
    std::string text;
    for (const std::string &line : lines) text += trim(line) + "\r\n";
    if (std::FILE *f = ps2::os::open(store_path(), "wb")) {
        std::fwrite(text.data(), 1, text.size(), f);
        std::fclose(f);
    }
}

// --- drawing, in a picture of 1280 x 896 that is stretched to the game's place in the window ---
struct Canvas {
    quickmenu::Picture *p = nullptr;
    double sx = 1, sy = 1;
    int top = 0, bottom = 1 << 30;  // only these lines are drawn
};

void blend(std::uint32_t &to, double r, double g, double b, double a) {
    if (a <= 0.0) return;
    const double da = (to >> 24) / 255.0, out = a + da * (1.0 - a);
    const auto mix = [&](double s, int shift) {
        const double d = (to >> shift) & 0xFFu;
        return static_cast<std::uint32_t>(std::clamp((s * a + d * da * (1.0 - a)) / out + 0.5, 0.0, 255.0)) << shift;
    };
    to = mix(r, 0) | mix(g, 8) | mix(b, 16) | static_cast<std::uint32_t>(std::min(255.0, out * 255.0 + 0.5)) << 24;
}

void put(const Canvas &c, const Sprite &s, double u, double v, double uw, double vh, double x, double y, double w, double h, double strength = 1.0) {
    const double X = x * c.sx, Y = y * c.sy, W = w * c.sx, H = h * c.sy;
    if (W <= 0 || H <= 0 || s.rgba.empty()) return;
    const double du = uw / W, dv = vh / H;
    const int nx = std::clamp(static_cast<int>(std::ceil(du - 0.25)), 1, 4), ny = std::clamp(static_cast<int>(std::ceil(dv - 0.25)), 1, 4);
    const int x0 = std::max(0, static_cast<int>(std::floor(X))), x1 = std::min(c.p->width, static_cast<int>(std::ceil(X + W)));
    const int y0 = std::max({0, c.top, static_cast<int>(std::floor(Y))}), y1 = std::min({c.p->height, c.bottom, static_cast<int>(std::ceil(Y + H))});
    const auto texel = [&](int tx, int ty, float (&sum)[4], float k) {
        if (tx < static_cast<int>(u) || ty < static_cast<int>(v) || tx >= static_cast<int>(u + uw) || ty >= static_cast<int>(v + vh)) return;
        const std::uint8_t *q = &s.rgba[(static_cast<std::size_t>(ty) * static_cast<std::size_t>(s.w) + static_cast<std::size_t>(tx)) * 4];
        const float a = k * static_cast<float>(q[3]);
        sum[0] += a * q[0], sum[1] += a * q[1], sum[2] += a * q[2], sum[3] += a;
    };
    for (int py = y0; py < y1; ++py)
        for (int px = x0; px < x1; ++px) {
            float sum[4] = {};
            for (int j = 0; j < ny; ++j)
                for (int i = 0; i < nx; ++i) {
                    const double fu = u + (px + (i + 0.5) / nx - X) * du - 0.5, fv = v + (py + (j + 0.5) / ny - Y) * dv - 0.5;
                    const int tx = static_cast<int>(std::floor(fu)), ty = static_cast<int>(std::floor(fv));
                    const float ax = static_cast<float>(fu - tx), ay = static_cast<float>(fv - ty);
                    texel(tx, ty, sum, (1 - ax) * (1 - ay));
                    texel(tx + 1, ty, sum, ax * (1 - ay));
                    texel(tx, ty + 1, sum, (1 - ax) * ay);
                    texel(tx + 1, ty + 1, sum, ax * ay);
                }
            if (sum[3] <= 0) continue;
            blend(c.p->rgba[static_cast<std::size_t>(py) * static_cast<std::size_t>(c.p->width) + static_cast<std::size_t>(px)], sum[0] / sum[3], sum[1] / sum[3], sum[2] / sum[3],
                  strength * sum[3] / (255.0 * nx * ny));
        }
}

// A letter at the size it is shown in, worked out once: the pages are drawn again at every step through them.
struct Stamp { int w = 0, h = 0; std::vector<std::uint32_t> rgba; };
std::unordered_map<std::uint64_t, Stamp> g_stamps;

const Stamp &stamp(int font, const Sprite &s, int letter, int cell_w, int cell_h, int w, int h) {
    const std::uint64_t key = static_cast<std::uint64_t>(font) << 40 | static_cast<std::uint64_t>(letter) << 32 | static_cast<std::uint64_t>(w) << 16 | static_cast<std::uint64_t>(h);
    const auto found = g_stamps.find(key);
    if (found != g_stamps.end()) return found->second;
    if (g_stamps.size() > 4000) g_stamps.clear();
    quickmenu::Picture p;
    p.width = w, p.height = h;
    p.rgba.assign(static_cast<std::size_t>(w) * static_cast<std::size_t>(h), 0);
    const Canvas c{&p, 1, 1};
    put(c, s, (letter % 16) * cell_w, (letter / 16) * cell_h, cell_w, cell_h, 0, 0, w, h);
    Stamp &made = g_stamps[key];
    made.w = w, made.h = h, made.rgba = std::move(p.rgba);
    return made;
}

void letter(const Canvas &c, int font, const Sprite &s, int i, int cell_w, int cell_h, double x, double y, double w, double h, double strength) {
    if (s.rgba.empty()) return;
    const int W = std::max(1, static_cast<int>(w * c.sx + 0.5)), H = std::max(1, static_cast<int>(h * c.sy + 0.5));
    const int X = static_cast<int>(std::floor(x * c.sx + 0.5)), Y = static_cast<int>(std::floor(y * c.sy + 0.5));
    if (Y + H <= c.top || Y >= c.bottom) return;
    const Stamp &from = stamp(font, s, i, cell_w, cell_h, W, H);
    const unsigned k = static_cast<unsigned>(strength * 256.0 + 0.5);
    for (int py = std::max({0, c.top, Y}); py < std::min({c.p->height, c.bottom, Y + H}); ++py) {
        const std::uint32_t *q = &from.rgba[static_cast<std::size_t>(py - Y) * static_cast<std::size_t>(W)];
        std::uint32_t *to = &c.p->rgba[static_cast<std::size_t>(py) * static_cast<std::size_t>(c.p->width)];
        for (int px = std::max(0, X); px < std::min(c.p->width, X + W); ++px) {
            const std::uint32_t v = q[px - X];
            const unsigned a = (v >> 24) * k >> 8;
            if (!a) continue;
            if (a >= 255) { to[px] = v; continue; }
            const std::uint32_t old = to[px];
            const unsigned below = (old >> 24) * (255 - a), out = a * 255 + below;
            std::uint32_t mixed = (out + 127) / 255 << 24;
            for (int shift = 0; shift < 24; shift += 8) mixed |= ((v >> shift & 255) * a * 255 + (old >> shift & 255) * below + out / 2) / out << shift;
            to[px] = mixed;
        }
    }
}

// a box of one colour whose left and right ends fade over `fade`
void box(const Canvas &c, double x, double y, double w, double h, int r, int g, int b, double a, double fade = 0) {
    const int x0 = std::max(0, static_cast<int>(x * c.sx)), x1 = std::min(c.p->width, static_cast<int>((x + w) * c.sx + 0.5));
    const int y0 = std::max(0, static_cast<int>(y * c.sy)), y1 = std::max(y0 + 1, std::min(c.p->height, static_cast<int>((y + h) * c.sy + 0.5)));
    for (int py = std::max(y0, c.top); py < std::min({y1, c.p->height, c.bottom}); ++py)
        for (int px = x0; px < x1; ++px) {
            const double at = px / c.sx, k = fade > 0 ? std::clamp(std::min(at - x, x + w - at) / fade, 0.0, 1.0) : 1.0;
            blend(c.p->rgba[static_cast<std::size_t>(py) * static_cast<std::size_t>(c.p->width) + static_cast<std::size_t>(px)], r, g, b, a * k);
        }
}

// align: -1 x is the left end, 0 the middle, 1 the right end; y is the middle of the letters. Narrower when it would be wider than `most`.
void text(const Canvas &c, const std::string &s, double x, double y, double size, bool lit, int align = -1, double most = 0, double strength = 1.0) {
    const Sprite &font = g_art[lit ? "fontsel" : "font"];
    const std::vector<int> letters = places(tr(s), true);
    double pitch = 15.5 * size, wide = size;
    if (const double all = pitch * static_cast<double>(letters.size()); most > 0 && all > most) wide *= most / all, pitch *= most / all;
    x -= (align + 1) * 0.5 * pitch * static_cast<double>(letters.size());
    for (const int i : letters) {
        if (i > 0 && i < 112) letter(c, lit ? 1 : 0, font, i, 72, 128, x + pitch / 2 - 9 * wide, y - 16 * size, 18 * wide, 32 * size, strength);
        x += pitch;
    }
}

void help(const Canvas &c, const std::string &s, double y) {
    const Sprite &font = g_art["help"];
    const std::vector<int> letters = places(tr(s), false);
    const double pitch = std::min(18.0, 1180.0 / static_cast<double>(std::max<std::size_t>(1, letters.size())));
    double x = 640 - pitch * static_cast<double>(letters.size()) / 2;
    for (const int i : letters) {
        if (i > 0 && i < 128) letter(c, 2, font, i, 48, 96, x, y - 18, 18, 36, 1.0);
        x += pitch;
    }
}

// --- what the pages show ---
struct Command { const char *name; int action, second; };  // second: the action whose first key is the second column, -1: the same action's second key
constexpr Command kCommands[] = {
    {"UP", keymap::DpadUp, keymap::LeftUp}, {"DOWN", keymap::DpadDown, keymap::LeftDown}, {"LEFT", keymap::DpadLeft, keymap::LeftLeft}, {"RIGHT", keymap::DpadRight, keymap::LeftRight},
    {"L-PUNCH", keymap::Square, -1}, {"S-PUNCH", keymap::Triangle, -1}, {"L-KICK", keymap::Cross, -1}, {"S-KICK", keymap::Circle, -1},
    {"L.P+L.K", keymap::R1, -1}, {"S.P+S.K", keymap::R2, -1}, {"SIDE STEP(BACK)", keymap::L3, -1}, {"SIDE STEP(FRONT)", keymap::R3, -1},
    {"PROVOCATION", keymap::L1, -1}, {"SABAKI", keymap::L2, -1}, {"START/PAUSE", keymap::Start, -1}, {"PHOTO MODE", keymap::Select, -1}};
constexpr int kCommandCount = 16, kVibration = 16, kControlsDefault = 17, kControlsExit = 18;

enum Setting { kDisplay, kWindow, kResolution, kVsync, kFrames, kEffects, kFilter, kAniso, kSharp, kScreen, kBright, kContrast, kColour, kIcons, kLanguage, kGraphicsDefault, kGraphicsExit };
ps2::PictureSettings g_set;
int g_window_size = 1;  // in kSizes
constexpr int kSizes[][2] = {{1280, 720}, {1600, 900}, {1920, 1080}, {2560, 1440}, {1024, 768}, {1280, 960}};
constexpr int kSizeCount = 6;
const char *const kIconWords[] = {"auto", "keyboard", "xbox", "playstation"};

int rows() { return g_page == Page::graphics ? kGraphicsExit + 1 : kControlsExit + 1; }
bool full() { return (SDL_GetWindowFlags(g_window) & SDL_WINDOW_FULLSCREEN) != 0; }

void say(const std::string &s) {
    g_note = s;
    g_note_end = SDL_GetTicks() + 5000;
}

std::string value_of(int row) {
    const auto percent = [](int v) { return std::to_string((v - 50) * 2 > 0 ? (v - 50) * 2 : (v - 50) * 2).insert(0, v > 50 ? "+" : ""); };
    switch (row) {
    case kDisplay: return full() ? "FULLSCREEN" : "WINDOW";
    case kWindow: return std::to_string(kSizes[g_window_size][0]) + "X" + std::to_string(kSizes[g_window_size][1]);
    case kResolution: {
        const int s = static_cast<int>(ps2::video_scale());
        return std::to_string(s) + "X (" + std::to_string(640 * s) + "X" + std::to_string(448 * s) + ")";
    }
    case kVsync: return g_set.present == 0 ? "OFF" : g_set.present == 1 ? "ON" : "FAST (MAILBOX)";
    case kFrames: return g_set.twice ? "120 EXPERIMENTAL" : "60";
    case kLanguage: return kLanguageNames[g_language];
    case kEffects: { static const char *const n[] = {"AUTO", "FASTEST", "BASIC", "MEDIUM", "HIGH", "FULL", "ULTRA"}; return n[g_set.blend + 1]; }
    case kFilter: { static const char *const n[] = {"HARD PIXELS", "ALL SMOOTH", "ORIGINAL", "SMOOTH 3D ONLY"}; return n[g_set.filter]; }
    case kAniso: return g_set.anisotropy ? std::to_string(g_set.anisotropy) + "X" : "OFF";
    case kSharp: return g_set.sharpen ? std::to_string(g_set.sharpen) : "OFF";
    case kScreen: return g_set.screen == 1 ? "SCANLINES" : g_set.screen == 5 ? "CRT TV" : "NORMAL";
    case kBright: return percent(g_set.brightness);
    case kContrast: return percent(g_set.contrast);
    case kColour: return percent(g_set.saturation);
    case kIcons: { std::string s = g_prompt_kind.empty() ? "auto" : g_prompt_kind; for (char &ch : s) ch = static_cast<char>(std::toupper(static_cast<unsigned char>(ch))); return s; }
    default: return "";
    }
}

const char *setting_name(int row) {
    static const char *const n[] = {"DISPLAY MODE", "WINDOW SIZE", "RESOLUTION", "V-SYNC", "FRAME RATE", "EFFECTS QUALITY", "TEXTURE FILTER", "ANISOTROPIC FILTER", "SHARPNESS",
                                    "SCREEN EFFECT", "BRIGHTNESS", "CONTRAST", "SATURATION", "BUTTON ICONS", "LANGUAGE", "DEFAULT", "EXIT"};
    return n[row];
}

const char *setting_help(int row) {
    static const char *const n[] = {"Fullscreen or a window. F11 does the same at any time.", "The size of the window when it is not fullscreen.",
                                    "How finely the fighters and stages are drawn. Higher needs a better video card.", "ON waits for the monitor. FAST shows no torn picture and does not wait.",
                                    "120 works out a picture between every two. For monitors of 120 Hz or more.",
                                    "How exact lights and transparency are. Higher needs a better video card.", "How textures are smoothed.", "Keeps floors sharp when seen at an angle.",
                                    "Makes the finished picture crisper.", "The look of an old television.", "How bright the picture is.", "The difference between light and dark.",
                                    "How strong the colors are.", "The buttons that the game shows: by the device in use, or always one kind.", "The language of these pages and of the launcher.", "All of this page back to the recommended values.",
                                    "Takes you to previous screen."};
    return n[row];
}

std::string key_text(int row, int col) {
    const Command &c = kCommands[row];
    std::string s;
    if (col == 2) s = keymap::pad_bind_name(g_keys.pad_inputs[c.action]);
    else {
        const std::vector<int> &keys = g_keys.inputs[col == 1 && c.second >= 0 ? c.second : c.action];
        const std::size_t i = col == 1 && c.second < 0 ? 1 : 0;
        s = i < keys.size() ? keymap::input_name(keys[i]) : "None";
    }
    if (s == "None") return "---";
    std::string plain;
    for (const char ch : s) if (static_cast<unsigned char>(ch) < 127) plain += ch;  // a name with letters the pictures do not have
    return plain.empty() ? "KEY" : tr(plain);
}

constexpr double kColumns[3] = {520, 780, 1050};
double row_y(int row) {
    if (g_page == Page::graphics) return row < kGraphicsDefault ? 182 + row * 28.0 : row == kGraphicsDefault ? 606 : 638;
    return row <= kVibration ? 205 + row * 24.0 : row == kControlsDefault ? 616 : 644;
}

void place(int w, int h, int &x, int &y, int &pw, int &ph) {
    const int a = ps2::widescreen_wanted() ? 16 : 4, b = ps2::widescreen_wanted() ? 9 : 3;
    pw = std::min(w, h * a / b);
    ph = std::min(h, w * b / a);
    x = (w - pw) / 2, y = (h - ph) / 2;
}

// The page that closes the game: its two answers.
constexpr double kAnswerX[2] = {520, 760}, kAnswerY = 486;

struct Shown {  // what the picture holds, so that only what changed is drawn
    int w = 0, h = 0, language = -1;
    Page page = Page::none;
    std::vector<std::string> rows;
    std::string help, foot;
    std::vector<std::uint32_t> back;  // the page without its rows
} g_shown;
bool g_picture_ours = false;  // nobody else drew in the picture since

std::string key_label(int r, int k) { return r == g_row && k == g_col && g_capture ? (k == 2 ? "PRESS BUTTON" : "PRESS A KEY") : key_text(r, k); }

std::string row_words(int r) {  // all that a row shows
    std::string s = r == g_row ? "*" + std::to_string(g_col) + (g_capture ? "!" : "") : "";
    if (g_page == Page::graphics) return s + (r < kGraphicsDefault ? value_of(r) + (r == kWindow && full() ? "-" : "") : "");
    if (r < kCommandCount) for (int k = 0; k < 3; ++k) s += "|" + key_label(r, k);
    if (r == kVibration) s += ps2::kof::vibration() ? "ON" : "OFF";
    return s;
}

void draw_row(const Canvas &c, int r) {
    const bool lit = r == g_row, graphics = g_page == Page::graphics;
    const double ry = row_y(r);
    if (lit) box(c, graphics ? 90 : 30, ry - 1.5, graphics ? 1100 : 1220, 3, 60, 170, 255, 0.75, 90);
    if (graphics) {
        if (r >= kGraphicsDefault) return text(c, setting_name(r), 640, ry, 1.2, lit, 0);
        text(c, setting_name(r), 140, ry, 1.15, lit, -1, 500);
        text(c, value_of(r), 900, ry, 1.15, lit, 0, 370, r == kWindow && full() ? 0.45 : 1.0);
        put(c, g_art[lit ? "leftsel" : "left"], 0, 0, 88, 88, 654, ry - 18, 36, 36);
        put(c, g_art[lit ? "rightsel" : "right"], 0, 0, 88, 88, 1110, ry - 18, 36, 36);
        return;
    }
    if (r >= kControlsDefault) return text(c, r == kControlsDefault ? "DEFAULT" : "EXIT", 640, ry, 1.1, lit, 0);
    text(c, r == kVibration ? "VIBRATION" : kCommands[r].name, 60, ry, 1.02, lit, -1, 325);
    if (r == kVibration) return text(c, ps2::kof::vibration() ? "ON" : "OFF", kColumns[2], ry, 1.05, lit, 0);
    for (int k = 0; k < 3; ++k) {
        const bool here = lit && k == g_col;
        box(c, kColumns[k] - 118, ry - 10.5, 236, 21, 255, 255, 255, 0.055, 6);
        if (here) box(c, kColumns[k] - 122, ry - 12, 244, 24, 0, 90, 220, g_capture ? 0.85 : 0.5, 12);
        text(c, key_label(r, k), kColumns[k], ry, 1.02, here, 0, 236);
    }
}

void draw_quit(const Canvas &c) {
    box(c, 0, 0, 1280, 896, 0, 0, 0, 0.6);
    box(c, 300, 318, 680, 236, 6, 10, 18, 0.92, 24);
    box(c, 300, 318, 680, 3, 60, 170, 255, 0.9, 120);
    box(c, 300, 551, 680, 3, 60, 170, 255, 0.9, 120);
    text(c, "CLOSE THE GAME?", 640, 366, 1.75, false, 0, 640);
    help(c, "What was not saved will be lost.", 420);
    for (int i = 0; i < 2; ++i) {
        const bool lit = i == g_col;
        box(c, kAnswerX[i] - 95, kAnswerY - 25, 190, 50, lit ? 0 : 60, lit ? 100 : 66, lit ? 230 : 76, lit ? 0.85 : 0.55, 18);
        text(c, i ? "NO" : "YES", kAnswerX[i], kAnswerY, 1.5, lit, 0);
    }
}

void draw(int w, int h, quickmenu::Picture &p) {
    int x = 0, y = 0, pw = 0, ph = 0;
    place(w, h, x, y, pw, ph);
    p.x = x, p.y = y, p.width = std::max(1, pw), p.height = std::max(1, ph);
    Canvas c{&p, p.width / 1280.0, p.height / 896.0};
    const std::size_t line_size = static_cast<std::size_t>(p.width);
    const bool ours = std::exchange(g_picture_ours, true) && g_shown.w == p.width && g_shown.h == p.height && g_shown.page == g_page && g_shown.language == g_language && p.rgba.size() == line_size * static_cast<std::size_t>(p.height);
    if (g_page == Page::quit) {
        p.rgba.assign(line_size * static_cast<std::size_t>(p.height), 0);
        g_shown.page = Page::none;
        return draw_quit(c);
    }
    static std::vector<std::uint32_t> bars;  // the bars and the dark middle, for every page
    static int bars_w = 0, bars_h = 0;
    if (bars_w != p.width || bars_h != p.height) {
        p.rgba.assign(line_size * static_cast<std::size_t>(p.height), 0);
        const Sprite &head = g_art["head"], &foot = g_art["foot"];
        box(c, 0, 150, 1280, 600, 0, 0, 0, 0.62);
        box(c, 0, 664, 1280, 54, 0, 0, 0, 0.55);
        put(c, head, 0, 0, head.w, head.h, 0, 0, 1280, 161);
        put(c, foot, 0, 0, foot.w, foot.h, 0, 736, 1280, 160);
        bars = p.rgba, bars_w = p.width, bars_h = p.height;
        g_stamps.clear();
    }
    const bool graphics = g_page == Page::graphics;
    const std::size_t count = static_cast<std::size_t>(rows());
    if (!ours) {
        p.rgba = bars;
        text(c, graphics ? "GRAPHICS" : "BUTTON CONFIG", 640, 113, 2.35, false, 0);
        if (!graphics) {
            text(c, "KEY 1", kColumns[0], 178, 0.95, false, 0);
            text(c, "KEY 2", kColumns[1], 178, 0.95, false, 0);
            text(c, "GAMEPAD", kColumns[2], 178, 0.95, false, 0);
        }
        g_shown.back = p.rgba;
        g_shown.w = p.width, g_shown.h = p.height, g_shown.page = g_page, g_shown.language = g_language;
        g_shown.rows.assign(count, "?");
        g_shown.help = g_shown.foot = "?";
    }
    const auto clean = [&](double from, double to) {  // these lines as they are without rows; only they are drawn from now on
        c.top = std::clamp(static_cast<int>(from * c.sy), 0, p.height), c.bottom = std::clamp(static_cast<int>(to * c.sy + 1), 0, p.height);
        if (ours) std::copy(g_shown.back.begin() + static_cast<std::ptrdiff_t>(static_cast<std::size_t>(c.top) * line_size), g_shown.back.begin() + static_cast<std::ptrdiff_t>(static_cast<std::size_t>(c.bottom) * line_size),
                            p.rgba.begin() + static_cast<std::ptrdiff_t>(static_cast<std::size_t>(c.top) * line_size));
    };
    if (!ours) {
        for (int r = 0; r < static_cast<int>(count); ++r) draw_row(c, r), g_shown.rows[static_cast<std::size_t>(r)] = row_words(r);
    } else {
        for (int r = 0; r < static_cast<int>(count); ++r) {
            std::string now = row_words(r);
            if (now == g_shown.rows[static_cast<std::size_t>(r)]) continue;
            g_shown.rows[static_cast<std::size_t>(r)] = std::move(now);
            const double ry = row_y(r);
            clean(ry - 20, ry + 20);
            for (int q = 0; q < static_cast<int>(count); ++q)
                if (std::fabs(row_y(q) - ry) < 42) draw_row(c, q);
        }
    }
    std::string line;
    if (g_capture)
        line = tr(g_col == 2 ? "Press the button for " : "Press any key or mouse button for ") + tr(kCommands[g_row].name) + ". (" + std::to_string(g_capture_left) + ")";
    else if (!g_note.empty()) line = g_note;
    else if (graphics) line = setting_help(g_row);
    else line = g_row < kCommandCount ? "Choose a place and press OK, then the new key." : g_row == kVibration ? "The vibration of the gamepad." : g_row == kControlsDefault ? "All keys and buttons back to the first ones." : "Takes you to previous screen.";
    if (line != g_shown.help) {
        clean(665, 717);
        help(c, line, 691);
        g_shown.help = line;
    }
    const bool pad = ps2::prompts() != ps2::Prompts::keyboard && g_pads[0];
    const bool sony = ps2::prompts() == ps2::Prompts::playstation;
    std::string foot;
    if (graphics) foot = pad ? tr("D-PAD-SELECTION/CHANGE   ") + std::string(sony ? "O" : "B") + tr("-EXIT") : "ARROWS-SELECTION/CHANGE   ESC-EXIT";
    else foot = pad ? tr("D-PAD-SELECTION  ") + std::string(sony ? "X" : "A") + "-OK  " + (sony ? "O" : "B") + tr("-EXIT") : "ARROWS-SELECTION  ENTER-OK  DEL-CLEAR  ESC-EXIT";
    if (foot != g_shown.foot) {
        clean(748, 830);
        text(c, foot, 640, 786, 1.3, false, 0, 900);
        g_shown.foot = foot;
    }
}

// --- the button pictures of the new keys: the launcher makes them ---
std::atomic<bool> g_icons_wanted{false}, g_icons_busy{false};

void make_icons() {
#ifdef _WIN32
    g_icons_wanted = true;
    if (g_icons_busy.exchange(true)) return;
    std::thread([] {
        while (g_icons_wanted.exchange(false)) {
            const auto wide = [](const std::string &s) { return std::filesystem::path(std::u8string(s.begin(), s.end())).wstring(); };
            const std::wstring exe = wide(ps2::os::env("PS2_KOF_LAUNCHER")), folder = L"\"" + wide(ps2::os::env("PS2_PROMPTS")) + L"\"", keys = L"\"" + wide(g_keys_path) + L"\"";
            if (exe.empty()) break;
            const std::wstring name = L"\"" + exe + L"\"";
            const intptr_t code = _wspawnl(_P_WAIT, exe.c_str(), name.c_str(), L"--icones", folder.c_str(), keys.c_str(), nullptr);
            std::fprintf(stderr, "[kof] new button pictures: %d\n", static_cast<int>(code));
            if (code == 0) ps2::request_prompt_reload();
        }
        g_icons_busy = false;
    }).detach();
#endif
}

// --- changes ---
void apply_picture() { ps2::set_picture_settings(g_set); }

void resize_window() {
    if (full()) return;
    SDL_RestoreWindow(g_window);
    int pw = 0, ph = 0, lw = 0, lh = 0;
    SDL_GetWindowSizeInPixels(g_window, &pw, &ph);
    SDL_GetWindowSize(g_window, &lw, &lh);
    const double k = pw > 0 ? static_cast<double>(lw) / pw : 1.0;
    SDL_SetWindowSize(g_window, static_cast<int>(kSizes[g_window_size][0] * k + 0.5), static_cast<int>(kSizes[g_window_size][1] * k + 0.5));
    SDL_SetWindowPosition(g_window, SDL_WINDOWPOS_CENTERED, SDL_WINDOWPOS_CENTERED);
}

std::string size_word() { return std::to_string(kSizes[g_window_size][0]) + "x" + std::to_string(kSizes[g_window_size][1]); }
const char *present_word() { return g_set.present == 0 ? "immediate" : g_set.present == 1 ? "fifo" : "mailbox"; }

void save_settings() {
    store({{"tela", full() ? "full" : size_word()}, {"janela", size_word()}, {"vsync", present_word()}, {"efeitos", g_set.blend < 0 ? "" : std::to_string(g_set.blend)},
           {"icones", g_prompt_kind.empty() ? "auto" : g_prompt_kind}, {"filtro", std::to_string(g_set.filter)}, {"anisotropico", std::to_string(g_set.anisotropy)},
           {"nitidez", std::to_string(g_set.sharpen)}, {"quadros", g_set.twice ? "120" : "60"}, {"efeito_tela", std::to_string(g_set.screen)}, {"brilho", std::to_string(g_set.brightness)},
           {"contraste", std::to_string(g_set.contrast)}, {"saturacao", std::to_string(g_set.saturation)}});
}

void set_icons(int i) {
    g_prompt_kind = i ? kIconWords[i] : "";
    prompts_devices();
}

void change(int row, int step) {
    const auto turn = [&](int v, int n) { return (v + step + n) % n; };
    const auto pick = [&](int &v, std::initializer_list<int> list) {
        const std::vector<int> all(list);
        const auto at = std::find(all.begin(), all.end(), v);
        const int i = at == all.end() ? 0 : static_cast<int>(at - all.begin());
        v = all[static_cast<std::size_t>(turn(i, static_cast<int>(all.size())))];
    };
    const auto slide = [&](int &v) { v = std::clamp(v + step * 5, 10, 90); };
    const char *warning = "";
    switch (row) {
    case kDisplay:
        toggle_fullscreen();
        if (!full()) resize_window();
        break;
    case kWindow:
        g_window_size = turn(g_window_size, kSizeCount);
        resize_window();
        break;
    case kResolution: {
        const int s = std::clamp(static_cast<int>(ps2::video_scale()) + step, 1, max_scale());
        ps2::set_video_scale(static_cast<std::uint32_t>(s));
        g_scale_now = g_scale_next = s;
        keep_scale(s);
        break;
    }
    case kVsync: pick(g_set.present, {0, 1, 2}); break;
    case kFrames: {
        g_set.twice = !g_set.twice;
        SDL_DisplayMode mode{};
        const int display = SDL_GetWindowDisplayIndex(g_window);
        warning = !g_set.twice ? "" : ps2::os::env("PS2_GS_API") != "d3d12" && !ps2::os::env("PS2_GS_API").empty() ? "This needs Direct3D 12: choose it in the launcher."
                  : display >= 0 && SDL_GetCurrentDisplayMode(display, &mode) == 0 && mode.refresh_rate && mode.refresh_rate < 100 ? "Your monitor shows less than 100 pictures a second: no difference here." : "";
        break;
    }
    case kLanguage:
        g_language = turn(g_language, 3);
        store({{"idioma", kLanguageWords[g_language]}});
        ps2::kof::set_language(g_language);
        quickmenu::set_language(g_language);
        make_icons();  // the menus' words are pictures
        break;
    case kEffects: g_set.blend = turn(g_set.blend + 1, 7) - 1; break;
    case kFilter: pick(g_set.filter, {2, 3, 1, 0}); break;
    case kAniso: pick(g_set.anisotropy, {0, 2, 4, 8, 16}); break;
    case kSharp: g_set.sharpen = std::clamp(g_set.sharpen + step * 10, 0, 100); break;
    case kScreen: pick(g_set.screen, {0, 1, 5}); break;
    case kBright: slide(g_set.brightness); break;
    case kContrast: slide(g_set.contrast); break;
    case kColour: slide(g_set.saturation); break;
    case kIcons: {
        int i = 0;
        while (i < 3 && g_prompt_kind != kIconWords[i]) ++i;
        set_icons(turn(g_prompt_kind.empty() ? 0 : i, 4));
        break;
    }
    default: return;
    }
    g_note.clear();
    if (*warning) say(warning);
    if (row >= kVsync && row <= kColour) apply_picture();
    save_settings();
    std::fprintf(stderr, "[kof] %s: %s\n", setting_name(row), value_of(row).c_str());
}

void close_page() {
    g_capture = false;
    ps2::kof::leave();
}

// `input` to one place of the page. Who had it gets what was there.
bool give_key(int row, int col, int input) {
    if (keymap::is_reserved(input) || input == SDL_SCANCODE_F7) {
        say(keymap::input_name(input) + tr(" belongs to the program. Press another key."));
        return false;
    }
    const Command &c = kCommands[row];
    const int action = col == 1 && c.second >= 0 ? c.second : c.action;
    const std::size_t slot = col == 1 && c.second < 0 ? 1 : 0;
    std::vector<int> &keys = g_keys.inputs[action];
    int before = slot < keys.size() ? keys[slot] : 0;
    std::vector<int> changed{action};
    std::string other_name;
    if (before != input) {
        for (int a = 0; a < keymap::ActionCount; ++a) {
            std::vector<int> &k = g_keys.inputs[a];
            const auto at = std::find(k.begin(), k.end(), input);
            if (at == k.end()) continue;
            if (a == action) {  // its own other place: they change places
                if (before) *at = before; else k.erase(at);
                continue;
            }
            if (before) *at = before, before = 0; else k.erase(at);
            changed.push_back(a);
            for (const Command &o : kCommands) if (o.action == a || o.second == a) other_name = o.name;
        }
        if (slot < keys.size()) keys[slot] = input; else keys.push_back(input);
    }
    write_key_lines(changed);
    std::string line = tr(c.name) + " = " + tr(keymap::input_name(input)) + ".";
    if (!other_name.empty()) line += " " + tr(other_name) + tr(" had it and changed too.");
    say(line);
    std::fprintf(stderr, "[kof] %s\n", line.c_str());
    make_icons();
    return true;
}

void clear_place() {
    if (g_page != Page::controls || g_row >= kCommandCount) return;
    const Command &c = kCommands[g_row];
    if (g_col == 2) {
        g_keys.pad_inputs[c.action] = {};
        write_pad_lines({c.action});
    } else {
        const int action = g_col == 1 && c.second >= 0 ? c.second : c.action;
        const std::size_t slot = g_col == 1 && c.second < 0 ? 1 : 0;
        std::vector<int> &keys = g_keys.inputs[action];
        if (slot >= keys.size()) return;
        keys.erase(keys.begin() + static_cast<std::ptrdiff_t>(slot));
        write_key_lines({action});
    }
    say(tr(c.name) + tr(": cleared."));
    make_icons();
}

void ok() {
    if (g_page == Page::graphics) {
        if (g_row == kGraphicsExit) return close_page();
        if (g_row != kGraphicsDefault) return change(g_row, 1);
        g_set = {};
        g_set.present = 2;
        apply_picture();
        set_icons(0);
        save_settings();
        return say("The recommended values are back.");
    }
    if (g_row == kControlsExit) return close_page();
    if (g_row == kVibration) return ps2::kof::set_vibration(!ps2::kof::vibration());
    if (g_row == kControlsDefault) {
        std::vector<int> changed, pads;
        keymap::restore_default_inputs(g_keys, changed);
        write_key_lines(changed);
        keymap::restore_default_pad_inputs(g_keys, pads);
        write_pad_lines(pads);
        make_icons();
        return say("The first keys and buttons are back.");
    }
    if (g_col == 2 && !g_pads[0]) return say("Connect a gamepad first.");
    g_capture = true;
    g_capture_until = SDL_GetTicks() + 8000;
    g_capture_left = 8;
    g_note.clear();
}

void move(int rows_down, int columns_right) {
    g_note.clear();
    if (rows_down) g_row = (g_row + rows_down + rows()) % rows();
    if (columns_right) {
        if (g_page == Page::graphics) change(g_row, columns_right);
        else if (g_row < kCommandCount) g_col = (g_col + columns_right + 3) % 3;
        else if (g_row == kVibration) ps2::kof::set_vibration(!ps2::kof::vibration());
    }
}

bool has_key(int action, int input) {
    const std::vector<int> &k = g_keys.inputs[action];
    return std::find(k.begin(), k.end(), input) != k.end();
}

// where the mouse is: a row (and a column), -1 none
int row_at(double y) {
    for (int r = 0; r < rows(); ++r)
        if (std::fabs(y - row_y(r)) < (g_page == Page::graphics ? 13.9 : 11.9)) return r;
    return -1;
}

void mouse_place(double &x, double &y) {
    int px = 0, py = 0, w = 0, h = 0, ox = 0, oy = 0, pw = 1, ph = 1, lw = 1, lh = 1;
    SDL_GetMouseState(&px, &py);
    SDL_GetWindowSize(g_window, &lw, &lh);
    window_pixels(w, h);
    place(w, h, ox, oy, pw, ph);
    x = (px * static_cast<double>(w) / std::max(1, lw) - ox) * 1280.0 / std::max(1, pw);
    y = (py * static_cast<double>(h) / std::max(1, lh) - oy) * 896.0 / std::max(1, ph);
}

// --- the photo mode: the mouse looks around, W A S D move, or the two sticks ---
Uint32 g_photo_press_end = 0;

void photo_press(std::uint16_t button) {
    ps2::kof::photo_buttons(button);
    g_photo_press_end = SDL_GetTicks() + 90;
}

float g_photo_turn[3] = {};  // since the last pass: right, up, zoom

bool photo_event(const SDL_Event &e) {
    switch (e.type) {
    case SDL_MOUSEMOTION:
        g_photo_turn[0] += static_cast<float>(e.motion.xrel) * 0.11f;
        g_photo_turn[1] -= static_cast<float>(e.motion.yrel) * 0.11f;
        return true;
    case SDL_MOUSEWHEEL: g_photo_turn[2] += static_cast<float>(e.wheel.y); return true;
    case SDL_MOUSEBUTTONDOWN:
        if (e.button.button == SDL_BUTTON_LEFT) photo_press(kCross);
        if (e.button.button == SDL_BUTTON_RIGHT) photo_press(kTriangle);
        return true;
    case SDL_MOUSEBUTTONUP: return true;
    case SDL_KEYDOWN: {
        const int k = e.key.keysym.scancode;
        if (k >= SDL_SCANCODE_F1 && k <= SDL_SCANCODE_F12) return false;
        if (e.key.repeat) return true;
        if (k == SDL_SCANCODE_RETURN || k == SDL_SCANCODE_KP_ENTER) photo_press(kCross);
        else if (k == SDL_SCANCODE_ESCAPE || k == SDL_SCANCODE_TAB || k == SDL_SCANCODE_BACKSPACE || has_key(keymap::Select, k)) photo_press(kTriangle);
        else if (k == SDL_SCANCODE_R) ps2::kof::photo_reset();
        return true;
    }
    case SDL_CONTROLLERBUTTONDOWN:
        if (e.cbutton.button == SDL_CONTROLLER_BUTTON_A) photo_press(kCross);
        else if (e.cbutton.button == SDL_CONTROLLER_BUTTON_B || e.cbutton.button == SDL_CONTROLLER_BUTTON_BACK || e.cbutton.button == SDL_CONTROLLER_BUTTON_START) photo_press(kTriangle);
        else if (e.cbutton.button == SDL_CONTROLLER_BUTTON_Y) ps2::kof::photo_reset();
        else return false;
        return true;
    default: return false;
    }
}

void photo_pass() {
    static bool was = false;
    static Uint32 last = 0;
    const bool now = ps2::kof::photo();
    if (now != was) {
        was = now;
        last = SDL_GetTicks();
        g_photo_turn[0] = g_photo_turn[1] = g_photo_turn[2] = 0;
        apply_mouse_mode();
        for (bool &blocked : g_block_input) blocked = true;
    }
    if (!now) return;
    const Uint32 ticks = SDL_GetTicks();
    const float frames = std::min(6.0f, static_cast<float>(ticks - last) * 0.06f);  // sixtieths of a second since the last pass
    last = ticks;
    if (g_photo_press_end && static_cast<Sint32>(ticks - g_photo_press_end) >= 0) g_photo_press_end = 0, ps2::kof::photo_buttons(0);
    ps2::kof::Flight f;
    const Uint8 *k = SDL_GetKeyboardState(nullptr);
    if (!g_menu.is_open() && (SDL_GetWindowFlags(g_window) & SDL_WINDOW_INPUT_FOCUS)) {
        const auto on = [&](int a, int b) { return k[a] || k[b] ? 1.0f : 0.0f; };
        f.forward = on(SDL_SCANCODE_W, SDL_SCANCODE_UP) - on(SDL_SCANCODE_S, SDL_SCANCODE_DOWN);
        f.right = on(SDL_SCANCODE_D, SDL_SCANCODE_RIGHT) - on(SDL_SCANCODE_A, SDL_SCANCODE_LEFT);
        f.up = on(SDL_SCANCODE_E, SDL_SCANCODE_SPACE) - on(SDL_SCANCODE_Q, SDL_SCANCODE_LCTRL);
        f.speed = k[SDL_SCANCODE_LSHIFT] || k[SDL_SCANCODE_RSHIFT] ? 4.0f : k[SDL_SCANCODE_LALT] ? 0.25f : 1.0f;
    }
    if (SDL_GameController *pad = g_pads[0]) {
        const auto axis = [&](SDL_GameControllerAxis a) {
            const float v = static_cast<float>(SDL_GameControllerGetAxis(pad, a)) / 32767.0f, size = std::fabs(v);
            return size < 0.16f ? 0.0f : (v < 0 ? -1.0f : 1.0f) * (size - 0.16f) / 0.84f;
        };
        f.forward -= axis(SDL_CONTROLLER_AXIS_LEFTY);
        f.right += axis(SDL_CONTROLLER_AXIS_LEFTX);
        f.up += axis(SDL_CONTROLLER_AXIS_TRIGGERRIGHT) - axis(SDL_CONTROLLER_AXIS_TRIGGERLEFT);
        g_photo_turn[0] += axis(SDL_CONTROLLER_AXIS_RIGHTX) * 2.2f * frames;
        g_photo_turn[1] -= axis(SDL_CONTROLLER_AXIS_RIGHTY) * 1.7f * frames;
        const auto held = [&](SDL_GameControllerButton b) { return SDL_GameControllerGetButton(pad, b) ? 1.0f : 0.0f; };
        g_photo_turn[2] += (held(SDL_CONTROLLER_BUTTON_RIGHTSHOULDER) - held(SDL_CONTROLLER_BUTTON_LEFTSHOULDER)) * 0.16f * frames;
        if (held(SDL_CONTROLLER_BUTTON_X) > 0) f.speed = 4.0f;
    }
    ps2::kof::fly(f, g_photo_turn[0], g_photo_turn[1], g_photo_turn[2]);
    g_photo_turn[0] = g_photo_turn[1] = g_photo_turn[2] = 0;
}

// --- the mouse in the game's own menus ---
Uint32 g_pointer_end = 0;  // the pointer shows until then

bool pointer_event(const SDL_Event &e) {
    if (e.type != SDL_MOUSEMOTION && e.type != SDL_MOUSEBUTTONDOWN && e.type != SDL_MOUSEBUTTONUP && e.type != SDL_MOUSEWHEEL) return false;
    g_pointer_end = SDL_GetTicks() + 4000;
    if (!g_pointer_end) g_pointer_end = 1;
    if (e.type == SDL_MOUSEMOTION || e.type == SDL_MOUSEBUTTONDOWN) {
        double x = 0, y = 0;
        mouse_place(x, y);
        ps2::kof::point(static_cast<float>(x / 2), static_cast<float>(y / 2));
    }
    if (e.type == SDL_MOUSEBUTTONDOWN && e.button.button == SDL_BUTTON_LEFT) ps2::kof::click(true);
    if (e.type == SDL_MOUSEBUTTONDOWN && e.button.button == SDL_BUTTON_RIGHT) ps2::kof::click(false);
    if (e.type == SDL_MOUSEWHEEL) ps2::kof::wheel(e.wheel.y);
    return true;
}

void pointer_pass() {
    static bool shown = false;
    const bool want = g_page == Page::none && !g_menu.is_open() && !ps2::kof::photo() && ps2::kof::pointer_screen() && g_pointer_end && static_cast<Sint32>(g_pointer_end - SDL_GetTicks()) > 0;
    if (want == shown) return;
    shown = want;
    if (g_page == Page::none && !g_menu.is_open()) SDL_ShowCursor(want ? SDL_ENABLE : SDL_DISABLE);
}

// true: the event was the page's
bool g_quit_open = false, g_dirty = false;

bool quit_event(const SDL_Event &e) {
    const auto answer = [](bool yes) {
        if (yes) {
            std::fprintf(stderr, "[kof] the player closes the game\n");
            ps2::flush_memory_card();  // right away, as when the window is closed
            ps2::halt("closed from the main menu");
        }
        g_quit_open = false;
    };
    int c = g_col;
    switch (e.type) {
    case SDL_KEYDOWN: {
        const int k = e.key.keysym.scancode;
        if (k >= SDL_SCANCODE_F1 && k <= SDL_SCANCODE_F12) return false;
        if (k == SDL_SCANCODE_RETURN && (e.key.keysym.mod & KMOD_ALT)) return false;
        if (k == SDL_SCANCODE_LEFT || k == SDL_SCANCODE_A || k == SDL_SCANCODE_UP || k == SDL_SCANCODE_W) c = 0;
        else if (k == SDL_SCANCODE_RIGHT || k == SDL_SCANCODE_D || k == SDL_SCANCODE_DOWN || k == SDL_SCANCODE_S) c = 1;
        else if (e.key.repeat) return true;
        else if (k == SDL_SCANCODE_RETURN || k == SDL_SCANCODE_KP_ENTER) answer(g_col == 0);
        else if (k == SDL_SCANCODE_ESCAPE || k == SDL_SCANCODE_BACKSPACE) answer(false);
        break;
    }
    case SDL_CONTROLLERBUTTONDOWN:
        if (e.cbutton.button == SDL_CONTROLLER_BUTTON_DPAD_LEFT) c = 0;
        else if (e.cbutton.button == SDL_CONTROLLER_BUTTON_DPAD_RIGHT) c = 1;
        else if (e.cbutton.button == SDL_CONTROLLER_BUTTON_A) answer(g_col == 0);
        else if (e.cbutton.button == SDL_CONTROLLER_BUTTON_B) answer(false);
        break;
    case SDL_CONTROLLERAXISMOTION:
        if (e.caxis.axis == SDL_CONTROLLER_AXIS_LEFTX && std::abs(static_cast<int>(e.caxis.value)) > 20000) c = e.caxis.value > 0;
        break;
    case SDL_MOUSEMOTION: case SDL_MOUSEBUTTONDOWN: {
        double x = 0, y = 0;
        mouse_place(x, y);
        const bool there = std::fabs(y - kAnswerY) < 32;
        const int over = there && std::fabs(x - kAnswerX[0]) < 100 ? 0 : there && std::fabs(x - kAnswerX[1]) < 100 ? 1 : -1;
        if (over >= 0) c = over;
        if (e.type == SDL_MOUSEBUTTONDOWN) {
            if (e.button.button == SDL_BUTTON_RIGHT) answer(false);
            else if (e.button.button == SDL_BUTTON_LEFT && over >= 0) answer(over == 0);
        }
        break;
    }
    case SDL_MOUSEBUTTONUP: case SDL_MOUSEWHEEL: case SDL_KEYUP: case SDL_CONTROLLERBUTTONUP: return true;
    default: return false;
    }
    if (c != g_col) g_col = c, g_dirty = true;
    return true;
}

bool event(const SDL_Event &e) {
    if (!ps2::kof::on() || ps2::kof::touring()) return false;
    if (g_page == Page::quit) return quit_event(e);
    if (g_page == Page::none && ps2::kof::main_menu() && !g_menu.is_open() && e.type == SDL_KEYDOWN && !e.key.repeat && (e.key.keysym.scancode == SDL_SCANCODE_ESCAPE || e.key.keysym.scancode == SDL_SCANCODE_BACKSPACE)) {
        g_quit_open = true;
        return true;
    }
    if (g_page == Page::none) return ps2::kof::photo() ? photo_event(e) : ps2::kof::pointer_screen() ? pointer_event(e) : false;
    if (g_capture) {
        if (g_col < 2) {
            int input = 0;
            if (e.type == SDL_KEYDOWN) { if (e.key.repeat) return true; input = e.key.keysym.scancode; }
            else if (e.type == SDL_MOUSEBUTTONDOWN) input = mouse_input(e.button.button);
            else if (e.type == SDL_MOUSEWHEEL) input = e.wheel.y > 0 ? keymap::kWheelUp : e.wheel.y < 0 ? keymap::kWheelDown : 0;
            else if (e.type == SDL_CONTROLLERBUTTONDOWN && e.cbutton.button == SDL_CONTROLLER_BUTTON_B) g_capture = false;
            else return e.type == SDL_KEYUP || e.type == SDL_MOUSEBUTTONUP || e.type == SDL_MOUSEMOTION || e.type == SDL_CONTROLLERAXISMOTION || e.type == SDL_CONTROLLERBUTTONUP || e.type == SDL_CONTROLLERBUTTONDOWN;
            if (input && give_key(g_row, g_col, input)) g_capture = false;
        } else {
            keymap::PadBind bind;
            if (e.type == SDL_KEYDOWN) { if (!e.key.repeat) g_capture = false; }
            else if (e.type == SDL_CONTROLLERBUTTONDOWN) bind = {keymap::PadBindKind::Button, static_cast<int>(e.cbutton.button)};
            else if (e.type == SDL_CONTROLLERAXISMOTION && e.caxis.value > 16384) bind = {keymap::PadBindKind::AxisPos, static_cast<int>(e.caxis.axis)};
            else if (e.type == SDL_CONTROLLERAXISMOTION && e.caxis.value < -16384) bind = {keymap::PadBindKind::AxisNeg, static_cast<int>(e.caxis.axis)};
            else return e.type == SDL_KEYUP || e.type == SDL_MOUSEBUTTONUP || e.type == SDL_MOUSEBUTTONDOWN || e.type == SDL_MOUSEMOTION || e.type == SDL_CONTROLLERAXISMOTION || e.type == SDL_CONTROLLERBUTTONUP;
            if (bind.kind != keymap::PadBindKind::None) {
                std::vector<int> changed;
                std::string message;
                if (keymap::assign_pad_input(g_keys, kCommands[g_row].action, bind, changed, message)) {
                    write_pad_lines(changed);
                    g_capture = false;
                    say(std::string(kCommands[g_row].name) + " = " + keymap::pad_bind_name(bind) + ".");
                    if (e.type == SDL_CONTROLLERAXISMOTION) g_stick_id = e.caxis.which, g_stick = -1;
                    make_icons();
                } else say(message);
            }
        }
        g_dirty = true;
        return true;
    }
    switch (e.type) {
    case SDL_KEYDOWN: {
        const int k = e.key.keysym.scancode;
        if (k >= SDL_SCANCODE_F1 && k <= SDL_SCANCODE_F12) return false;
        // the menus' keys are always these, whatever the keys of the fight are
        if (k == SDL_SCANCODE_UP || k == SDL_SCANCODE_W) move(-1, 0);
        else if (k == SDL_SCANCODE_DOWN || k == SDL_SCANCODE_S) move(1, 0);
        else if (k == SDL_SCANCODE_LEFT || k == SDL_SCANCODE_A) move(0, -1);
        else if (k == SDL_SCANCODE_RIGHT || k == SDL_SCANCODE_D) move(0, 1);
        else if (e.key.repeat) return true;
        else if ((k == SDL_SCANCODE_RETURN && (e.key.keysym.mod & KMOD_ALT))) return false;
        else if (k == SDL_SCANCODE_RETURN || k == SDL_SCANCODE_KP_ENTER) ok();
        else if (k == SDL_SCANCODE_ESCAPE || k == SDL_SCANCODE_BACKSPACE) close_page();
        else if (k == SDL_SCANCODE_DELETE) clear_place();
        else return true;
        break;
    }
    case SDL_CONTROLLERBUTTONDOWN:
        switch (e.cbutton.button) {
        case SDL_CONTROLLER_BUTTON_DPAD_UP: move(-1, 0); break;
        case SDL_CONTROLLER_BUTTON_DPAD_DOWN: move(1, 0); break;
        case SDL_CONTROLLER_BUTTON_DPAD_LEFT: move(0, -1); break;
        case SDL_CONTROLLER_BUTTON_DPAD_RIGHT: move(0, 1); break;
        case SDL_CONTROLLER_BUTTON_A: ok(); break;
        case SDL_CONTROLLER_BUTTON_B: close_page(); break;
        case SDL_CONTROLLER_BUTTON_X: clear_place(); break;
        default: return false;
        }
        break;
    case SDL_CONTROLLERAXISMOTION: {
        if (e.caxis.axis > SDL_CONTROLLER_AXIS_LEFTY) return true;
        SDL_GameController *pad = SDL_GameControllerFromInstanceID(e.caxis.which);
        const int x = SDL_GameControllerGetAxis(pad, SDL_CONTROLLER_AXIS_LEFTX), y = SDL_GameControllerGetAxis(pad, SDL_CONTROLLER_AXIS_LEFTY);
        const int now = std::max(std::abs(x), std::abs(y)) < 12000 ? 0 : std::max(std::abs(x), std::abs(y)) < 20000 ? g_stick : std::abs(y) >= std::abs(x) ? (y < 0 ? 1 : 2) : (x < 0 ? 3 : 4);
        if (now == g_stick || (g_stick < 0 && now)) return true;
        g_stick = now;
        if (!now) return true;
        move(now == 1 ? -1 : now == 2 ? 1 : 0, now == 3 ? -1 : now == 4 ? 1 : 0);
        break;
    }
    case SDL_MOUSEMOTION: {
        double x = 0, y = 0;
        mouse_place(x, y);
        const int r = row_at(y);
        int c = g_col;
        if (g_page == Page::controls && r >= 0 && r < kCommandCount)
            for (int i = 0; i < 3; ++i) if (std::fabs(x - kColumns[i]) < 125) c = i;
        if (r < 0 || (r == g_row && c == g_col)) return true;
        g_row = r, g_col = c;
        g_note.clear();
        break;
    }
    case SDL_MOUSEBUTTONDOWN: {
        if (e.button.button == SDL_BUTTON_RIGHT) { close_page(); break; }
        if (e.button.button != SDL_BUTTON_LEFT) return true;
        double x = 0, y = 0;
        mouse_place(x, y);
        if (row_at(y) != g_row) return true;
        if (g_page == Page::graphics && g_row < kGraphicsDefault) { if (x > 630) change(g_row, x < 900 ? -1 : 1); }
        else if (g_page == Page::controls && g_row < kCommandCount && x < kColumns[0] - 125) return true;
        else ok();
        break;
    }
    case SDL_MOUSEBUTTONUP: case SDL_MOUSEWHEEL: case SDL_KEYUP: case SDL_CONTROLLERBUTTONUP: return true;
    default: return false;
    }
    g_dirty = true;
    return true;
}

bool load_art() {
    static int state = 0;
    if (state) return state > 0;
    state = -1;
    std::FILE *f = ps2::os::open(ps2::os::env("PS2_PROMPTS") + "/ui/ui.bin", "rb");
    if (!f) {
        std::fprintf(stderr, "[kof] no pictures for the pages (ui/ui.bin)\n");
        return false;
    }
    char magic[4];
    std::uint32_t count = 0;
    bool good = std::fread(magic, 1, 4, f) == 4 && !std::memcmp(magic, "KUI1", 4) && std::fread(&count, 4, 1, f) == 1 && count < 64;
    for (std::uint32_t i = 0; good && i < count; ++i) {
        char name[17] = {};
        std::uint32_t size[2] = {};
        good = std::fread(name, 1, 16, f) == 16 && std::fread(size, 4, 2, f) == 2 && size[0] && size[1] && size[0] <= 4096 && size[1] <= 4096;
        if (!good) break;
        Sprite &s = g_art[name];
        s.w = static_cast<int>(size[0]), s.h = static_cast<int>(size[1]);
        s.rgba.resize(static_cast<std::size_t>(size[0]) * size[1] * 4);
        good = std::fread(s.rgba.data(), 1, s.rgba.size(), f) == s.rgba.size();
    }
    std::fclose(f);
    if (good) state = 1;
    return good;
}

// The launcher's choices and the ones made in the GRAPHICS page before. The window is there.
void start() {
    if (!ps2::kof::on()) return;
    load_art();
    const std::string present = ps2::os::env("PS2_PRESENT_MODE"), blend_word = ps2::os::env("PS2_GS_BLEND");
    g_set.present = present == "immediate" ? 0 : present == "fifo" ? 1 : 2;
    g_set.blend = blend_word.empty() ? -1 : std::clamp(std::atoi(blend_word.c_str()), 0, 5);
    g_set.filter = stored_number("filtro", 2, 0, 3);
    g_set.twice = stored("quadros", "60") == "120";
    for (int i = 0; i < 3; ++i) if (stored("idioma", "en") == kLanguageWords[i]) g_language = i;
    quickmenu::set_language(g_language);
    const std::string voices = stored("vozes", "");
    ps2::kof::set_voice(voices == "en" ? 1 : voices == "jp" ? 0 : -1);
    g_set.anisotropy = stored_number("anisotropico", 0, 0, 16);
    g_set.sharpen = stored_number("nitidez", 0, 0, 100);
    g_set.screen = stored_number("efeito_tela", 0, 0, 5);
    g_set.brightness = stored_number("brilho", 50, 10, 90);
    g_set.contrast = stored_number("contraste", 50, 10, 90);
    g_set.saturation = stored_number("saturacao", 50, 10, 90);
    for (const std::string &size : {stored("janela", ""), stored("tela", "")})
        for (int i = 0; i < kSizeCount; ++i)
            if (size == std::to_string(kSizes[i][0]) + "x" + std::to_string(kSizes[i][1])) g_window_size = i;
    apply_picture();
    ps2::kof::set_language(g_language);
}

// The commands were changed in the pause menu's page: the same change for the keys, since every command stays on its button.
void take_over(const ps2::kof::Table &table) {
    const auto action_of = [](std::uint16_t mask) {
        static const std::pair<std::uint16_t, int> list[] = {{0x8000, keymap::Square}, {0x1000, keymap::Triangle}, {0x4000, keymap::Cross}, {0x2000, keymap::Circle}, {0x0800, keymap::R1},
                                                             {0x0200, keymap::R2}, {0x0002, keymap::L3}, {0x0004, keymap::R3}, {0x0400, keymap::L1}, {0x0100, keymap::L2}};
        for (const auto &[m, a] : list) if (m == mask) return a;
        return -1;
    };
    const keymap::Config old = g_keys;
    std::vector<int> changed;
    for (std::size_t i = 0; i < table.size(); ++i) {
        const int to = action_of(ps2::kof::kFixed[i]), from = action_of(table[i]);
        const bool taken = std::find(table.begin(), table.end(), ps2::kof::kFixed[i]) != table.end();
        g_keys.inputs[to] = from >= 0 ? old.inputs[from] : taken ? std::vector<int>{} : old.inputs[to];
        g_keys.pad_inputs[to] = from >= 0 ? old.pad_inputs[from] : taken ? keymap::PadBind{} : old.pad_inputs[to];
        if (!(g_keys.inputs[to] == old.inputs[to]) || !(g_keys.pad_inputs[to] == old.pad_inputs[to])) changed.push_back(to);
    }
    if (changed.empty()) return;
    write_key_lines(changed);
    write_pad_lines(changed);
    make_icons();
    std::fprintf(stderr, "[kof] the pause menu changed %zu commands: their keys changed places\n", changed.size());
}

// at every pass of poll()
void tick() {
    if (!ps2::kof::on()) return;
    ps2::kof::Table table;
    if (ps2::kof::take_foreign_table(table)) take_over(table);
    if (const int voice = ps2::kof::new_voice(); voice >= 0) store({{"vozes", voice ? "en" : "jp"}});
    photo_pass();
    pointer_pass();
    if (ps2::kof::quit_asked() && g_page == Page::none) g_quit_open = true;
    if (g_quit_open && !ps2::kof::main_menu()) g_quit_open = false;  // the menu went away by itself
    const Page now = g_quit_open ? Page::quit : ps2::kof::wanted();
    if (now != g_page) {
        if (now != Page::none && !load_art()) return ps2::kof::leave();
        g_page = now;
        g_row = 0, g_col = g_page == Page::quit ? 1 : 0;
        g_stick = -1;
        g_capture = false;
        g_note.clear();
        for (bool &blocked : g_block_input) blocked = true;
        SDL_ShowCursor(g_page != Page::none ? SDL_ENABLE : SDL_DISABLE);
        std::fprintf(stderr, "[kof] page %d\n", static_cast<int>(g_page));
        g_dirty = false;
        menu_paint();
    }
    if (g_page == Page::none) return;
    const Uint32 ticks = SDL_GetTicks();
    static Uint32 painted = 0;
    if (g_dirty && ticks - painted >= 10) {  // however many steps came since: one picture
        g_dirty = false;
        painted = ticks;
        menu_paint();
    }
    if (g_capture) {
        const int left = (static_cast<int>(g_capture_until - ticks) + 999) / 1000;
        if (left <= 0) g_capture = false;
        if (left != g_capture_left) g_capture_left = left, g_dirty = true;
    } else if (!g_note.empty() && static_cast<Sint32>(ticks - g_note_end) >= 0) {
        g_note.clear();
        g_dirty = true;
    }
}

}  // namespace kofui
