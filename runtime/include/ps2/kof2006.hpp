#pragma once
// The King of Fighters 2006 (SLUS-21365): what makes its menus those of a computer game. Only with PS2_KOF_UI=1 (the launcher sets it).
//  - OPTIONS gets a sixth entry, GRAPHICS; it and BUTTON CONFIG open a page that the window draws over the game (host/kof_pages.cpp);
//  - the game's ten commands of player 1 stay on fixed buttons of the console's controller, so that a key of keys.ini means one command;
//  - the messages come in the player's language, from files of their own (PS2_PROMPTS/ui); the main menu gets an entry that closes the game;
//  - in the menus the keyboard has fixed keys.
#include <array>
#include <cstdint>

namespace ps2 {
// Words for the game past the end of the console's memory, at 0x0A000000 (kof2006.cpp writes them, memory.cpp reads them there).
inline constexpr std::uint32_t kExtraWords = 0x400000;
std::uint8_t *extra_words();
}

namespace ps2::kof {
enum class Page : int { none, graphics, controls, quit };  // quit: only the window's, the game never asks for it

// The commands in the order of the game's table, and the controller button each of them stays on.
constexpr int kCommands = 10;  // light punch, strong punch, light kick, strong kick, LP+LK, SP+SK, step back, step front, taunt, sabaki
using Table = std::array<std::uint16_t, kCommands>;
inline constexpr Table kFixed = {0x8000, 0x1000, 0x4000, 0x2000, 0x0800, 0x0200, 0x0002, 0x0004, 0x0400, 0x0100};

bool on();
void tick();         // at every vertical blank, on the emulation thread

// For the window's thread:
Page wanted();       // the page the game waits for, none: no page (anymore)
void leave();        // back to OPTIONS
bool vibration();
void set_vibration(bool on);
// The photo mode (Select in the pause menu): the camera flies freely. `forward`, `right` and `up` are -1 to 1 and hold until they are set anew;
// the turns (degrees) and the zoom (steps of the wheel) add up until the game takes them.
struct Flight { float forward = 0, right = 0, up = 0, speed = 1; };
bool photo();
void fly(const Flight &hold, float turn_right, float turn_up, float zoom);
void photo_reset();
void photo_buttons(std::uint16_t pressed);  // what the game's own controller sees in the photo mode

bool main_menu();             // its first page is there: Esc asks whether to close the game
bool quit_asked();            // once: the player chose the entry that closes the game
int keys_wanted();            // 0 the player's own keys (a fight), 1 the menus' fixed ones, 2 the player's own and Enter to go on
void set_voice(int which);     // the voices: 0 Japanese, 1 English, -1 as the save says
int new_voice();               // what the player chose in SOUND OPTIONS since the last call, or -1
void set_language(int which);  // 0 English, 1 Portuguese, 2 Spanish

// The mouse in the main menu and all that comes from it except the choice of the stage: where it points, in a picture of 640 x 448, and its clicks.
bool pointer_screen();
void point(float x, float y);
void click(bool confirm);  // false: back
void wheel(int steps);     // up is positive

// The tour (PS2_KOF_TOUR=<file for its progress>): fights by itself on every stage, to meet the shaders before the player does.
bool touring();
// The emulation thread, as it takes over the controllers: true when port 1 gets these buttons instead.
bool override_pad(std::uint16_t &buttons, std::uint8_t (&axes)[4]);

bool take_foreign_table(Table &table);  // the player changed the commands in the pause menu's own page: the buttons he chose
}
