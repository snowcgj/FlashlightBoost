# Flashlight Boost 手电筒增强

[English](README.md) · [构建和发布](docs/BUILD.md)

提高手电筒亮度，照得更远、更宽。按 **F8** 在增强和原版效果间切换，仍用游戏原来的按键开关手电筒。无需数字小键盘。

## 安装

需要 PC 版《星际拓荒》和装有 OWML 2.16.3 的 [Outer Wilds Mod Manager](https://outerwildsmods.com/mod-manager/)。代码不依赖其他 Mod 或 DLC。

- 社区收录后，在管理器中搜索 **Flashlight Boost**，安装并通过管理器启动游戏。
- 手动安装时，从已发布的 Release 下载 **snowcgj.FlashlightBoost.zip**，解压到新建的 `OWML/Mods/snowcgj.FlashlightBoost` 文件夹。确保该目录下直接包含 manifest.json 和 DLL。
- 使用过本地原型的玩家请先停用旧版。新标识使用独立配置。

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
- 已在本地完成编译及模拟测试。实际照明、游戏内按键、跨循环表现及与其他 Mod 的兼容性仍待实机验证。

本项目为免费、非官方的玩家作品。《星际拓荒》归 Mobius Digital 所有，本项目未获其背书。[同人内容政策](https://www.mobiusdigitalgames.com/fan-content-policy.html) · [MIT 许可](LICENSE) · [第三方说明](docs/BUILD.md#third-party-notes)
