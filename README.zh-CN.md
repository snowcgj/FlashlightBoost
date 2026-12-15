# Flashlight Boost 手电筒增强

**[直接下载 Mod 安装包](https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip)** · [English](README.md) · [更新说明](https://github.com/snowcgj/FlashlightBoost/releases/latest)

默认将《星际拓荒》的手电筒调到 **2 倍亮度、5 倍照射距离、1.5 倍照射角度**。三个参数都能单独调整。

> **按 F8 切换增强与原版效果。** 开灯、关灯仍用游戏原来的按键，无需数字小键盘。

## 从 GitHub 手动安装

即使在 Mod Manager 里搜不到，也可以直接安装。需要 PC 版游戏和装有 OWML 2.16.3 的 [Outer Wilds Mod Manager](https://outerwildsmods.com/mod-manager/)，无需其他 Mod。

1. 退出游戏，通过 Mod Manager 打开 OWML 下的 **Mods** 文件夹。
2. [下载 **snowcgj.FlashlightBoost.zip**](https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip)。请跳过 GitHub 自动生成的 Source code 源码包。
3. 在 **Mods** 下新建 **snowcgj.FlashlightBoost** 文件夹，把压缩包内容解压进去。检查路径末尾是否为 `Mods/snowcgj.FlashlightBoost/manifest.json`，避免多套一层目录。
4. 如果装过本地原型 **Local.FlashlightBoost**，请先停用它。启用 **Flashlight Boost**，再通过 Mod Manager 启动游戏。

更新时将新版解压到同一目录，保留 `config.json` 即可保留设置。

## 按键和设置

每次启动游戏时默认增强。关灯时也可按 F8 预先切换模式，暂停时快捷键无效。在 **Mods → Flashlight Boost** 中调整参数，100% 表示原版数值。

| 设置 | 默认值 | 可选范围 |
| --- | --- | --- |
| 亮度 (%) | 200% | 100%～800% |
| 照射距离 (%) | 500% | 100%～1000% |
| 照射角度 (%) | 150% | 100%～300% |
| 增强切换键 | F8 | F1～F12、A～Z、Home、End、Insert、Page Up、Page Down |

## 兼容性和限制

- 快捷键不会拦截游戏输入，请避开游戏和其他 Mod 已经占用的键。
- 避免同时启用其他手电筒增强功能，包括 Cheat and Debug Menu 的小键盘 8，两者可能互相覆盖参数。
- 仅聚光灯会调整角度，上限为 179°。参数过高可能导致近处过亮，也可能影响依赖光照的谜题。关闭增强即可恢复原参数。
- 作者已实机测试成功。尚未逐项验证跨循环表现及与其他 Mod 的兼容性。

本项目为免费、非官方的玩家作品。《星际拓荒》归 Mobius Digital 所有，本项目未获其背书。[同人内容政策](https://www.mobiusdigitalgames.com/fan-content-policy.html) · [MIT 许可](LICENSE) · [第三方说明](docs/BUILD.md#third-party-notes)
