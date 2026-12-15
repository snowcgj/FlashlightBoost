# Flashlight Boost

**[Download the mod (.zip)](https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip)** · [简体中文](README.zh-CN.md) · [Release notes](https://github.com/snowcgj/FlashlightBoost/releases/latest)

See farther in Outer Wilds with **2× brightness, 5× range and 1.5× beam angle** by default. Adjust each separately in the mod settings.

> **F8 toggles boost.** Use your usual flashlight button to switch the light on or off. No number pad needed.

## Install with Mod Manager

Flashlight Boost is distributed directly through GitHub. It is not listed in the Mod Manager catalog. You need the PC game and [Outer Wilds Mod Manager](https://outerwildsmods.com/mod-manager/) with OWML 2.16.3. No other mods are required.

1. Close the game. Copy the **entire line** below into your browser’s address bar and press **Enter**.

   ~~~text
   owmods://install-url/https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip
   ~~~

2. Allow the browser to open Mod Manager. In **Install From**, click **Install**.
3. Enable **Flashlight Boost**, launch the game through Mod Manager and press **F8** to toggle boost.

**If the browser doesn’t open Mod Manager**, open **⋯ → Install From** in the manager. Choose **URL**, paste the ZIP link below and click **Install**.

~~~text
https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip
~~~

## Manual installation on Windows

1. [Download **snowcgj.FlashlightBoost.zip**](https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip). Skip the GitHub source code archives.
2. Close the game. On Windows, press **Win + R**, paste the following path and press **Enter** to open the default Mods folder.

   ```text
   %APPDATA%\OuterWildsModManager\OWML\Mods
   ```

   If you installed OWML elsewhere, open the **Mods** folder next to **OWML.Launcher.exe**.

3. Create a folder named `snowcgj.FlashlightBoost` inside **Mods**. Extract the ZIP contents there. You should see `manifest.json` and `FlashlightBoost.dll` as soon as you open that folder.
4. Enable **Flashlight Boost** in Mod Manager and launch the game.

**Updating?** Extract the new ZIP into the same folder. Keep `config.json` to preserve your settings.

## Controls and settings

Boost starts enabled each session. F8 works with the light off and is ignored while paused. Open **Mods → Flashlight Boost**. The current labels are Chinese. 100% means the original value.

| Setting | Menu label | Default | Range |
| --- | --- | --- | --- |
| Brightness | 亮度 (%) | 200% | 100–800% |
| Range | 照射距离 (%) | 500% | 100–1000% |
| Beam angle | 照射角度 (%) | 150% | 100–300% |
| Toggle boost | 增强切换键 | F8 | F1–F12, A–Z, Home, End, Insert, Page Up or Page Down |

## Compatibility and limits

- Choose an unused key. The shortcut does not consume input.
- Avoid simultaneous flashlight boosts, including Cheat and Debug Menu's Numpad 8. They can overwrite each other's settings.
- Only spotlights change angle, capped at 179°. High values can wash out nearby surfaces. Light-sensitive puzzles may react differently. Switch boost off to restore the original values.
- The author reports a successful in-game test. Compatibility with every mod combination and loop transition has not been verified.

Free, unofficial fan project. Outer Wilds belongs to Mobius Digital. Mobius Digital has not endorsed this project. [Fan Content Policy](https://www.mobiusdigitalgames.com/fan-content-policy.html) · [MIT license](LICENSE) · [Third-party notes](docs/BUILD.md#third-party-notes)
