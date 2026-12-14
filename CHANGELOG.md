# Changelog

## 2.1.0

- Added: HTC Vive wand support (not tested on a real Vive)

<img src="https://github.com/Andrey04o/PeakVR/blob/main/vive%20hands%20controls.jpg?raw=true" alt="HTC Vive wands controls" width="400">

- Added: Hand climbing moves you less with low stamina
- Fixed: Holding on to a ceiling with no stamina left
- Fixed: Items no longer duplicate in multiplayer after a VR hand lets go of them (thanks to Dobutsu, [peak-quest-vr v0.1.4](https://github.com/Dobutsu/peak-quest-vr/releases/tag/v0.1.4))
- Fixed: Players without the mod now see VR throws fly correctly instead of the item floating in place (thanks to Dobutsu, [peak-quest-vr v0.1.4](https://github.com/Dobutsu/peak-quest-vr/releases/tag/v0.1.4))

## 2.0.0

- Added: Hand climbing
- Added: Immersive hand interactions
- Added: Immersive backpack
- Added: Finger poses
- Added: Initial setup screen on the first launch
- Changed: Other players now see your hands, fingers, climbing pose and how you hold each item
- Changed: VR menus and HUD use a 16:9 layout
- Changed: Climbing reticles and some icons are hidden from the center of the view

## 1.6.0

- Updated for the latest PEAK
- Added: OpenVR support

## 1.5.0

- Updated for the latest PEAK
- Added: VR keyboard and numpad
- Added: Switch between VR and flat mode, with the F11 hotkey
- Added: "Start In VR" setting
- Added: A "VR Settings" button in the Settings menu
- Added: PeakTextChat support

| ![PeakTextChat on the left wrist](https://github.com/Andrey04o/PeakVR/blob/main/Changelog1.jpg?raw=true) | ![Typing on the VR keyboard](https://github.com/Andrey04o/PeakVR/blob/main/Changelog2.jpg?raw=true) |
| --- | --- |

- Added: Compatibility with PEAKInvitation, PEAKLobbyBrowser mods
- Added: "Move Stick Deadzone" and "Turn Stick Deadzone" settings
- Added: "Fix Hazard Rendering" setting (on by default) - the arms the spiked balls swing on were invisible in VR
- Changed: VR players stand in a calmer idle pose
- Changed: The About window now links to Thunderstore, and the support links moved to the README
- Fixed: VR button glyphs in the prompts were hidden by walls and terrain

## 1.4.1

- Fixed: The loading screen could stay over the whole view after spawning in
- Added: "Fullscreen Loading Cover" setting (on by default)

## 1.4.0

- Updated for the latest PEAK
- Added: Foreground UI - the interface is no longer cut off by world objects. Can be turned off in "VR Graphics"
- Added: UI from other mods is now visible in VR. New "Other Mods UI In VR" setting
- Added: The sPEAKer music mod's HUD can be moved onto your left wrist. New "sPEAKer UI On Left Hand" setting
- Added: Loading screens now fill the whole view
- Added: "Far Plane Culling Distance" setting
- Added: "Reacquire Audio Device" setting - an experiment to fix the game audio for people who hear nothing in the headset. It reloads the audio output and resumes what was playing. It might not help. Off by default
- Added: Support links (Boosty and Patreon) in the About window
- Changed: The Anti Bazooka is held by the VR controller
- Changed: "Make Image Sharper" is now on by default, and is turned on once when you update
- Changed: Improved the ending cutscenes - they now set your view camera
- Fixed: Rescue hook spamming errors
- Fixed: The sPEAKer mod breaking main menu interaction
- Fixed: Binoculars not showing the fog on every island

## 1.3.0

- Added: Binoculars for VR
- Added: Controller Rotation Offset X / Y / Z settings
- Added: "Depth Prepass" setting (on by default) - a big performance boost, up to twice the framerate in grassy areas, with no visual change
- Added: "Fix Per-Eye Object Culling" setting (on by default)
- Added: "Foliage Draw Distance" setting to hide distant grass and leaves
- Changed: The LOD Bias setting now also applies in the main menu
- Changed: Button prompts now show VR controller buttons
- Changed: Item tips are back, moved onto the right wrist HUD. Hidden the button icons on the item slots
- Changed: Emote wheel pages are changed with the left stick
- Fixed: Objects disappearing in one eye only (coconuts, lights, elevator pings, small luggage buttons)
- Fixed: The character head twitching when tilting your head while moving
- Fixed: The interaction line on chains
- Fixed: Gamepad prompts showing up in VR
- Fixed: Main menu buttons being selected just by looking at them
- Updated README

## 1.2.0

- Updated for the latest PEAK
- Fixed the game freezing on the ending cutscene
- Fixed the desktop mirror on Vulkan
- Fixed blowgun aiming - the dart now shoots to the reticle, straight from the item
- Added "Force Disable HBAO" setting (on by default)
- Added "Foveated Rendering" setting (not work, but why not)
- Added tip about DirectX 11 in the About window
- Updated README (controls image)

## 1.1.0

- Added LOD Bias setting
- Added "Make image sharper" setting (disabled by default)
- Added Camera roll setting (disabled by default)
- Added Copy Head Rotation (disabled by default) (also works with flat mode)
- Improved hold item in one hand
- Improved hands syncronization
- Updated README

## 1.0.0

- Initial release.
