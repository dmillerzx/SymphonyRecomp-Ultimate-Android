# 📱 SymphonyRecomp Ultimate — Community Android & Handheld Port

<p align="center">
  <a href="https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/releases/latest">
    <img src="https://img.shields.io/github/v/release/dmillerzx/SymphonyRecomp-Ultimate-Android?label=Latest%20Android%20APK&color=brightgreen&style=for-the-badge" alt="Latest Android APK">
  </a>
  <a href="https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/releases">
    <img src="https://img.shields.io/badge/Platform-Android%20arm64--v8a-blue?style=for-the-badge&logo=android" alt="Platform: Android arm64-v8a">
  </a>
  <img src="https://img.shields.io/badge/Graphics-OpenGL%20ES%201080p%2060FPS-red?style=for-the-badge&logo=opengl" alt="OpenGL ES 1080p 60FPS">
  <a href="https://apps.obtainium.imranr.dev/redirect?r=obtainium://add/https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android">
    <img src="https://img.shields.io/badge/Updates-Obtainium%20Ready-purple?style=for-the-badge" alt="Obtainium Ready">
  </a>
  <img src="https://img.shields.io/badge/Verified-Retroid%20Pocket%205-blueviolet?style=for-the-badge" alt="Verified on Retroid Pocket 5">
  <a href="https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/blob/android-port-ultimate/LICENSE">
    <img src="https://img.shields.io/github/license/dmillerzx/SymphonyRecomp-Ultimate-Android?style=for-the-badge&color=lightgrey" alt="License">
  </a>
  <img src="https://img.shields.io/badge/Game%20Data-BYOD%20Required-blue?style=for-the-badge" alt="BYOD Required">
  <a href="https://github.com/sponsors/dmillerzx">
    <img src="https://img.shields.io/badge/Sponsor-%40dmillerzx-pink?style=for-the-badge&logo=githubsponsors" alt="Sponsor @dmillerzx">
  </a>
  <a href="https://ko-fi.com/dmillerzx">
    <img src="https://img.shields.io/badge/Ko--fi-%40dmillerzx-FF5E5B?style=for-the-badge&logo=ko-fi&logoColor=white" alt="Ko-fi @dmillerzx">
  </a>
  <a href="https://droidports.com/games/castlevania-sotn-ultimate-recomp/">
    <img src="https://img.shields.io/badge/Listed%20on-DroidPorts-2ea44f?style=for-the-badge" alt="Listed on DroidPorts">
  </a>
  <br>
  <a href="https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/issues">
    <img src="https://img.shields.io/github/issues/dmillerzx/SymphonyRecomp-Ultimate-Android?style=for-the-badge&color=orange" alt="GitHub Issues">
  </a>
  <a href="https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/releases">
    <img src="https://img.shields.io/github/downloads/dmillerzx/SymphonyRecomp-Ultimate-Android/total?style=for-the-badge&color=teal" alt="Total Downloads">
  </a>
  <a href="https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/commits/android-port-ultimate">
    <img src="https://img.shields.io/github/last-commit/dmillerzx/SymphonyRecomp-Ultimate-Android/android-port-ultimate?style=for-the-badge&label=Last%20Commit&color=blue" alt="Last Commit">
  </a>
  <a href="https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/actions/workflows/android-ci.yml">
    <img src="https://img.shields.io/github/actions/workflow/status/dmillerzx/SymphonyRecomp-Ultimate-Android/android-ci.yml?branch=android-port-ultimate&style=for-the-badge&label=Android%20CI" alt="Android CI">
  </a>
</p>

> [!NOTE]
> **Native Android-Only Fork**: This repository is a community-driven fork maintained by [dmillerzx](https://github.com/dmillerzx) dedicated **exclusively to native Android (`arm64-v8a` / `x86_64`) handheld releases** of **Castlevania: Symphony of the Night (Ultimate v1.6)** — actively maintained and verified on the **Retroid Pocket 5** (Qualcomm Snapdragon 865, Adreno 650, Android 13).
>
> * **Android Releases Only**: We do **not** publish Windows, Linux, or macOS releases from this repository. Upstream desktop work lives at **BlackLabelHQ** and the upstream Android port lives at [sergiomanzur/SymphonyRecomp](https://github.com/sergiomanzur/SymphonyRecomp) / [sergiomanzur/RecompOne](https://github.com/sergiomanzur/RecompOne).
> * **SOTN Ultimate v1.6 Credit**: All Ultimate gameplay enhancements, Saturn content, PSP dub/script, and ROM hack patches belong to **[renanbianchi/sotn-ultimate](https://github.com/renanbianchi/sotn-ultimate)** (*Castlevania: SotN Ultimate*).
> * **Issue Reporting**: Please report Android-specific issues on [dmillerzx/SymphonyRecomp-Ultimate-Android/issues](https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/issues) rather than upstream `BlackLabelHQ`, `sergiomanzur`, `renanbianchi/sotn-ultimate`, or SOTN Decomp trackers.
> * **No Game Assets (Pre-Patched Ultimate v1.6 Disc Required)**: This repository and its releases contain **no game data**. You must supply your own **pre-patched Castlevania: Symphony of the Night (Ultimate v1.6)** `.bin`/`.cue` or `.chd` disc image built using [renanbianchi/sotn-ultimate](https://github.com/renanbianchi/sotn-ultimate) (older v1.5 and unpatched vanilla USA dumps are not supported).

> [!TIP]
> **Save Data & Checksum Verification**: Save files, memory cards, and runtime logs live in `/sdcard/Android/data/com.blacklabelhq.sotn/files/` (back up this folder before uninstalling if a signing key ever rotates). Every release includes a `.sha256` file (`sha256sum -c SymphonyRecomp-Ultimate-v*-Android.apk.sha256`).

<p align="center">
  <img src="docs/assets/icon.png" width="128" height="128" alt="SymphonyRecomp Ultimate Android Icon" /><br>
  <b>Native Android Handheld Port (arm64-v8a / OpenGL ES)</b><br>
  <i>Verified at 1080p 60 FPS on Retroid Pocket 5 (Snapdragon 865 / Adreno 650)</i>
</p>

| Castle Entrance Drawbridge (1080p 16:9 on RP5) | Castle Gatehouse (1080p 16:9 on RP5) |
| :---: | :---: |
| ![SymphonyRecomp Ultimate drawbridge widescreen on Retroid Pocket 5](docs/assets/android-drawbridge.png) | ![SymphonyRecomp Ultimate gatehouse widescreen on Retroid Pocket 5](docs/assets/android-gatehouse.png) |

---

### Upstream vs. This Fork

> **Latest Verified Build:** [`v0.15.0`](https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/releases/latest) — **Ultimate v1.6** rebase, verified 1080p 60 FPS on Retroid Pocket 5 (Snapdragon 865 / Adreno 650)

| | Upstream (`sergiomanzur/SymphonyRecomp`) | This Fork (`dmillerzx/SymphonyRecomp-Ultimate-Android`) |
| :--- | :--- | :--- |
| **Game Target** | Vanilla USA SotN | **SOTN Ultimate v1.6** (`renanbianchi/sotn-ultimate`) |
| **APK Releases / Obtainium** | Upstream vanilla builds | Signed, Obtainium-ready APKs + `.sha256` checksums |
| **Key Additions** | Core PS1 static recompilation | Ultimate v1.6 overlays/LBA aliases, live `Screen: Classic/Full`, `NO3`/teleport/Gladius/Librarian `#15` fixes, 2x XP/Drop QoL, dual-screen companion panel, `.chd` import, SAF save-state sharing |
| **Issue Tracker** | Upstream vanilla tracker | [Android Issues](https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/issues) |

### What Makes This Android Fork Different

| Feature | Android Handheld Implementation |
| :--- | :--- |
| **Ultimate v1.6 Static Recompilation (`v0.15.0`)** | Rebased onto **Ultimate v1.6** across all 199 overlays (adding `ultimate_lo`, `ultimate_hi`, `charmenu`, `credits`, `bestiary`, and `jp_banner` plus 74 `FS_*.BIN` / `JPB1` CD-ROM LBA aliases), live `Screen: Classic/Full` polling (`0x8003C0E7`), updated widescreen/companion/mod offsets, and `RecompOne` split-`jal` fallthrough codegen fixes |
| **QOL & Castle Entrance (`NO3`) Fixes** | Fixed `Skip Prologue`, gated `Tetra Spirit`/`Hellfire` behind `UseEasySpellInput`, fixed `DoGravityJump` early return, unhooked mis-mapped `RemoveFlashes` from `CreateHPNumMove`, and resolved the `NO3` stack-leak crash |
| **Expanded QoL, Cheats & Gladius Fixes (`v0.14.7`–`v0.14.9`)** | Exposes **2x XP Gain** and **2x Item Drop Rate** toggles, **Gold Max** button, on-demand `bo4` / weapon swaps, Ultimate `StatusAddr` (`0x80097978`) fix for Cheats/Stats/Inventory, and `w0_000`/`w1_000` funcmap fix for Gladius |
| **Dual-Screen Map & Menu Nav (`v0.14.10`–`v0.14.11`)** | Intercepts Android Back/gesture nav in `DispatchKeyEvent`/`OnBackPressed` (plus `Select+Start`, `R3`, `Guide` chords) and adds an opt-in **Dual-screen castle map** (`Display` settings) via Android `Presentation` |
| **Interactive Dual-Screen, Localization & Teleport Fix (`v0.14.12`–`v0.14.19`)** | Fixes food consumables, teleport room invisible walls, and Master Librarian GLES stripes (`#15`), adds 6-language Android menu localization (`es`/`pt`/`fr`/`de`/`ja`/`it`), ports the [SymphonyRecomp-DUAL](https://github.com/pettersdark/SymphonyRecomp-DUAL) cobalt companion panel (Map + Equipment + Relics with v1.6 `EquipListCountAddr = 0x800FC2ACu`), adds `.chd` disc import, and SAF save-state export/import sharing |
| **True 16:9 Widescreen & Edge Clamping** | Uses `WindowManager.MaximumWindowMetrics` / `Display.GetRealMetrics` for exact `1.778` (`1920x1080`) aspect detection, full `RenderTilemapWide` column expansion, and background edge clamping |
| **FMV, Room Fills & GLES Fixes** | Clamps cross-buffer `offY` in `GlCore.PresentDisplay`, embeds `room_fills.json` with unpacked asset fallback, reattaches GLES `_presentTex` to `_presentFbo`, and strips `noperspective` for Adreno stability |
| **60 FPS Handheld Tuning & Adaptive Icon** | Compiles Release with `PublishTrimmed=false` / `AndroidLinkMode=None`, removes per-flush `GlDiag` logcat spam and `glReadPixels` GPU stalls, defaults to `RenderScale = 2`, widens `WaitVBlanks` sleep margin (`4.0ms`), and includes a full-bleed adaptive icon |
| **Ultimate v1.6 Disc Validation** | Validates `SLUS_000.67` and `DRA.BIN` entry point (`0x800E2EE0`) on import/launch, clearly rejecting older v1.5 (`0x800E3008`), v1.4, or unpatched vanilla USA discs and auto-reopening the picker on upgrade |

---

### Exact Required Files & Checksums

This port runs **Castlevania: Symphony of the Night Ultimate v1.6** only—older v1.5 builds and unpatched vanilla USA dumps will be rejected at import. Build your Ultimate v1.6 disc offline from your own three Redump source images using `builder.html` from **[renanbianchi/sotn-ultimate Releases](https://github.com/renanbianchi/sotn-ultimate/releases)** (nothing is uploaded).

| Disc / Artifact | Format | Exact Verification | Used For |
| :--- | :--- | :--- | :--- |
| **Castlevania: Symphony of the Night (PS1, USA, `SLUS-00067`)** | Redump Track 1 `.bin` | MD5 `acbb3a2e4a8f865f363dc06df147afa2` | Input #1 to `sotn-ultimate` `builder.html` |
| **Akumajou Dracula X: Gekka no Yasoukyoku (Saturn, JP, `T-9527G` v1.400)** | Redump Track 1 `.bin` | MD5 `32f037579707e192320db6e8f24ef571` *(204,813 sectors)* | Input #2 to `sotn-ultimate` `builder.html` |
| **Castlevania: The Dracula X Chronicles (PSP, USA, `ULUS-10277`)** | `.iso` | MD5 `9734bc89f4956324c28df897e25f1a71` *(542,656 sectors)* | Input #3 to `sotn-ultimate` `builder.html` |
| **Patched SOTN Ultimate v1.6 Disc** | `.bin` + `.cue` *(or `.chd`)* | Contains `SLUS_000.67` with `DRA.BIN` entry point `0x800E2EE0` (Track 1 MD5 `bb540de60ee3b245ae793847ffef39ab`) | Imported into SymphonyRecomp Ultimate Android |

### How to Build Your SOTN Ultimate v1.6 Disc

1. Download the latest **v1.6** release archive from [renanbianchi/sotn-ultimate/releases](https://github.com/renanbianchi/sotn-ultimate/releases) and open `builder.html` in a desktop browser (runs locally in your browser; nothing leaves your PC).
2. Select your three unmodified Redump source discs from the table above (PS1 USA Track 1 `.bin`, Saturn JP Track 1 `.bin`, and PSP USA `.iso`). Note that translated or pre-patched Saturn/PS1 dumps will fail sector-count validation.
3. Click build and wait for `builder.html` to verify the finished Ultimate v1.6 `.bin`/`.cue` against the release MD5.
4. *(Optional)* Convert the resulting `.cue`/`.bin` into a single compressed `.chd` using `chdman createcd` (`.chd` import is supported natively as of `v0.14.17`).
5. Copy the `.chd` (or both `.bin` and `.cue` files) to your Android device or MicroSD card, then import it in the app below.

---

### 🎮 Android Quick Start & Hardware Compatibility

1. **Download**: Grab `SymphonyRecomp-Ultimate-v*-Android.apk` from [GitHub Releases](https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android/releases/latest).
2. **Disc Import (In-App Picker)**: On first launch (or when upgrading from v1.5), use **Choose disc folder** (recommended on Android 13+ if `Downloads` hides `.bin`/`.cue`/`.chd` files) or **Choose disc files** to select your **pre-patched Castlevania: Symphony of the Night (Ultimate v1.6)** `.chd` file, or `.cue` and `.bin` files, from anywhere on internal storage or MicroSD. The app copies and indexes them into app-private storage once.
3. **Recommended Handheld Settings**:
   - **Render scale**: `2x` (default for locked 60 FPS on Snapdragon 865 / Adreno 650; adjustable up to `4x` in the in-game Display menu).
   - **Aspect ratio**: `Fitting the device` (`AutoDevice`, default) for automatic `16:9` widescreen on RP5 or `4:3` on 4:3 handhelds, with manual `4:3 original` / `16:9 widescreen` overrides.
4. **Obtainium Auto-Updates**: Add `https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android` in Obtainium with APK filter `\.apk$` to receive automatic updates.

---

## Features

- **Native Performance**: Statically recompiled PS1 MIPS to C#/.NET — no emulator and no BIOS file required.
- **Physical Controllers & Touch Controls**: Full handheld/Bluetooth/USB controller support with PlayStation / Xbox / Nintendo button layouts, plus a customizable PSX touch overlay (D-pad or virtual stick, opacity, and hide toggle).
- **Save States & Memory Cards**: 5 save-state slots with Android SAF export/import sharing plus `.mcr`/`.mcd`/`.sav` (and DexDrive/VGS) memory card import/export.
- **Quality of Life & Cheats**: Skip Prologue, Easy Spell Inputs, Gravity Boots jump fix, 2x XP Gain, 2x Item Drop Rate, Extra Invincibility Frames, Infinite Wing Smash, Colorblind palettes, Anti-Freeze toggles, item/relic/spell editor, and on-device Roslyn C# mod compilation.

---

## Building from Source

Building from source requires a compatible **SOTN Ultimate v1.6** disc image for recompilation and the **.NET 10 Android workload (`net10.0-android`)**:

```powershell
git clone --recursive https://github.com/dmillerzx/SymphonyRecomp-Ultimate-Android.git
cd SymphonyRecomp-Ultimate-Android
dotnet clean RecompOne.SoTN.Android.csproj -c Release
dotnet publish RecompOne.SoTN.Android.csproj -c Release -p:AndroidPackageFormat=apk
```

> **Note (`net10.0-android` Release)**: Always run `dotnet clean -c Release` before `dotnet publish -c Release -p:AndroidPackageFormat=apk` (without `-r android-arm64`) so Android JNI typemaps (`libxamarin-app.so`) stay intact.

---

## Upstream Project & Credits

- **Castlevania: SotN Ultimate v1.6**: **[renanbianchi/sotn-ultimate](https://github.com/renanbianchi/sotn-ultimate)** — Saturn areas, Saturn & PSP Maria, PSP dub/script, Castle Entrance rework, and ROM hack patches.
- **Upstream Android Port & Runtime**: **[sergiomanzur/SymphonyRecomp](https://github.com/sergiomanzur/SymphonyRecomp)** & **[sergiomanzur/RecompOne](https://github.com/sergiomanzur/RecompOne)** — PS1-to-.NET static recompilation runtime and Android host.
- **Dual-Screen Companion Panel**: **[pettersdark/SymphonyRecomp-DUAL](https://github.com/pettersdark/SymphonyRecomp-DUAL)** — Android `Presentation` companion UI (`SotnCompanionSkin`, `CompanionPanel`, `CastleExploration`, `CompanionState`, `CompanionEquipment`) adapted for SOTN Ultimate v1.6.
- **Desktop Recompilation & Mods**: **BlackLabelHQ** — original `SymphonyRecomp` architecture, widescreen patches, QOL, and mod system.
- **SOTN Decomp & Original Game**: The **SOTN Decomp** community and **Konami / KCET**.

---

## More Android Ports

Check out my other native Android ports on [github.com/dmillerzx](https://github.com/dmillerzx) (**OutRun 2006**, **Castlevania: SotN**, **Diddy Kong Racing**, **Banjo-Kazooie**, **SSX 3**, **TimeSplitters Collection**), or track automatic APK updates with [Obtainium-Emulation-Pack](https://github.com/dmillerzx/Obtainium-Emulation-Pack).

---

## Support

Every port I maintain stays free and open source. If this build saved you some tinkering or brought a favorite game back to your handheld, you can toss a tip toward my AI dev usage and extra Mali/Snapdragon test hardware on [GitHub Sponsors](https://github.com/sponsors/dmillerzx), [Ko-fi](https://ko-fi.com/dmillerzx), or [Buy Me a Coffee](https://buymeacoffee.com/dmillerzx). Zero pressure—just playing it and filing bug reports helps plenty.
