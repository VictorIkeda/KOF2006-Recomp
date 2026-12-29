#pragma once
#include <cstdint>

namespace ps2 {
// Display-only options, independent of emulated GS state and save states.
// bit 0: edge antialiasing.
// bit 2: sharp enlargement (cubic plus light contrast-adaptive sharpening), the other two bits are not used with it.
// bit 1: soft enlargement (a smooth blend everywhere) instead of the sharp one (hard pixels, only their borders blend).
void set_video_options(std::uint32_t options);
std::uint32_t video_options();
void set_video_scale(std::uint32_t scale);
std::uint32_t video_scale();
// Deinterlace mode for the Classic GPU present pass: 0 = auto (an interlaced picture's two fields
// blended), 1 = off (the field alone), 2 = blend (each picture blended over three of its own lines).
void set_deinterlace_mode(int mode);
int deinterlace_mode();
// The PCSX2 texture pack: whether one was loaded at start-up, and whether its replacements are drawn (the F1 menu switches it live).
void set_tex_pack_loaded(bool loaded);
bool tex_pack_loaded();
void set_tex_pack_on(bool on);
bool tex_pack_on();
// Button prompts (PS2_PROMPTS=<folder>): which device's pictures replace the game's own button icons, by the last one used. The folder
// holds one texture pack per device: keyboard, xbox, playstation. The PCSX2 renderer changes over at the next picture.
enum class Prompts : int { keyboard, xbox, playstation };
void set_prompts(Prompts device);
Prompts prompts();
const char *prompts_name(Prompts device);  // the name of its folder
// F7 with PS2_PROMPTS set: write the textures the picture shows, and the picture, into <folder>/captura.
void request_prompt_capture();
bool take_prompt_capture();
void request_prompt_reload();  // the files of the folders are new ones: read them again
bool take_prompt_reload();
// What the player sets of PCSX2's renderer while the game runs. It takes the new ones over at the next picture.
struct PictureSettings {
    int present = -1;      // 0 at once, 1 waits for the screen (FIFO), 2 mailbox; -1 as it started
    int blend = -1;        // how exact effects are, 0 to 5; -1 the renderer's own choice
    int anisotropy = 0;    // 0, 2, 4, 8, 16
    int filter = 2;        // textures: 0 hard pixels, 1 all smooth, 2 as the game asks, 3 smooth but for 2D
    int sharpen = 0;       // 0 off to 100
    int brightness = 50, contrast = 50, saturation = 50;  // 1 to 100, 50 as the game is
    int screen = 0;        // 0 plain, 1 scanlines, 5 a tube television
    bool twice = false;    // 120 pictures a second: one worked out between every two of the game's (Direct3D 12 only)
    bool operator==(const PictureSettings &) const = default;
};
void set_picture_settings(const PictureSettings &settings);
bool take_picture_settings(PictureSettings &settings);  // the renderer: true when there are new ones
}
