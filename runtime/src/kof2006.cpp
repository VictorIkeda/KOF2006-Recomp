// The King of Fighters 2006 (SLUS-21365), see ps2/kof2006.hpp. All addresses are of its one boot program.
#include "ps2/kof2006.hpp"

#include <algorithm>
#include <atomic>
#include <cmath>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <mutex>
#include <string>
#include <string_view>
#include <utility>
#include <vector>

#include "ps2/memory.hpp"
#include "ps2/os.hpp"
#include "ps2/system.hpp"

namespace ps2::kof {
namespace {
// --- the main menu's scene and the submenu under it, both in the pool of the game's tasks ---
constexpr std::uint32_t kPool = 0x799100, kPoolEnd = 0x7AF000;  // (after a fight the menus lie past 0x7A0000)
constexpr std::uint32_t kOpen = 0x4804A0, kChoose = 0x4801F0, kGoButtons = 0x47FFC0;  // the scene's states: open the submenu, start its choice, start BUTTON CONFIG
constexpr std::uint32_t kStates = 0x47F000, kStatesEnd = 0x482400;
constexpr std::uint32_t kMenuUpdate = 0x47AC80, kMenuClosed = 0x47A690, kMenuDraw = 0x47B350;
constexpr std::uint32_t kButtonsUpdate = 0x49ADE0, kButtonsDraw = 0x49ACF0;       // BUTTON CONFIG of the main menu
constexpr std::uint32_t kPauseButtons = 0x4A07B0, kPauseButtonsDraw = 0x4A06F0;  // and of the pause menu, whose tasks lie further up
constexpr std::uint32_t kTasksEnd = kPoolEnd;
constexpr int kEntry = 5;  // GRAPHICS, the sixth

// OPTIONS: {count, places, frames, labels, glows}, and the lists of its cursor and its help lines
constexpr std::uint32_t kOptions = 0x6FAAF4, kCursorList = 0x6FAB34, kHelpList = 0x6FAB44;
constexpr std::uint32_t kPlaces = 0x6FA290, kFrame = 0x6F8DA0, kLabels = 0x6FA480, kGlow = 0x784D18;
constexpr std::uint32_t kExtra = 0x0A000000;                 // memory that only we have (extra_words): no console memory is free for good, the films use every hole
constexpr std::uint32_t kOurs = kExtra + kExtraWords - 0x1000;  // our lists, behind the texts
constexpr std::uint32_t kOldOurs = 0x764700;                    // where quick saves of older builds have them

constexpr std::uint32_t kTable = 0x81D630;  // player 1's commands, then vibration

std::atomic<int> g_wanted{0}, g_language{0};
std::atomic<bool> g_leave{false};
std::atomic<int> g_vibration{0}, g_vibration_new{-1};
std::mutex g_table_lock;
Table g_foreign{};
bool g_has_foreign = false;

void put32(std::uint32_t a, std::uint32_t v) {
    if (a - kExtra < kExtraWords) std::memcpy(extra_words() + (a - kExtra), &v, 4);
    else if (ld32(a) != v) st32(a, v);
}
void put16(std::uint32_t a, std::uint16_t v) {
    if (a - kExtra < kExtraWords) std::memcpy(extra_words() + (a - kExtra), &v, 2);
    else if (ld16(a) != v) st16(a, v);
}

std::uint32_t bits(float f) { std::uint32_t v; std::memcpy(&v, &f, 4); return v; }

// The sixth entry: new lists in the free place, and the menu pointed at them. False: this is not the memory it is made for.
bool add_entry() {
    static bool said = false;
    const std::uint32_t places = kOurs, frames = kOurs + 0x50, labels = kOurs + 0x70, glows = kOurs + 0x90, cursor = kOurs + 0xB0, help = kOurs + 0xE0, label = kOurs + 0x100;
    if (ld32(kOptions + 4) != places) {
        const bool known = (ld32(kOptions) == 5 && ld32(kOptions + 4) == kPlaces && ld32(kLabels) == 0x6FA2D0 && ld32(kCursorList) == 0x6FA4C0 && ld32(kHelpList) == 0x6FA4E0) ||
                           (ld32(kOptions) == 6 && ld32(kOptions + 4) == kOldOurs && ld32(kLabels) == 0x6FA2D0);
        if (!known) {
            if (!said) std::fprintf(stderr, "[kof] the OPTIONS menu is not as expected: no GRAPHICS entry\n");
            said = true;
            return false;
        }
    }
    for (std::uint32_t i = 0; i < 6; ++i) {
        put32(places + i * 12, bits(176.0f));
        put32(places + i * 12 + 4, bits(142.0f + 29.0f * static_cast<float>(i)));
        put32(places + i * 12 + 8, 0);
        put32(frames + i * 4, kFrame);
        put32(labels + i * 4, i < 5 ? ld32(kLabels + i * 4) : label);
        put32(glows + i * 4, kGlow);
        put16(cursor + i * 6, 0);
        put16(cursor + i * 6 + 2, static_cast<std::uint16_t>(i));
        put16(cursor + i * 6 + 4, static_cast<std::uint16_t>(i));
        put16(help + i * 2, static_cast<std::uint16_t>(i < 5 ? 14 + i : 5));  // 5: the help line of the network match, which has our words now
    }
    put16(cursor + 36, 0xFFFF);
    // the label: row 2 of the main menu's words (NETWORK MATCH, which this version does not use; the button pictures' pack has GRAPHICS there)
    const std::uint32_t word[] = {0x00040002, bits(40.0f), bits(1.0f), 0, 0, 0, 0x00050002, bits(40.0f), bits(1.0f), 0, 0, 1, 0xFFFFFFFF};
    for (std::uint32_t i = 0; i < 13; ++i) put32(label + i * 4, word[i]);
    put32(kOptions + 4, places);
    put32(kOptions + 8, frames);
    put32(kOptions + 12, labels);
    put32(kOptions + 16, glows);
    put32(kOptions, 6);
    put32(kCursorList, cursor);
    put32(kHelpList, help);
    if (!said) std::fprintf(stderr, "[kof] OPTIONS has GRAPHICS\n");
    said = true;
    return true;
}

// The main menu's seventh entry closes the game: the same lists with one more, the rows a little closer together.
constexpr std::uint32_t kMain = 0x6FAAE0, kMainCursor = 0x6FAB30, kMainHelp = 0x6FAB40, kOurMain = kOurs + 0x200;
bool main_entry() {
    static int state = 0;
    if (state < 0) return false;
    constexpr std::uint32_t places = kOurMain, frames = places + 0x60, labels = frames + 0x20, glows = labels + 0x20, cursor = glows + 0x20, help = cursor + 0x40, label = help + 0x10;
    constexpr std::uint32_t old_places = 0x6F9EB0, old_frames = 0x6FA190, old_labels = 0x6FA1B0, old_glows = 0x6FA230, old_cursor = 0x6FA250, old_help = 0x6FA278;
    if (ld32(kMain + 4) != places) {
        if (ld32(kMain) != 6 || ld32(kMain + 4) != old_places) return false;  // not loaded yet, or another memory
        const bool good = ld32(kMain + 8) == old_frames && ld32(kMain + 12) == old_labels && ld32(kMain + 16) == old_glows && ld32(kMainCursor) == old_cursor && ld32(kMainHelp) == old_help;
        if (!good) {
            std::fprintf(stderr, "[kof] the main menu is not as expected: no entry that closes the game\n");
            state = -1;
            return false;
        }
    }
    for (std::uint32_t i = 0; i < 7; ++i) {
        put32(places + i * 12, i < 6 ? ld32(old_places + i * 12) : bits(200.0f));
        put32(places + i * 12 + 4, bits(i < 6 ? 116.0f + 46.0f * static_cast<float>(i % 3) : 254.0f));
        put32(places + i * 12 + 8, 0);
        put32(frames + i * 4, ld32(old_frames + (i % 6) * 4));
        put32(labels + i * 4, i < 6 ? ld32(old_labels + i * 4) : label);
        put32(glows + i * 4, ld32(old_glows + (i % 6) * 4));
        put16(help + i * 2, i < 6 ? ld16(old_help + i * 2) : 4);  // 4: a line that no menu shows
    }
    for (std::uint32_t i = 0; i < 18; ++i) put16(cursor + i * 2, ld16(old_cursor + i * 2));
    for (std::uint32_t i = 0; i < 2; ++i) {  // both columns of the fourth row
        put16(cursor + 36 + i * 6, static_cast<std::uint16_t>(i));
        put16(cursor + 38 + i * 6, 3);
        put16(cursor + 40 + i * 6, 6);
    }
    put16(cursor + 48, 0xFFFF);
    const std::uint32_t word[] = {0x00040003, bits(48.0f), bits(5.0f), 0, 0, 0, 0x00050003, bits(48.0f), bits(5.0f), 0, 0, 1, 0xFFFFFFFF};  // the empty row 3 of the words
    for (std::uint32_t i = 0; i < 13; ++i) put32(label + i * 4, word[i]);
    put32(kMain + 4, places);
    put32(kMain + 8, frames);
    put32(kMain + 12, labels);
    put32(kMain + 16, glows);
    put32(kMain, 7);
    put32(kMainCursor, cursor);
    put32(kMainHelp, help);
    state = 1;
    return true;
}

void menus() {
    main_entry();
    std::uint32_t scene = 0;
    static int buttons_alive = 1000;  // frames since the game's own BUTTON CONFIG was there (the pause menu's)
    ++buttons_alive;
    for (std::uint32_t a = kPool; a < kTasksEnd; a += 0x100) {
        const std::uint32_t f = ld32(a);
        if (a < kPoolEnd && f >= kStates && f < kStatesEnd && ld32(a + 4) == 0 && (ld32(a + 0x6C) == 0 || (ld32(a + 0x6C) >= kPool && ld32(a + 0x6C) < kPoolEnd))) scene = a;
        if ((f == kButtonsUpdate && ld32(a + 4) == kButtonsDraw) || (f == kPauseButtons && ld32(a + 4) == kPauseButtonsDraw)) buttons_alive = 0;
    }
    int page = 0;
    if (scene && add_entry()) {
        const std::uint32_t menu = ld32(scene + 0x6C);
        const std::uint32_t f = menu ? ld32(menu) : 0;
        if ((f == kMenuUpdate || f == kMenuClosed) && ld32(menu + 4) == kMenuDraw && ld16(menu + 0x5E) == 1 && ld16(menu + 0x5C) == 6) {
            if (ld8(menu + 0x6F) != 6) st8(menu + 0x6F, 6);
            static bool buttons = false;
            const std::uint32_t state = ld32(scene);
            if (state == kGoButtons) {  // instead of the game's own page: wait as the sixth entry does
                buttons = true;
                st8(menu + 0x6D, kEntry);
                st32(scene, kChoose);
            } else if (state != kChoose) {
                buttons = false;
            }
            if (ld32(scene) == kChoose && ld8(menu + 0x6D) == kEntry) {
                page = static_cast<int>(buttons ? Page::controls : Page::graphics);
                if (g_leave.exchange(false)) {
                    if (buttons) st8(menu + 0x6D, 2);
                    buttons = false;
                    page = 0;
                    st32(scene, kOpen);
                }
            }
        }
    }
    if (!page) g_leave = false;
    g_wanted.store(page, std::memory_order_release);

    // the commands
    Table now;
    std::uint32_t seen = 0;
    bool sane = true;
    for (int i = 0; i < kCommands; ++i) {
        const std::uint16_t v = now[static_cast<std::size_t>(i)] = ld16(kTable + static_cast<std::uint32_t>(i) * 2);
        if (v & (v - 1)) sane = false;
        if (v & (seen | 0x0009u | 0x00F0u)) sane = false;  // no button twice, no direction, not Start or Select
        seen |= v;
    }
    if (!sane || !seen || buttons_alive < 2) return;
    if (now != kFixed) {
        if (buttons_alive < 120) {
            const std::lock_guard<std::mutex> hold(g_table_lock);
            g_foreign = now;
            g_has_foreign = true;
        }
        for (int i = 0; i < kCommands; ++i) put16(kTable + static_cast<std::uint32_t>(i) * 2, kFixed[static_cast<std::size_t>(i)]);
    }
    if (const int v = g_vibration_new.exchange(-1); v >= 0) put16(kTable + kCommands * 2, static_cast<std::uint16_t>(v));
    g_vibration.store(ld16(kTable + kCommands * 2) != 0, std::memory_order_relaxed);
}

float ldf(std::uint32_t a) { const std::uint32_t v = ld32(a); float f; std::memcpy(&f, &v, 4); return f; }
void stf(std::uint32_t a, float f) { st32(a, bits(f)); }

// --- the photo mode ---
// Its task keeps the point it looks at (+44), the distance (+50) and two angles (+54 up and down, +58 around) and sets the camera from them.
// It is given a point close in front of the eye, so the eye can be anywhere. The game's limits are taken out of its code by lines in the
// game's patch file (the launcher's folder says which).
constexpr std::uint32_t kPhotoUpdate = 0x4547F0, kPhotoEnd = 0x454FC0, kCamera = 0x798490;
constexpr float kNear = 15.0f;
std::atomic<bool> g_photo{false}, g_photo_reset{false};
std::atomic<std::uint16_t> g_photo_buttons{0};
std::mutex g_flight_lock;
Flight g_hold;
float g_turn_right = 0, g_turn_up = 0, g_zoom = 0;

struct View { float eye[3], pitch, yaw, zoom; } g_view, g_first;
float g_window[2];  // the camera's view window as the game set it
std::uint32_t g_photo_task = 0;
int g_photo_age = 0;

void photo_tick() {
    std::uint32_t task = 0;
    for (std::uint32_t a = kPool; a < kTasksEnd; a += 0x100)
        if (ld32(a) == kPhotoUpdate && ld32(a + 0x18) == kPhotoEnd) task = a;
    const std::uint32_t camera = ld32(kCamera);
    const bool camera_there = camera >= 0x100000 && camera < 0x1FFFF00;
    if (!task || !camera_there) {
        if (g_photo_task && camera_there && g_view.zoom != 1.0f) {  // the angle of view as it was
            for (std::uint32_t i = 0; i < 2; ++i) stf(camera + 0x68 + i * 4, g_window[i]), stf(camera + 0x70 + i * 4, 1.0f / g_window[i]);
        }
        g_photo_task = 0;
        g_photo = false;
        return;
    }
    if (task != g_photo_task) {
        g_photo_task = task;
        g_photo_age = 0;
        g_photo_buttons = 0;
    }
    if (++g_photo_age < 3) return;  // its first frames set it up
    if (g_photo_age == 3) {
        for (std::uint32_t i = 0; i < 3; ++i) g_view.eye[i] = ldf(task + 0x38 + i * 4);
        g_view.pitch = ldf(task + 0x54);
        g_view.yaw = ldf(task + 0x58);
        g_view.zoom = 1.0f;
        for (std::uint32_t i = 0; i < 2; ++i) g_window[i] = ldf(camera + 0x68 + i * 4);
        g_first = g_view;
        const std::lock_guard<std::mutex> hold(g_flight_lock);
        g_turn_right = g_turn_up = g_zoom = 0;
        g_hold = {};
        g_photo_reset = false;
        g_photo = true;
        std::fprintf(stderr, "[kof] photo mode: eye %.0f %.0f %.0f, angles %.0f %.0f\n", g_view.eye[0], g_view.eye[1], g_view.eye[2], g_view.pitch, g_view.yaw);
    }
    Flight hold;
    {
        const std::lock_guard<std::mutex> lock(g_flight_lock);
        hold = g_hold;
        g_view.yaw -= g_turn_right * g_view.zoom;  // zoomed in, the same push of the mouse turns less
        g_view.pitch += g_turn_up * g_view.zoom;
        g_view.zoom = std::clamp(g_view.zoom * std::pow(0.9f, g_zoom), 0.08f, 1.8f);
        g_turn_right = g_turn_up = g_zoom = 0;
    }
    if (g_photo_reset.exchange(false)) g_view = g_first;
    g_view.pitch = std::clamp(g_view.pitch, -88.5f, 88.5f);
    while (g_view.yaw > 180.0f) g_view.yaw -= 360.0f;
    while (g_view.yaw < -180.0f) g_view.yaw += 360.0f;
    const float p = g_view.pitch * 0.01745329252f, y = g_view.yaw * 0.01745329252f;
    const float back[3] = {std::cos(p) * std::sin(y), -std::sin(p), std::cos(p) * std::cos(y)}, right[3] = {std::cos(y), 0.0f, -std::sin(y)};
    const float step = 3.2f * hold.speed;
    for (int i = 0; i < 3; ++i) {
        g_view.eye[i] += step * (hold.right * right[i] - hold.forward * back[i] + (i == 1 ? hold.up : 0.0f));
        g_view.eye[i] = std::clamp(g_view.eye[i], -20000.0f, 20000.0f);
        stf(task + 0x44 + static_cast<std::uint32_t>(i) * 4, g_view.eye[i] - kNear * back[i]);
    }
    stf(task + 0x50, kNear);
    stf(task + 0x54, g_view.pitch);
    stf(task + 0x58, g_view.yaw);
    st8(task + 0x32, ld8(task + 0x31));  // no change of target under way
    for (std::uint32_t i = 0; i < 2; ++i) {
        const float w = g_window[i] * g_view.zoom;
        if (w > 0.0f) stf(camera + 0x68 + i * 4, w), stf(camera + 0x70 + i * 4, 1.0f / w);
    }
}

// --- the mouse in the menus, and the tour: both find the cursor and push the controller for the player ---
constexpr std::uint32_t kMainUpdate = 0x47D4A0, kMainDraw = 0x47B820, kSelectUpdate = 0x48B820, kStorySelect = 0x48C370, kStageUpdate = 0x492EF0;
constexpr std::uint16_t kUpButton = 0x0010, kRightButton = 0x0020, kDownButton = 0x0040, kLeftButton = 0x0080, kTriangleButton = 0x1000, kCircleButton = 0x2000,
                        kCrossButton = 0x4000, kStartButton = 0x0008;

std::atomic<bool> g_menus_there{false}, g_main_menu{false}, g_quit_asked{false};
std::atomic<int> g_key_mode{0};
bool g_on_exit = false;  // the main menu's cursor is on the entry that closes the game
std::mutex g_mouse_lock;
float g_mouse_x = -1, g_mouse_y = -1;
bool g_mouse_moved = false;
int g_clicks_ok = 0, g_clicks_back = 0, g_wheel = 0;

enum class Screen { none, menu, characters, stages, other };
struct Place { int col = 0, row = 0; bool operator==(const Place &) const = default; };
struct Cursor {
    Screen screen = Screen::none;
    Place at;
    float x = 226.0f, y = 83.0f, plate = 16.0f;  // the characters' grid, and the plate of the one who chooses
    bool choosing = true;  // the cursor moves (not the type or the colour of a character chosen already)
    int variant = 0;       // 1: his type is being chosen, 2: his colour (`at.col`: which)
    int kind = 0;          // the menu's number, or who chooses the character
    std::uint32_t task = 0;
};

Cursor find_cursor() {
    Cursor c;
    std::uint32_t select = 0;
    for (std::uint32_t a = kPool; a < kTasksEnd; a += 0x100) {
        const std::uint32_t f = ld32(a);
        if (!f) continue;
        if (a < kPoolEnd && f >= 0x47E000 && f < kStatesEnd && ld32(a + 4) == 0 && c.screen == Screen::none) c.screen = Screen::other;
        if ((f == kMainUpdate && ld32(a + 4) == kMainDraw) || (f == kMenuUpdate && ld32(a + 4) == kMenuDraw)) {
            if (ld8(a + 0x71) != 1) continue;
            c.screen = Screen::menu;
            c.at = {ld8(a + 0x6C), ld8(a + 0x6D)};
            c.kind = f == kMainUpdate ? 0 : 9;  // which of the four lists it moves on (the CHALLENGE menu's own number is 0, like the main menu's)
            for (std::uint32_t k = 1; k < 4; ++k) if (f != kMainUpdate && ld32(a + 0x54) == ld32(kMainCursor + k * 4)) c.kind = static_cast<int>(k);
            c.task = a;
        } else if (f == kSelectUpdate || f == kStorySelect) {
            select = a;
        } else if (f == kStageUpdate) {
            const int n = ld8(a + 0x6A);
            c.screen = Screen::stages;
            c.at = {n & 1, n >> 1};
            c.task = a;
        }
    }
    if (select && c.screen != Screen::stages) {
        c.screen = Screen::characters;
        c.choosing = false;
        c.x = ldf(select + 0x7C), c.y = ldf(select + 0x80);
        for (std::uint32_t a = kPool; a < kTasksEnd; a += 0x100) {
            if (ld32(a) || ld32(a + 4) || ld32(a + 0x14) != select || ld32(a + 0x40) != a + 0x170 || ld8(a + 0x47) != 2) continue;
            c.at = {ld8(a + 0x171), ld8(a + 0x172)};
            const int step = ld8(a + 0x194);
            c.choosing = step == 2;
            c.variant = step == 9 ? 1 : step == 7 ? 2 : 0;
            if (c.variant) c.at = {ld8(a + (c.variant == 1 ? 0x176 : 0x175)), 0};
            c.kind = ld8(a + 0x18A);  // 1: the left side, 2: the right one
            c.plate = ldf(a + 0x4C);
            c.task = a;
        }
    }
    return c;
}

// The place under a point of the picture; false: none.
bool place_at(const Cursor &c, float x, float y, Place &to) {
    if (c.screen == Screen::menu) {
        if (c.kind > 3) return false;
        const std::uint32_t k = static_cast<std::uint32_t>(c.kind), count = ld32(0x6FAAE0 + k * 20), places = ld32(0x6FAAE4 + k * 20), list = ld32(0x6FAB30 + k * 4);
        const auto readable = [](std::uint32_t p) { return (p >= 0x100000 && p <= 0x1FFF000) || (p >= kExtra && p < kExtra + kExtraWords); };  // the game's list or ours
        if (count > 12 || !readable(places) || !readable(list)) return false;
        for (std::uint32_t e = 0; e < count; ++e) {
            const std::uint16_t col = ld16(list + e * 6), row = ld16(list + e * 6 + 2), i = ld16(list + e * 6 + 4);
            if (col == 0xFFFF || i >= count) return false;
            const float px = ldf(places + i * 12), py = ldf(places + i * 12 + 4);
            float right = k == 1 || k == 3 ? px + 290.0f : k == 0 && i == 6 ? px + 240.0f : 612.0f, height = 42.0f;
            for (std::uint32_t j = 0; j < count; ++j) {
                const float ox = ldf(places + j * 12), oy = ldf(places + j * 12 + 4);
                if (std::fabs(oy - py) < 4.0f && ox > px) right = std::min(right, ox);
                if (std::fabs(ox - px) < 60.0f && oy > py + 4.0f) height = std::min(height, oy - py);
            }
            if (x >= px + 4 && x < right && y >= py && y < py + height) {
                to = {col, row};
                return true;
            }
        }
        return false;
    }
    if (c.variant) {  // the plate below the character: NORMAL ANOTHER, A B C D
        x -= c.plate - 16.0f;
        if (y < 304 || y > 358) return false;
        if (c.variant == 1) {
            if (x < 46 || x > 186) return false;
            to = {x < 107 ? 0 : 1, 0};
        } else {
            if (x < 64 || x > 194) return false;
            to = {std::clamp(static_cast<int>(std::lround((x - 82.0f) / 32.0f)), 0, 3), 0};
        }
        return true;
    }
    if (c.screen == Screen::characters) {
        const int row = static_cast<int>(std::floor((y - c.y - 0.5f) / 28.1f));
        const int col = static_cast<int>(std::floor((x - c.x) / 48.0f));
        if (row < 0 || row > 9 || col < 0 || col > 3) return false;
        if ((col == 0 || col == 3) && (row < 3 || row > 5)) return false;
        to = {row == 9 ? 1 : col, row};
        return true;
    }
    if (c.screen == Screen::stages) {
        const int col = x >= 408 && x < 502 ? 0 : x >= 505 && x < 600 ? 1 : -1;
        if (col < 0) return false;
        const int row = static_cast<int>(std::floor((y - (col ? 112.0f : 99.0f)) / 28.2f));
        if (row < 0 || row > (col ? 7 : 8)) return false;
        to = {col, row};
        return true;
    }
    return false;
}

struct Hand {  // presses the buttons, one after the other, each let go before the next
    std::uint16_t button = 0;
    int down = 0, rest = 0;
    bool free() const { return !down && !rest; }
    void press(std::uint16_t b, int frames = 3, int pause = 3) { button = b, down = frames, rest = pause; }
} g_hand;

Place g_to;
bool g_going = false;
int g_steps = 0;

// One push towards the place; true: there (or it cannot be reached).
bool go(const Cursor &c) {
    if (!g_going) return true;
    const bool last_row = c.screen == Screen::characters && g_to.row == 9 && c.at.row == 9;
    if (c.at == g_to || last_row || ++g_steps > 26 || !(c.choosing || c.variant)) {
        g_going = false;
        return true;
    }
    int dx = g_to.col - c.at.col, dy = g_to.row - c.at.row;
    if (c.screen == Screen::characters) {  // the outer columns have three rows only: into the middle first, out of it last
        if (dy && (c.at.col == 0 || c.at.col == 3)) dx = c.at.col == 0 ? 1 : -1, dy = 0;
        else if (dy) dx = 0;
    } else if (dx) {
        dy = 0;
    }
    g_hand.press(dx > 0 ? kRightButton : dx < 0 ? kLeftButton : dy > 0 ? kDownButton : kUpButton, 2, 2);
    return false;
}

void start_going(Place to) {
    g_to = to;
    g_going = true;
    g_steps = 0;
}

void mouse_tick(const Cursor &c) {
    static bool ok_wanted = false;
    float x, y;
    bool moved, back;
    int turn = 0;
    {
        const std::lock_guard<std::mutex> lock(g_mouse_lock);
        x = g_mouse_x, y = g_mouse_y;
        moved = std::exchange(g_mouse_moved, false);
        if (g_clicks_ok) g_clicks_ok = 0, ok_wanted = true, moved = true;
        back = std::exchange(g_clicks_back, 0) != 0;
        if (g_hand.free() && g_wheel) turn = g_wheel > 0 ? 1 : -1, g_wheel -= turn;
    }
    if (c.screen == Screen::none || c.screen == Screen::stages || g_wanted.load()) {  // (the stages are chosen without the mouse)
        ok_wanted = g_going = false;
        return;
    }
    static Screen last = Screen::none;
    static int variant = 0;
    if (std::exchange(last, c.screen) != c.screen) g_going = false;
    if (std::exchange(variant, c.variant) != c.variant) g_going = false;
    Place to;
    const bool over = (c.choosing || c.variant) && place_at(c, x, y, to);
    if (moved && over && !(to == g_to && g_going)) start_going(to);
    if (back) {
        g_going = ok_wanted = false;
        g_hand.press(kTriangleButton);
        return;
    }
    if (!g_hand.free()) return;
    if (turn) {
        g_going = false;
        g_hand.press(c.variant ? (turn > 0 ? kLeftButton : kRightButton) : turn > 0 ? kUpButton : kDownButton);
        return;
    }
    if (!go(c)) return;
    if (ok_wanted) {
        ok_wanted = false;
        const bool list = c.screen == Screen::menu || c.screen == Screen::stages || (c.screen == Screen::characters && c.choosing);
        if (!list || (over && c.at == to) || (over && to.row == 9)) g_hand.press(kCrossButton);
    }
}

// --- the tour ---
struct Tour {
    std::string file;
    int fight = 0, fights = 24, wait = 0, frames = 0, since = 0, stage_frames = 0;
    bool in_fight = false;
    int colour = 0, asked = 0, moved = 0;  // moved: the frame of the last fight that began or ended
    int away = 0;  // pushes since the menus went away for this fight
    std::uint32_t random = 12345;
    std::uint32_t dice() { return random = random * 1664525u + 1013904223u, random >> 12; }
} g_tour;

void tour_note(const char *state) {
    if (std::FILE *f = os::open(g_tour.file, "wb")) {
        std::fprintf(f, "%d %d %s\n", g_tour.fight, g_tour.fights, state);
        std::fclose(f);
    }
}

void tour_tick(const Cursor &c) {
    Tour &t = g_tour;
    static Screen last = Screen::none;
    static int kind = 0;
    if (++t.frames == 1) tour_note("on");
    if (t.frames % 1200 == 0) std::fprintf(stderr, "[kof] tour: frame %d, screen %d, fight %d, %s %d\n", t.frames, static_cast<int>(c.screen), t.fight, t.in_fight ? "in it" : "before it", t.stage_frames);
    if (last != c.screen || kind != c.kind) last = c.screen, kind = c.kind, t.since = 0, g_going = false;
    ++t.since;
    if (!g_hand.free()) return;
    if (t.frames - t.moved > 9000 && t.fight && c.screen == Screen::none && !t.in_fight) {  // no menu for long: a fight all the same
        t.in_fight = true, t.stage_frames = 330, t.away = 40, t.moved = t.frames - 4500;
        return;
    }
    if (t.frames - t.moved > 12000) {
        tour_note(t.fight >= 8 ? "done" : "stuck");  // eight: every stage there is at first
        halt("the tour is stuck");
        return;
    }
    if (t.in_fight) {
        if (c.screen != Screen::none) {
            if (t.away < 40) {  // still at the stage (its second question), or the menus come and go while the fight loads
                if (c.screen == Screen::stages && ++t.asked == 7) start_going({0, 0});  // a stage that is locked yet: RANDOM instead
                if (go(c)) g_hand.press(kCrossButton, 3, 60);
                return;
            }
            t.in_fight = false;  // back in the menus
            t.moved = t.frames;
            ++t.fight;
            tour_note("on");
            std::fprintf(stderr, "[kof] tour: %d of %d fights\n", t.fight, t.fights);
            if (t.fight >= t.fights) {
                tour_note("done");
                halt("the tour is over");
            }
            return;
        }
        const int f = ++t.stage_frames;  // counted between two pushes, so slower than the game's frames
        ++t.away;
        if (f < 60) { if (f % 12 == 0) g_hand.press(kCrossButton, 3, 20); else g_hand.press(0, 1, 12); return; }
        if (f < 330) {
            static const std::uint16_t moves[] = {kLeftButton, kRightButton, kRightButton, kDownButton, kUpButton, kDownButton | kRightButton, kDownButton | kLeftButton};
            static const std::uint16_t hits[] = {0x8000, 0x4000, 0x1000, 0x2000, 0x0800, 0x0200, 0x0100, 0x0400, 0x0002, 0x0004};
            const std::uint32_t d = t.dice();
            g_hand.press(static_cast<std::uint16_t>((d & 1 ? moves[(d >> 1) % 7] : 0) | (d & 2 || !(d & 1) ? hits[(d >> 5) % 10] : 0)), 3, 1);
            return;
        }
        const int step = (f - 330) % 60;  // pause, the last entry, yes
        if (step == 0) g_hand.press(kStartButton, 3, 60);
        else if (step == 1) g_hand.press(kUpButton, 3, 20);
        else if (step == 2) g_hand.press(kCrossButton, 3, 20);
        else if (step == 3) g_hand.press(kLeftButton, 3, 20);  // the question starts at NO
        else if (step == 4) g_hand.press(kCrossButton, 3, 90);
        else if (step == 30) g_hand.press(kTriangleButton, 3, 60);  // something else was open: out of it, and again
        else g_hand.press(0, 1, 5);
        return;
    }
    switch (c.screen) {
    case Screen::menu:
        if (t.since < 30) return;
        if (c.kind != 0) { g_hand.press(kTriangleButton, 3, 30); return; }
        if (!g_going && !(c.at == Place{1, 0})) start_going({1, 0});
        if (go(c)) g_hand.press(kCrossButton, 3, 60);
        return;
    case Screen::characters: {
        if (t.since < 40) return;
        static Place want;
        static int for_fight = -1, for_kind = -1;
        if (!c.choosing) {  // his type and his colour (another one, now and then: two of the same cannot have the same)
            g_hand.press(c.variant == 2 && ++t.colour % 6 == 5 ? kRightButton : kCrossButton, 3, 25);
            return;
        }
        if (for_fight != t.fight || for_kind != c.kind) {
            for_fight = t.fight, for_kind = c.kind;
            const int n = (t.fight * 2 + (c.kind == 2 ? 1 : 0)) % 24;
            want = n < 18 ? Place{1 + n % 2, n / 2} : Place{n < 21 ? 0 : 3, 3 + n % 3};
            if (!(c.at == want)) start_going(want);
        }
        if (go(c)) g_hand.press(kCrossButton, 3, 25);
        return;
    }
    case Screen::stages: {
        if (t.since < 40) return;
        const int n = 1 + t.fight % 16;
        const Place want{n & 1, n >> 1};
        if (!g_going && !(c.at == want) && t.since == 40) start_going(want);
        if (go(c)) {
            g_hand.press(kCrossButton, 3, 90);
            t.in_fight = true;
            t.moved = t.frames;
            t.stage_frames = t.away = t.asked = 0;
        }
        return;
    }
    case Screen::other: g_hand.press(t.since > 300 ? kCrossButton : 0, 3, 30); return;
    case Screen::none: g_hand.press(t.since % 5 == 4 ? kCrossButton : kStartButton, 3, 40); return;
    }
}

// Which keys the keyboard has: 0 the player's own (a fight), 1 those of the menus, 2 anything else (the title, the films, the story's text).
int key_mode() {
    bool fight = false, front = false, pause = false;
    for (std::uint32_t a = kPool; a < kTasksEnd; a += 0x100) {
        const std::uint32_t f = ld32(a), d = ld32(a + 4);
        if (!f) continue;
        if (d == 0x476E00) fight = true;                                               // the life bars
        if (f == 0x47A3C0) front = true;                                               // the bars of the menus outside a fight
        if (d >= 0x49C000 && d < 0x4A4000 && f >= 0x49C000 && f < 0x4A4800) pause = true;  // the pause menu and all that it opens
    }
    return front || pause ? 1 : fight ? 0 : 2;
}

// The voices, Japanese or English (VOICE STYLE in SOUND OPTIONS), as the launcher wants them. The game takes the choice from the memory card's
// save, or from its own defaults. Two words of the program are patched (isos/patches, [Widescreen 16:9]) so that the save's byte is read through a
// pointer in a free word of its data: it points at the save, as before, until this points it at the default, which holds what is wanted.
constexpr std::uint32_t kVoice = 0x785EFF, kVoiceDefault = 0x7857F3, kVoiceFrom = 0x7857F4;
std::atomic<int> g_voice{-1}, g_voice_new{-1};  // -1: not ours to say

void voices_tick() {
    const int wanted = g_voice.load(std::memory_order_relaxed);
    if (wanted < 0 || (ld32(0x7857E8) != 0x00010103)) return;  // the defaults are not there yet
    if (ld8(kVoiceDefault) != wanted) st8(kVoiceDefault, static_cast<std::uint8_t>(wanted));
    put32(kVoiceFrom, kVoiceDefault);
    static int options = 0;  // SOUND OPTIONS is there, or was a moment ago: what changes now is the player's choice
    if (options) --options;
    for (std::uint32_t a = kPool; a < kTasksEnd; a += 0x100)
        if (const std::uint32_t f = ld32(a); f >= 0x494200 && f < 0x494800) options = 30;
    const int now = ld8(kVoice);
    if (options && now != wanted && now <= 1) g_voice = now, g_voice_new = now;
}

void menus_tick() {
    const Cursor c = find_cursor();
    g_menus_there.store(c.screen != Screen::none && c.screen != Screen::stages, std::memory_order_relaxed);
    const bool main = c.screen == Screen::menu && c.kind == 0;
    g_main_menu.store(main, std::memory_order_relaxed);
    g_on_exit = main && c.at.row == 3;
    g_key_mode.store(key_mode(), std::memory_order_relaxed);
    static const bool talk = os::env("PS2_KOF_LOG") == "1" || touring();
    if (talk) {
        static Cursor was;
        static std::uint32_t words[2];
        const std::uint32_t now[2] = {c.task ? ld32(c.task + 0x184) : 0, c.task ? ld32(c.task + 0x188) : 0};
        if (was.screen != c.screen || !(was.at == c.at) || was.kind != c.kind || was.choosing != c.choosing || (c.screen == Screen::characters && (now[0] != words[0] || now[1] != words[1])))
            std::fprintf(stderr, "[kof] screen %d kind %d at %d,%d choosing %d (%x %x) task %x\n", static_cast<int>(c.screen), c.kind, c.at.col, c.at.row, c.choosing, now[0], now[1], c.task);
        was = c, words[0] = now[0], words[1] = now[1];
    }
    if (g_hand.down) --g_hand.down;
    else if (g_hand.rest) --g_hand.rest;
    if (touring()) tour_tick(c);
    else mouse_tick(c);
}

// --- the words ---
// The game's messages lie in files that start with TXTD, 0, how many there are, 1 and the place of every message from the file's start. <PS2_PROMPTS>/ui/
// texto_<language>.bin has other words for them, of any length: they lie past the end of the console's memory (kWords, memory.cpp reads them
// there), and the file's places point at them. The file says what the places were, so a file is known whoever changed it (another language, a saved state).
struct TextFile {
    std::vector<std::uint32_t> places;                             // as they are on the disc
    std::vector<std::pair<std::uint32_t, std::uint32_t>> changed;  // number, place in the words
};
std::vector<TextFile> g_files;
constexpr std::uint32_t kWords = 0x0A000000, kTextSign = 0x44545854;

void load_words(int language) {
    static constexpr const char *kNames[] = {"en", "pt", "es"};
    g_files.clear();
    const std::string path = os::env("PS2_PROMPTS") + "/ui/texto_" + kNames[std::clamp(language, 0, 2)] + ".bin";
    std::FILE *f = os::open(path, "rb");
    if (!f) {
        std::fprintf(stderr, "[kof] no words: %s\n", path.c_str());
        return;
    }
    std::vector<std::uint32_t> all;
    std::uint32_t head[3] = {};  // KTX1, words of 32 bits that follow, bytes of text after them
    bool good = std::fread(head, 4, 3, f) == 3 && head[0] == 0x3158544B && head[1] < 1000000 && head[2] <= kExtraWords - 0x1000;
    if (good) {
        all.resize(head[1]);
        good = std::fread(all.data(), 4, all.size(), f) == all.size();
        std::vector<std::uint8_t> text(head[2]);
        good = good && std::fread(text.data(), 1, text.size(), f) == text.size();
        if (good) std::memcpy(extra_words(), text.data(), text.size());
    }
    std::fclose(f);
    for (std::size_t at = 0; good && at + 2 <= all.size();) {
        TextFile t;
        const std::size_t count = all[at], changed = all[at + 1];
        at += 2;
        if (at + count + changed * 2 > all.size()) break;
        t.places.assign(all.begin() + static_cast<std::ptrdiff_t>(at), all.begin() + static_cast<std::ptrdiff_t>(at + count));
        at += count;
        for (std::size_t i = 0; i < changed; ++i, at += 2) t.changed.emplace_back(all[at], all[at + 1]);
        g_files.push_back(std::move(t));
    }
    std::fprintf(stderr, "[kof] words: %s, %zu files\n", kNames[std::clamp(language, 0, 2)], g_files.size());
}

void give_words(std::uint32_t base) {
    const std::uint32_t count = ld32(base + 8);
    if (ld32(base + 4) != 0 || ld32(base + 12) != 1 || count == 0 || count > 4096 || base + 16 + count * 4 > kRamSize) return;
    for (const TextFile &t : g_files) {
        if (t.places.size() != count) continue;
        bool same = true;
        for (std::uint32_t i = 0; same && i < count; ++i) {
            const std::uint32_t v = ld32(base + 16 + i * 4);
            same = v == t.places[i] || v + base - kWords < kExtraWords;
        }
        if (!same) continue;
        std::vector<std::uint32_t> want = t.places;
        for (const auto &[number, place] : t.changed) if (number < count) want[number] = kWords + place - base;
        for (std::uint32_t i = 0; i < count; ++i) put32(base + 16 + i * 4, want[i]);
        return;
    }
}

void messages() {
    static int loaded = -1;
    if (const int wanted = g_language.load(); wanted != loaded) load_words(loaded = wanted);
    if (g_files.empty()) return;
    // the whole memory every fourth frame; the files start at multiples of 16 bytes
    static std::uint32_t sweep = 0;
    const std::uint32_t part = kRamSize / 4, from = sweep;
    sweep = (sweep + part) % kRamSize;
    for (std::uint32_t a = from; a < from + part; a += 64) {
        const std::uint8_t *p = g_ram + a;
        const auto word = [&](std::uint32_t i) { std::uint32_t v; std::memcpy(&v, p + i, 4); return v; };
        if (word(0) != kTextSign && word(16) != kTextSign && word(32) != kTextSign && word(48) != kTextSign) [[likely]] continue;
        for (std::uint32_t i = 0; i < 64; i += 16) if (word(i) == kTextSign) give_words(a + i);
    }
}
}

bool on() {
    static const bool wanted = os::env("PS2_KOF_UI") == "1";
    return wanted;
}

void tick() {
    if (!on()) return;
    menus();
    photo_tick();
    menus_tick();
    voices_tick();
    messages();
}

bool photo() { return g_photo.load(std::memory_order_relaxed); }
void fly(const Flight &hold, float turn_right, float turn_up, float zoom) {
    const std::lock_guard<std::mutex> lock(g_flight_lock);
    g_hold = hold;
    g_turn_right += turn_right, g_turn_up += turn_up, g_zoom += zoom;
}
void photo_reset() { g_photo_reset = true; }
void photo_buttons(std::uint16_t pressed) { g_photo_buttons = pressed; }

bool main_menu() { return g_main_menu.load(std::memory_order_relaxed); }
bool quit_asked() { return g_quit_asked.exchange(false); }
int keys_wanted() { return g_key_mode.load(std::memory_order_relaxed); }
void set_language(int which) { g_language = which; }
void set_voice(int which) { g_voice = which; }
int new_voice() { return g_voice_new.exchange(-1); }
bool pointer_screen() { return g_menus_there.load(std::memory_order_relaxed); }
void point(float x, float y) {
    const std::lock_guard<std::mutex> lock(g_mouse_lock);
    g_mouse_x = x, g_mouse_y = y, g_mouse_moved = true;
}
void click(bool confirm) {
    const std::lock_guard<std::mutex> lock(g_mouse_lock);
    ++(confirm ? g_clicks_ok : g_clicks_back);
}
void wheel(int steps) {
    const std::lock_guard<std::mutex> lock(g_mouse_lock);
    g_wheel = std::clamp(g_wheel + steps, -4, 4);
}

bool touring() {
    static const bool yes = [] { g_tour.file = os::env("PS2_KOF_TOUR"); return on() && !g_tour.file.empty(); }();
    return yes;
}

bool override_pad(std::uint16_t &buttons, std::uint8_t (&axes)[4]) {
    static bool was = false;
    if (!on()) return false;
    const bool ours = g_photo.load() || g_hand.down || touring();
    if (g_photo.load()) {
        buttons = g_photo_buttons.load();
        std::memset(axes, 0x80, 4);
    } else if (g_hand.down || touring()) {
        buttons = g_hand.down ? g_hand.button : 0;
        std::memset(axes, 0x80, 4);
    }
    static bool held = false;
    if (g_on_exit && !touring()) {  // the entry that closes the game: the window asks, the game never sees the button
        constexpr std::uint16_t ok = kCrossButton | kCircleButton | kStartButton;
        const bool now = (buttons & ok) != 0;
        if (now && !held) g_quit_asked = true;
        held = now;
        if (now) {
            buttons = static_cast<std::uint16_t>(buttons & ~ok);
            was = true;
            return true;
        }
    } else {
        held = false;
    }
    return std::exchange(was, ours) || ours;  // once more after the last one, so that the player's own come back
}

Page wanted() { return static_cast<Page>(g_wanted.load(std::memory_order_acquire)); }
void leave() { g_leave = true; }
bool vibration() { return g_vibration.load(std::memory_order_relaxed) != 0; }
void set_vibration(bool v) { g_vibration = v; g_vibration_new = v; }

bool take_foreign_table(Table &table) {
    const std::lock_guard<std::mutex> hold(g_table_lock);
    if (!g_has_foreign) return false;
    table = g_foreign;
    g_has_foreign = false;
    return true;
}
}
