# 🐾 Lilly Pawn Editor

[한국어 안내](README.ko.md)

A Lilly-maintained RimWorld **1.7-only** fork, based on [Segas Wolf's Pawn Editor Forked](https://github.com/segaswolf/pawn-editor-forked), which in turn is based on the original [Pawn Editor](https://steamcommunity.com/sharedfiles/filedetails/?id=3219801790).

> ⚠️ **Do not load this fork alongside the original Pawn Editor or Segas Wolf's fork.** They edit the same game systems.

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3667931113) · [Changelog](CHANGELOG.md) · [Releases](https://github.com/RimWorldLilly/pawn-editor-forked/releases) · [Report a bug](https://github.com/RimWorldLilly/pawn-editor-forked/issues)

---

## 📋 What is this?

Pawn Editor lets you edit your colonists, starting pawns and NPCs from one window: bio, traits, skills, genes, health, gear, relations, needs and appearance. This fork keeps the editor working on RimWorld 1.7, fixes crashes and save/load issues inherited from earlier versions, and adds compatibility with popular mods.

**Current version: v3.5.9** — adds a Pawn Editor action at the top of the in-game pause menu and includes the committed RimWorld 1.7 runtime assembly at `1.7/Assemblies/PawnEditor.dll`. RimWorld 1.5 and 1.6 builds have been removed.

---

## ✨ Highlights

- **Save and load pawns (blueprints)** with all their mod data, using RimWorld's own save system. Missing mods are skipped instead of crashing, so blueprints can be shared between mod lists.
- **Portable colonies**: save every pawn of a colony and bring them into another game.
- **Duplicate pawns** with gear, hediffs, psycasts, relations and memories.
- **Move weapons and apparel between inventory and equipped slots** directly from the Gear lists, with vanilla apparel ordering and equip/unequip notifications preserved.
- **Browse apparel in a dedicated wide picker** with a left-side category tree, visual item tiles, search, and the existing filters.
- **Search apparel and equipment by internal Def name** with an optional toggle beside the item search field.
- **Appearance editor** with live preview, a right-side searchable mod list with per-mod option counts, cosmetic genes, gradient hair and fur.
- **Health tab** with animated severity and immunity bars.
- **Starting items and resources** editor on the character creation screen, Combat Extended ammo included.
- **Custom xenotypes** list with search, delete, and a warning when genes from removed mods are missing.
- **Errors stay contained**: if a mod breaks one section, only that section is skipped and the log names the mod.

See the [Changelog](CHANGELOG.md) for everything that changed in each version.

---

## 🛡️ Mod compatibility

Dedicated support for:

| Mod | What works |
|-----|------------|
| Vanilla Psycasts Expanded | Paths, nodes, XP and level, in blueprints and duplicates |
| Vanilla Skills Expanded | Passions and expertise (pick, switch, level; follows its own rules) |
| Vanilla Aspirations Expanded | Aspirations, with safe life-stage changes |
| Vanilla Races Expanded – Android | Energy need kept when duplicating |
| Facial Animations | Every face part, editable and copied |
| Humanoid Alien Races | Race restrictions for heads, bodies and body types |
| Character Development, Life Lessons, Progression: Education | Their skills, proficiencies and traits in the editor, blueprints and duplicates |
| Trauma and Integrity | Its sections on the Bio tab, betrayal countdown included |
| Mechanoid Upgrades, Bionic Modularity, Modular Modules | Dedicated handling for their parts and upgrades |
| Gradient Hair, Anthrosonae | Appearance options |
| TacticalGroups | No colonist bar crashes |

At startup the log lists which compatibility layers hooked in, and warns about any that a mod update broke.

---

## 📦 Installation

1. Remove the original Pawn Editor and Segas Wolf's Pawn Editor Forked.
2. Subscribe on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3667931113).
3. Load it **after Harmony**.

## 🔧 Build and runtime assembly

Run `Build.bat` from the repository root with the .NET 10 SDK installed. The build must produce:

```
1.7/Assemblies/PawnEditor.dll
```

RimWorld loads compiled mod assemblies from `Assemblies/` or the matching version folder such as `1.7/Assemblies/`. It does **not** load DLLs from `Source/`. The DLL at `Source/PawnEditor.dll` is only a reference binary; it is not the runtime assembly for this fork. Do not copy it into the game as a substitute for a fresh build.

The repository's GitHub Actions build verifies the expected output path, commits the compiled DLL to `1.7/Assemblies/PawnEditor.dll` on `main`, and publishes it as a workflow artifact.


---

## 🐛 Bug reports

Use [GitHub Issues](https://github.com/RimWorldLilly/pawn-editor-forked/issues) or the [Steam bug reports thread](https://steamcommunity.com/workshop/filedetails/discussion/3667931113/). Please include your mod list and `Player.log`; reports with both get fixed much faster.

Where to find the log:
- **RimWorld 1.7:** the same folder, inside `Logs\`

---

## 🤝 Contributing

Contributions are welcome. Open an issue first so we can agree on the approach.

- Source only: no compiled `.dll` files or IDE files in PRs.
- Open PRs from a feature branch.
- Run `Build.bat` from the repository root to build the RimWorld 1.7 assembly into `1.7\Assemblies`.

---

## ❤️ Credits & attribution

All original credit belongs to the authors of [Pawn Editor](https://steamcommunity.com/sharedfiles/filedetails/?id=3219801790):

| Name | Role |
|------|------|
| [ISOR3X](https://steamcommunity.com/id/isorex) | Project lead |
| legodude17 | Main coder |
| Taranchuk | Coder |
| TreadTheDawnGames | Community contributor |
| mycroftjr | Community contributor |
| Inglix | Community contributor |
| fofajardo | Community contributor |

This fork is maintained by **Lilly** and is based on [Segas Wolf's fork](https://github.com/segaswolf/pawn-editor-forked).

This fork does not claim ownership of the original concept or implementation. If there are any concerns regarding attribution, permissions, or credit, please reach out directly.

---

## 🔗 Links

- 🎮 [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3667931113)
- 🐛 [Bug reports](https://github.com/RimWorldLilly/pawn-editor-forked/issues)
- 💬 [Steam discussions](https://steamcommunity.com/sharedfiles/filedetails/discussions/3667931113)
- 📦 [Original Pawn Editor](https://steamcommunity.com/sharedfiles/filedetails/?id=3219801790)

---

## ☕ Support

If you enjoy this fork and want to support continued work:

[![Support me on Ko-fi](https://storage.ko-fi.com/cdn/brandasset/v2/support_me_on_kofi_badge_dark.png)](https://ko-fi.com/segaswolf)

---

## 📄 License

The original repository does not include an explicit license. All original code rights belong to their respective authors. This fork is provided as-is for community use and bug fixing purposes.
