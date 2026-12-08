# Lethal Company - Mod List Mod

## Authors

* Zachary A. Coon
* Anthropic Claude

## Description

List installed mods by clicking the version number on the bottom left of the main menu.

## Screenshots

<img src="./screenshot.jpg" alt="Mod List" width="50%">

## Features

* Main menu version number opens a "Mod List" panel.
* The panel is a copy of the game's own Credits panel, so it follows existing Lethal Company styles.
* Lists every loaded BepInEx plugin as `ModName, ModVersion`, with `, (Vanilla Compatible)` for mods marked vanilla-compatible.
* Uses the Vanilla Compatible mod if installed (not required). Marked vanilla-compatible, as it is a Meta Quality of Life mod that does not change game play: with the Vanilla Compatible mod, lobbies stay labeled unmodded when every loaded mod is vanilla-compatible.

## Dependencies

Just needs docker or .net sdk 11 installed.

## Build Instructions

The mod version comes from git tags: a commit tagged `v1.2.3` builds as 1.2.3, later commits as 1.2.4-dev. It's used in the DLL file name. Pushing a `v1.2.3` tag to GitHub publishes a release with the DLL.
* **BepInEx** (default, preferred)

  Run the build-bepinex .ps1 script, make sure the dll is copied into the correct Lethal Company game directory, usually like: `C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\BepInEx\plugins\mod_zacharyacoon_mod-list_v{version}_{sha256}.dll`.

## Vanilla Compatible

This mod uses my other mod [Vanilla Compatible](https://github.com/ZacharyACoon/LethalCompany-Mod-VanillaCompatible) to keep a server apeparing unmodded as long as mods are not game changing.