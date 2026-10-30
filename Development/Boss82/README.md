# Boss / progress / codex update 82

- B01/B02 replaced with transparent cartoon sprites, thick dark outlines and simplified shapes. Prefabs and codex reference the same new art.
- Visible boss body scale 2x; base HP B01 2400 -> 9600, B02 5200 -> 20800. Existing stage/boss health scales still apply.
- Boss health bars always visible while alive: width 1.6, height 0.10 world units, dark outline. Bars use alpha-visible image top to avoid transparent padding gaps.
- Existing boss abilities retained. Additional rotating volley: 10 kinetic shots, 0.12 sec apart, 36 degrees between shots, every 8 sec after initial 5 sec; attack 60% of boss attack, travel speed 4.5, lifetime 6 sec. Full projectile pool defers emission; dead-source shots are removed. Uses existing enemy projectile art.
- Stars: 200 seconds = first, 400 seconds = second; victory against final boss grants all three. Failure/withdrawal can retain time stars but cannot unlock next stage, first-clear chest, sweep or challenge prerequisites. Legacy completed stages migrate to three stars.
- Four main Research upgrade subtitles use black outline width 0.28, with original font retained.
- Monster codex HP/armor/attack/speed display qualitative ratings; unknown enemies remain hidden. Added matching Heavy-font glyph 极.
- StageDefinitionSO.enemyStrength multiplies enemy HP and attacks (including boss/fixed boss skills and percentage attacks), leaving other parameters unchanged. Canonical JSON/CSV/importer synced. Chapter 1 uses linear interpolation from 1.00 to 1.33 across 8 stages; other chapters remain 1.

## Applied chapter 1 values

Formula: 1 + 0.33 * stageOffset / 7 (stageOffset = 0..7).
Values (rounded for display): 1.000000, 1.047143, 1.094286, 1.141429, 1.188571, 1.235714, 1.282857, 1.330000.
Stored as floats without rounding to two decimal places. Both canonical JSON/CSV and Unity stage assets synchronized.

## Ground design references only

- ArtProduction/Ground82/A-wasteland.png: sparse cactus, dry grasses, pebbles, faint ground mottling. Cactus can break; pebbles/textures decorative.
- ArtProduction/Ground82/B-supplies.png: sparse crates, rusty barrels, scrap metal and tracks. Crates/barrels can break. No explosive barrel behavior implied.
- Proposed runtime objects: stationary, damageable and destructible, no Rigidbody and no movement blocking. Reference images are delivered; no destructible gameplay objects have been added this turn.

## Verification

- Preview screenshots: Development/Boss82/540x960 and 360x800; no TMP text overflow for research, codex, result pages.
- Boss size/bar comparison: boss-scale-and-bars.png.
- Tests: Boss82Tests, SceneUiPersistenceTests, Progression75Tests (results recorded separately).
- No EXE package generated this turn.
