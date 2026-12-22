![Texture Fix for GTA VI and VODKA](docs/banner.svg)

# Texture Fix for VODKA

Do roads and buildings appear late when you drive fast in GTA VI? This portable Windows utility lets you compare texture loading with and without deferred rendering lists on the same route.

[![Download TextureFix.exe](docs/download.svg)](https://github.com/hasca1/GTA6-Texture-Fix/releases/download/v1.0.0/TextureFix.exe)

**[Download the Windows app](https://github.com/hasca1/GTA6-Texture-Fix/releases/download/v1.0.0/TextureFix.exe)** · [Release notes](https://github.com/hasca1/GTA6-Texture-Fix/releases/tag/v1.0.0) · [Source code](src/TextureFix.cs)

## Quick start

The app uses Russian labels. The button positions below match the screenshot.

1. Close GTA VI and all VODKA windows. Run **TextureFix.exe**. No installation or administrator access is required.
2. Check the launcher path. If needed, use **Browse** next to the path to select your installed `vodka-launcher.exe`. The same folder must contain `vodka.exe`.
3. Click the **green button on the left** to launch with the fix, then click **Play** in VODKA.
4. Drive a familiar route. Check when roads and buildings appear and note the frame rate.
5. Close the game and VODKA, reopen Texture Fix and click the **right button** for a normal launch. Repeat the drive at the same speed.

<img src="docs/window.png" width="620" alt="Texture Fix 1.0 with the launcher path, the green fix button on the left and normal launch on the right">

## Should I use it every time?

Only if it helps on your PC. [VODKA 0.7.6](https://github.com/skuza-oss/vodka/releases/tag/v0.7.6) and [0.9.0](https://github.com/skuza-oss/vodka/releases/tag/v0.9.0) improved streaming while driving. The workaround can reduce FPS. If you see no improvement, use normal launch. [Original discussion](https://github.com/skuza-oss/vodka/issues/2513)

## What changes?

The utility looks in `%LOCALAPPDATA%\VODKA`, then in its own folder. It does not save a custom path. It checks whether VODKA is running before starting the launcher.

- **With fix** sets `LARP_DEFER_LISTS=0` for one launch.
- **Normal** removes that variable from the new launcher's environment.

The utility exits after launch. It leaves Windows settings, game files and saves untouched. Parameter passing was tested with a test process. In-game results depend on your system.

## Verify or build

The executable is unsigned. To build it yourself, run [src/build.cmd](src/build.cmd) on 64-bit Windows with the .NET Framework 4.x compiler. The executable appears in the same folder.

**SHA-256 for TextureFix.exe 1.0**

```text
1b3174446bee9d2c280c3007047b6ae9a8349fdf17d9e205f2559589352127b1
```

Unofficial utility. GTA VI and VODKA are required and are not included.
