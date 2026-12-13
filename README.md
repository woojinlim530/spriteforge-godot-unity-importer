# SpriteForge Engine Importers (Godot 4 · Unity · Phaser 3)

Open-source (MIT) drop-in sprite sheet importers for **Godot 4**, **Unity**, and **Phaser 3** — designed for chroma-keyed, foot-aligned sprite sheets generated with **[SpriteForge](https://spriteforge-ai.woojinlim530.workers.dev)**.

- **Try SpriteForge Live (Free, No Signup):** https://spriteforge-ai.woojinlim530.workers.dev
- **Unlock 30 HD Pro Sheets (4-Dir RPG 16-Frame, Run+Attack 8-Frame, 256px HD — $9):** https://sellerprohq.gumroad.com/l/spriteforge-pro-credits

---

## Why Foot-Aligned Sprite Sheets Matter

Raw AI sprite sheets fail in real game engines for 3 reasons:
1. Fake checkerboard backgrounds instead of real alpha transparency
2. Green/white edge halo spill around outlines
3. Bouncing character baselines (every frame shifts up/down by 5–20px)

**[SpriteForge](https://spriteforge-ai.woojinlim530.workers.dev)** fixes all 3 automatically in the browser (border flood-fill chroma cutout + spill desaturation + tight bounding-box foot-lock at `Y = 94%` + live WASD test canvas), and these MIT scripts let you import the output into your engine in 10 seconds.

---

## Included Importers

| Engine | File | What It Does |
| :--- | :--- | :--- |
| **Godot 4** | [`godot4/spriteforge_loader.gd`](godot4/spriteforge_loader.gd) | Builds a ready-to-play `SpriteFrames` resource dynamically from any uniform `spritesheet.png` + `cols/rows/fps` |
| **Unity (Editor)** | [`unity/SpriteForgeImporter.cs`](unity/SpriteForgeImporter.cs) | Editor menu tool (`Tools → SpriteForge → Slice From JSON`) reading `unity_slice.json` to slice & set exact foot pivot `(0.5, 0.06)` automatically |
| **Phaser 3** | [`phaser3/loadSpriteForge.ts`](phaser3/loadSpriteForge.ts) | Typed helper loading `spritesheet.png` + `phaser_atlas.json` and registering directional walk/action animations |

---

## Quick Start

1. Open **[SpriteForge](https://spriteforge-ai.woojinlim530.workers.dev)** and upload your own 2D character PNG/JPG (or click one of the 3 built-in samples).
2. Test your generated character walking live with **WASD / Arrow keys** and fine-tune chroma tolerance, spill removal, and cell size (`64px` / `128px` / `256px`).
3. Drop the exported `spritesheet.png` + metadata into Godot 4, Unity, or Phaser 3 using the scripts in this repo.

## License

MIT — use freely in personal and commercial games.
