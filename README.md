<a id="readme-top"></a>

[![Contributors][contributors-shield]][contributors-url]
[![Forks][forks-shield]][forks-url]
[![Stargazers][stars-shield]][stars-url]
[![Issues][issues-shield]][issues-url]
[![MIT License][license-shield]][license-url]

<br />
<div align="center">
  <a href="https://github.com/jbs4bmx/RemoveTheDead">
    <img src="./images/RTDBanner.png" alt="logo" width="640" height="320">
  </a>

  <h3 align="center">Remove The Dead</h3>

  <p align="center">RTD - Remove the unnecessary scum from the map.<br /></p>

  [![ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/X8X611JH15)
</div>

## 📋 About The Project

Type: Client Mod<br />
Disclaimer: **This mod is provided _as-is_ with _no guarantee_ of support.**

A client-side mod for Escape from Tarkov via the modding framework, SPT (aka, SPTushonka, Single-Player Tushonka, etc.). This allows you to set a radius and time interval in which dead bots and their associated assets will be removed from the map. The aim of this mod is to boost performance and increase in-game fps by reducing the number of objects (in this case, dead bots) being processed by the CPU.

## 🎮 Getting Started

### Prerequisites

- A working **Escape from Tarkov** + **Single-Player Tushonka (SPT)** installation.

### Installation

For these steps, `[SPT]` is your SPT root folder (the directory containing your server/launcher executables and `BepInEx/`, not the client subfolder).

1. Download the latest release from [Releases](https://github.com/jbs4bmx/RemoveTheDead/releases).
2. Extract the archive into `[SPT]` so the client and server files land in their respective directories.
3. Start the SPT server and wait until initialization completes.
4. Start the SPT launcher and launch the game.
5. Press `F12` in-game to open the BepInEx configuration menu for client-side toggles.

## ⚙️ Configuration

For the client-side mod:
  * While in game, press `F12` to open the BepInEx menu.
  * Search for "Remove The Dead" in the menu and click on it to open its options.
    * You can modify the following options:
      - Change time interval between body removals. (time expressed in minutes)
      - Change minimum distance from player that bodies must be at in order to be removed. (distance expressed in meters)
      - Instant removal button in BepInEx menu (F12). Now you can instantly trigger the body removal to occur. Any bodies within your minimum distance from you will not be removed.
      - Change the quick key (Default is `F5`) for quick body removal on-demand outside of the BepInEx menu.

## 🚗 Roadmap

- [x] Add Changelog
- [x] Bind instant removal button to desired key on keyboard for quicker removal.

## 🚧 Contributing

Contributions, PRs, and Issues are welcome.

To aid in development:
1. Fork the repository.
2. Create a feature branch (`git checkout -b feature/AmazingFeature`).
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4. Push to the branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request.

To suggest changes or report issues:
  * [GitHub Issues](https://github.com/jbs4bmx/RemoveTheDead/issues)
  * [RTD Mod Issues Page](https://sp-mod.com/mod/1551/remove-the-dead#issues)

If you want to support the project by supporting my caffeine addiction, you can buy me a coffee.<br />
[![ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/X8X611JH15)

## 🪧 License
Distributed under the MIT License. See `LICENSE` file for more information.

## 👍 Acknowledgments
Contributors:<br />
DJLang, Helldiver, Devraccoon, CactusPie
  - Some code is borrowed from ["Body Disposal Service Maid (B.D.S.M.)" by DJLang](https://github.com/KillerDJLang/BDSM), which is an updated version of ["Body Disposal Service Maid (B.D.S.M.)" by Helldiver](https://github.com/Volomon/BDSM).

  - Some code is borrowed from [RAM Cleaner Fix by Devraccoon](https://github.com/CactusPie/SPT-RamCleanerInterval), which is an updated version of [RAM Cleaner Fix by CactusPie](https://github.com/CactusPie/SPT-RamCleanerInterval).

[contributors-shield]: https://img.shields.io/github/contributors/jbs4bmx/RemoveTheDead.svg?style=for-the-badge
[contributors-url]: https://github.com/jbs4bmx/RemoveTheDead/graphs/contributors
[forks-shield]: https://img.shields.io/github/forks/jbs4bmx/RemoveTheDead.svg?style=for-the-badge
[forks-url]: https://github.com/jbs4bmx/RemoveTheDead/network/members
[stars-shield]: https://img.shields.io/github/stars/jbs4bmx/RemoveTheDead.svg?style=for-the-badge
[stars-url]: https://github.com/jbs4bmx/RemoveTheDead/stargazers
[issues-shield]: https://img.shields.io/github/issues/jbs4bmx/RemoveTheDead.svg?style=for-the-badge
[issues-url]: https://github.com/jbs4bmx/RemoveTheDead/issues
[license-shield]: https://img.shields.io/github/license/jbs4bmx/RemoveTheDead.svg?style=for-the-badge
[license-url]: https://github.com/jbs4bmx/RemoveTheDead/blob/master/LICENSE.txt
[CSharp-url]: https://learn.microsoft.com/en-us/dotnet/csharp/
[VisualStudio-url]: https://visualstudio.microsoft.com/
