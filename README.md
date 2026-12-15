# Flashlight Boost

[简体中文](README.zh-CN.md) · [Build and release](docs/BUILD.md)

Make the Outer Wilds flashlight brighter, reach farther and cover a wider area. Press **F8** to switch between boosted and original lighting. Use the regular flashlight control to turn the light on or off. No number pad needed.

## Installation

Requires the PC game and [Outer Wilds Mod Manager](https://outerwildsmods.com/mod-manager/) with OWML 2.16.3. The code has no dependency on other mods or DLC.

- Once listed, search for **Flashlight Boost** in Mod Manager, install it and launch through the manager.
- For manual installation, extract **snowcgj.FlashlightBoost.zip** from a published release into a new `OWML/Mods/snowcgj.FlashlightBoost` folder. The manifest and DLL should sit directly inside it.
- Disable the local prototype first if installed. The new ID has separate settings.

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
- Local builds and simulated tests passed. Visuals, controls, loop transitions and compatibility with other mods still need in-game testing.

Free, unofficial fan project. Outer Wilds belongs to Mobius Digital. Mobius Digital has not endorsed this project. [Fan Content Policy](https://www.mobiusdigitalgames.com/fan-content-policy.html) · [MIT license](LICENSE) · [Third-party notes](docs/BUILD.md#third-party-notes)
