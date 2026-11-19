# STS2-Ayaka · Ayaka

[简体中文](README.md)

An Ayaka character mod for Slay the Spire 2. The current version is 0.4.0. See [STATUS.md](STATUS.md) for implemented state and limits.

Support follows only the latest version of each official game branch (stable and beta); older versions receive no LTS or ongoing compatibility maintenance. See the [versioning policy](docs/dev/versioning.md).

Alternate Light and Heavy effects, strengthen Strikes and Defends, and grow frost Status cards through Exhaust. Includes 91 cards (five multiplayer-only) plus 1 generated Status, 5 relics, 3 potions, exclusive events, a four-chapter worldline and Ancient dialogues. Available in Simplified Chinese, English, and Korean.

## Installation

Releases are available on GitHub and Steam Workshop. This checkout provides source code, Simplified Chinese, English, and Korean localization, text resource configuration, and organized public design documents. The preferred install path is subscribing on [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3817727143) together with [RitsuLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3747602295) — the workshop item picks the matching content for the running game version, so switching branches needs no reinstall. Alternatively, download the zip for your game target from [GitHub Releases](https://github.com/SlayTheCircle/STS2-Ayaka/releases) and place its `STS2-Ayaka/` directory under the game's `mods/` directory. Close the game before installing (the game scans `mods/` recursively — keep backups outside it), and keep the previous package for rollback. Minimum dependency versions are defined in the [mod manifest](STS2-Ayaka.json). Multimedia is absent from source checkouts; a DLL alone is not a complete installable package.

The target platform is Windows/Steam; 0.2.0 adds multiplayer cards, with actual Host/Client synchronization still awaiting in-game verification. Random Foreseer is optional. See [STATUS](STATUS.md) for adapted versions, mid-combat reload caveats and other limits, and [SUPPORT](SUPPORT.md) to report issues.

## Development

Requirements: Bash, Python 3.11+, and the .NET SDK selected by `global.json`. Full asset builds also require the Godot 4.5.1 standard editor and local artwork. Obtain game reference assemblies from your own matching game installation. RitsuLib must include `compat/`, `shared/`, and `RitsuLib.References.props`.

```bash
cp .local-dev.env.example .local-dev.env   # Configure local dependency and tool locations
./scripts/check.sh                 # Source checks; no game DLLs or artwork required
./scripts/restore-refs.sh          # Copy references from GAME_DIR
./scripts/build.sh --dll-only      # Compile the DLL only
./scripts/check.sh --full          # Full assets, compilation, and PCK checks
```

See the [contributor guide](CONTRIBUTING.md) and [build pipeline](docs/dev/pipeline.md). Read the private entry `local_dev/README.md` first when a local workspace exists.

## Documentation

- [Documentation index](docs/README.md) · [Developer docs](docs/dev/README.md) · [Design docs](docs/design/README.md) · [Technical history](docs/history/README.md) · [Changelog](CHANGELOG.md) · [Roadmap](docs/roadmap.md)
- Community: [Code of conduct](CODE_OF_CONDUCT.md), [Security policy](SECURITY.md), [Support](SUPPORT.md), [Credits](CREDITS.md).

## License and artwork

Original software is licensed under [MIT](LICENSE). See the [licensing scope](LICENSING.md) and [third-party notices](THIRD_PARTY_NOTICES.md). Art masters remain in the private repository. Maintainers may distribute complete packages through Steam Workshop and GitHub Releases; artwork is outside MIT and is not offered for separate redistribution. Includes AI-generated artwork; see [Credits](CREDITS.md). The public source repository stays media-free; Git LFS is not used.

Derived from [STS2-Template](https://github.com/SlayTheCircle/STS2-Template).
