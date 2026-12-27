/*
 * 16 KB ELF page-aligned replacement for Silk.NET.Windowing.Sdl's libmain.so
 * (which ships an NDK r21e 4 KB-aligned stub inside Silk.NET.Windowing.Sdl.aar).
 *
 * Exports the exact ABI consumed by Silk.NET.Windowing.Sdl.Android.SilkActivity:
 *   - CurrentMain : global function pointer (void (*)(void))
 *   - sdSetMain   : sets CurrentMain before SDLActivity invokes SDL_main
 *   - SDL_main    : invokes CurrentMain() and returns 0, or -1 if unset
 */

typedef void (*MainFunc)(void);

MainFunc CurrentMain = 0;

__attribute__((visibility("default")))
void sdSetMain(MainFunc main_fn) {
    CurrentMain = main_fn;
}

__attribute__((visibility("default")))
int SDL_main(int argc, char *argv[]) {
    (void)argc;
    (void)argv;
    if (CurrentMain) {
        CurrentMain();
        return 0;
    }
    return -1;
}
