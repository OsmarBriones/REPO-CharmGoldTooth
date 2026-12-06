# Changelog

## [Unreleased]

### Changed
- Runtime hygiene pass: no static game references, no scene-wide search, level state cleared when the level ends, fewer allocations and less per-frame work. No behaviour change.

### Added
- Holding the Gold Tooth shows what it does at the bottom of the screen, with the settings the host chose.
- Golden Bite: while the Gold Tooth is in the pocket, pressing E on a held valuable takes a bite: you heal 20 HP per $100 of its value, never more than the health you are missing, and the valuable loses the same amount of value (it is not destroyed until it falls under 15% of its original value). The Gold Tooth wears 30% per bite.
- The same bite works on a held small monster (very light or light): it heals 20 HP and the monster loses 20 of its own health.
- Settings `HealPerHundredDollars` (0 to 100) and `MonsterBiteHealth` (1 to 100).
- `Debug.DebugMode` (off by default): puts the Gold Tooth on the floor at the start of each level and writes detailed logs.
