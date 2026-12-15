# Building Flashlight Boost

On 64-bit Windows with PowerShell 7 and .NET Framework 4.8, run `pwsh -File scripts/Build.ps1` from the repository root. The first build needs NuGet.org access. The script verifies pinned SHA-256 hashes, extracts compile references under ignored `work/`, runs Framework MSBuild and tests the compiled DLL against small API doubles. Tests do not start Unity. The installable archive is `dist/snowcgj.FlashlightBoost.zip`.

## Release checklist

1. Test the candidate in game. Check normal on/off, F8 with the light both on and off, pause, rebinding, slider changes, restart, a new loop and light-sensitive interactions. Record only observed results.
2. Review both READMEs, update `manifest.json` and [release notes](RELEASE.md). Keep the unique ID stable. Check [database rules](https://github.com/ow-mods/ow-mod-db/issues/new?template=add-mod.yml).
3. After approval, run **Build and release** on main. Pushes and pull requests only build and test. The manual run defaults to a draft. Checking **publish** makes a public release immediately. Existing tags and releases block reuse. Publish the reviewed draft from GitHub if using the default.
4. Verify the live release has one ZIP asset and the v-prefixed tag matches the manifest version. Use the [submission draft](SUBMISSION.md) after release.

## Third-party notes

The MIT license covers the original project files. [OWML 2.16.3](https://www.nuget.org/packages/OWML/2.16.3) declares MIT. [OuterWildsGameLibs 1.1.16.1372](https://www.nuget.org/packages/OuterWildsGameLibs/1.1.16.1372) provides stripped reference assemblies and declares no license in its NuGet metadata. Neither package is redistributed. Players supply their own game and loader. No rights to game content are granted here.

[Cheat and Debug Menu](https://github.com/glitchewski/OWML.Glitch.CheatAndDebugMenu) was inspected for behavior and default multipliers. No reuse license was identified. This project ships an independent implementation with no source, binary or assets from that mod. Test doubles are handwritten API stand-ins.
