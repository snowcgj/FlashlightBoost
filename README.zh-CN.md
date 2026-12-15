# Flashlight Boost 手电筒增强

**[直接下载 Mod 安装包](https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip)** · [English](README.md) · [更新说明](https://github.com/snowcgj/FlashlightBoost/releases/latest)

默认将《星际拓荒》的手电筒调到 **2 倍亮度、5 倍照射距离、1.5 倍照射角度**。三个参数都能单独调整。

> **按 F8 切换增强与原版效果。** 开灯、关灯仍用游戏原来的按键，无需数字小键盘。

## 推荐用 Mod Manager 安装

Flashlight Boost 通过 GitHub 直接发布，在 Mod Manager 的列表里搜不到。安装需要 PC 版游戏和装有 OWML 2.16.3 的 [Outer Wilds Mod Manager](https://outerwildsmods.com/mod-manager/)，无需其他 Mod。

1. 退出游戏。复制下面**一整行**，粘贴到浏览器地址栏，按 **回车**。

   ~~~text
   owmods://install-url/https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip
   ~~~

2. 允许浏览器打开 Mod Manager，在弹出的 **Install From** 窗口里点击 **Install**。
3. 启用 **Flashlight Boost**，通过 Mod Manager 启动游戏，按 **F8** 切换增强效果。

**如果浏览器没有打开 Mod Manager**，在管理器中点击 **⋯ → Install From**，选择 **URL**，粘贴下面的 ZIP 下载地址，再点击 **Install**。

~~~text
https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip
~~~

## Windows 手动安装

1. [下载 **snowcgj.FlashlightBoost.zip**](https://github.com/snowcgj/FlashlightBoost/releases/latest/download/snowcgj.FlashlightBoost.zip)。请跳过 GitHub 自动生成的 Source code 源码包。
2. 退出游戏。在 Windows 上按 **Win + R**，粘贴下面这行路径，按 **回车** 即可打开默认的 Mods 文件夹。

   ```text
   %APPDATA%\OuterWildsModManager\OWML\Mods
   ```

   如果你自定义了 OWML 的安装位置，找到 **OWML.Launcher.exe**，打开和它同级的 **Mods** 文件夹。

3. 在 **Mods** 里新建 `snowcgj.FlashlightBoost` 文件夹，把压缩包里的文件解压到这里。打开这个文件夹就应该能看到 `manifest.json` 和 `FlashlightBoost.dll`。
4. 在 Mod Manager 中启用 **Flashlight Boost**，然后启动游戏。

**更新时**，将新版解压到同一文件夹，保留 `config.json` 即可沿用原来的设置。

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
