<p align="center">
  <img src="https://github.com/Andrey04o/PeakVR/blob/main/Logo.png" alt="PeakVR" width="420">
</p>

PeakVR is a mod that adds full 6DOF VR support into PEAK.

This mod, as the Lethal Company VR mod, is powered by Unity's OpenXR plugin, and is thereby compatible with a wide range of headsets and runtimes, like Oculus, Virtual Desktop, SteamVR and many more!

It brings your head and hands into VR with motion controls, and since 2.0.0 adds physical, hand-over-hand climbing.

Forked from [LCVR](https://github.com/DaXcess/LCVR) by DaXcess.

### [peak-quest-vr](https://github.com/Dobutsu/peak-quest-vr) by Dobutsu - a standalone version to run PEAK on Quest 3 / 3S

# Videos

- [PeakVR 2.0.0 trailer](https://www.youtube.com/watch?v=DHC-QOf50gQ)
- [Old VR gameplay](https://www.youtube.com/watch?v=tGuPRKLCrDk)
- [Copy Head Rotation, in flat mode](https://www.youtube.com/watch?v=k4QVnr2x-jU)

# Usage

Install PeakVR with a mod manager (such as [r2modman](https://thunderstore.io/c/peak/p/ebkr/r2modman/), Gale, or the Thunderstore Mod Manager) from the [Thunderstore page](https://thunderstore.io/c/peak/p/Andrey04o/PeakVR/) — dependencies are installed automatically.

Running the mod using r2modman can be done simply by clicking "Start Modded", which will automatically launch the game with the installed mods.

| Mod version | Tested game version |
| --- | --- |
| 2.1.0 | 3.1.0 |
| 2.0.0 | 3.1.0 |
| 1.6.0 | 2.6.b |
| 1.5.0 | 2.4.b |
| 1.4.1 | 2.1.a |
| 1.4.0 | 2.0.a |
| 1.3.0 | 1.65.a |
| 1.2.0 | 1.65.a |
| 1.1.0 | 1.64.a and 0.65.d (beta) |
| 1.0.0 | 1.64.a and 0.65.d (beta) |

# Switching between VR and flat mode

Press **F11** at any time to switch between VR and flat mode.

# Funny tip

DirectX 11 can give you an extra **10–27 FPS**! Add the launch option `-force-d3d11` to start the game in DirectX 11.

# Controls

![Controls](https://github.com/Andrey04o/PeakVR/blob/main/controls.png)


| Select an item slot | Open the emote wheel |
| --- | --- |
| ![Pointing the left controller at the wrist item bar to select a slot](https://github.com/Andrey04o/PeakVR/blob/main/screenshot1.jpg) | ![Pointing the right controller at the wrist emote button](https://github.com/Andrey04o/PeakVR/blob/main/screenshot2.jpg) |

The rest of this README only outlines how to build and install the mod manually from source.

# Building from source

## Build

Requires the [.NET SDK](https://dotnet.microsoft.com/download) 8.0 or newer and PEAK installed (the build references the game's assemblies).

```sh
git clone https://github.com/Andrey04o/PeakVR.git
cd PeakVR
dotnet build
```

This compiles the plugin and copies `com.andrey04o.PeakVR.dll` into the game's `BepInEx/plugins/` folder. 

If PEAK isn't at the default Steam path, copy `Config.Build.user.props.template` to `Config.Build.user.props` and set `PeakGameRootDir` / `PeakPluginsDir`.

The preloader (`LCVR.Preload.dll`) is built alongside the plugin and belongs in `BepInEx/patchers/`.

## Thunderstore packaging

Uses [TCLI](https://github.com/thunderstore-io/thunderstore-cli):


It also copying the `RuntimeDeps` and `Bundles` folders into the packge:

```sh
dotnet tool restore
dotnet build -c Release -target:PackTS -v d
```

The package is written to `artifacts/thunderstore/`.

## Runtime dependencies

The plugin needs a `RuntimeDeps` folder containing the Unity XR managed assemblies, which are also not included in the repository. You can extract them from the [Thunderstore package](https://thunderstore.io/c/peak/p/Andrey04o/PeakVR/), or retrieve them from a Unity project yourself (see below). For a manual install, place the `RuntimeDeps` folder next to the plugin DLL in `BepInEx/plugins/`.

### Retrieving Runtime Dependencies from a Unity Project

> You can skip this part if you have taken the runtime dependencies from the Thunderstore package.

First install Unity 6000.3.15f1, which is the Unity version that PEAK uses. Once you have the editor, create a new project. Then install these packages:

- OpenXR Plugin
- XR Core Utilities
- XR Interaction Toolkit

Then enable **OpenXR** under **Project Settings / XR Plug-in Management / Plug-in Providers** (otherwise the XR DLLs won't be built):

![Enable OpenXR in XR Plug-in Management](OpenXRPlugin.jpg)

You can now build the dummy game. Make sure the scripting backend is set to Mono, not IL2CPP. Once it is built, navigate to its `<Project Name>_Data/Managed` directory and extract the following files into your `RuntimeDeps` folder:

- UnityEngine.SpatialTracking.dll
- Unity.XR.CoreUtils.dll
- Unity.XR.Interaction.Toolkit.dll
- Unity.XR.Management.dll
- Unity.XR.OpenXR.dll

From the same build's `<Project Name>_Data/Plugins/x86_64` directory extract these files into the `Preloader/RuntimeDeps` folder:

- openxr_loader.dll
- UnityOpenXR.dll

### OpenVR backend

This mod adds SteamVR through OpenVR as a fallback. Take them from Valve's [OpenVR XR Plugin](https://github.com/ValveSoftware/unity-xr-plugin) (`com.valve.openvr/Runtime/x64/`) and place them in `Preloader/RuntimeDeps/`:

- XRSDKOpenVR.dll
- openvr_api.dll

## Asset bundle

The plugin loads a `peakvr` asset bundle that is not included in this repository. Build it from the Unity project [PeakVR-Assets](https://github.com/Andrey04o/PeakVR-Assets): open the project and run **`Assets/Build PeakVR AssetBundle`** from the menu bar. Put the `peakvr` file into the `Bundles` folder.

## Debug keys

Launch the game with the `-vr-debugbuttons` argument to enable developer hotkeys.

# Used Assets

- VR controller FBX model — Unity VR Template
- [Input Prompts (1.5A)](https://kenney.nl/assets/input-prompts) — created/distributed by [Kenney](https://www.kenney.nl), Creative Commons Zero (CC0)
- [ModConfig](https://github.com/PEAKModding/PEAKLib) — PEAK Modding, MIT License
- [OpenVR Unity XR plugin](https://github.com/ValveSoftware/unity-xr-plugin) (XRSDKOpenVR, openvr_api) — Copyright (c) Valve Corporation, BSD 3-Clause License

# Support the mod

If PeakVR is useful to you, you can support its development:

- [Boosty](https://boosty.to/04o)
- [Patreon](https://www.patreon.com/cw/04o)

You can also find my other games on [itch.io](https://andrey04o.itch.io/).

# Contact

- Bug reports and feature requests: [GitHub issues](https://github.com/Andrey04o/PeakVR/issues)
- [PEAK Modding Community](https://discord.gg/SAw86z24rB) Discord server - the [PeakVR chat](https://discord.com/channels/1363179626435707082/1530848108853067786)
- Or message me directly - Discord: `andrey04o`, Telegram: [@andrey04o](https://t.me/andrey04o)
