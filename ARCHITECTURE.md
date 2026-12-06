# CharmGoldTooth Architecture

A Charm mod (layer 3 of the PocketCharms family): one valuable, one power. It depends on **Pockets** (storage) and **CharmCore** (registry, wear, cooldown display, host settings, debug mode).

## The power: Golden Bite

While the Gold Tooth is pocketed, pressing E (`InputKey.Interact`) while holding a valuable or a small monster takes a bite. A valuable heals the owner 20 HP per $100 of its current value and loses that value; a small monster is eaten whole and the host heals the owner with its health. Same power as the Tooth's Hearty Bite; only the wear differs (10% per bite).

- `GoldToothCharm : Charm` registers the prefab name `Valuable Museum GoldTooth`, wear 10% per bite, no cooldown, the settings below, the short-lived `RecentKeys` set and the host handler `OnHostRequest`.
- `GoldenBite` (a `MonoBehaviour` on the plugin object) runs on the owner's machine only while `Charm.IsActive`.
- `Domain/` (game-free, unit tested): `BiteHealing` (heal amount, value eaten), `RecentKeys` (double-heal guard), `ValuableKey` (key rule). `SmallMonsters` reads the held monster's `EnemyHealth` and size.

### Flow of a bite
Owner machine (`GoldenBite.Update`):
1. `SemiFunc.InputDown(InputKey.Interact)` this frame.
2. `PhysGrabber.instance.grabbed` and `grabbedPhysGrabObject` give the held object; it must be a `ValuableObject`, or an `EnemyRigidbody` whose `Enemy.Type` is `VeryLight` or `Light`, alive.
3. The local player must be alive; the key (PhotonView id in multiplayer, instance id alone) must not be in `RecentKeys` (0.5 s).
4. `BiteHealing.HealAmount(dollarValueCurrent, HealPerHundredDollars, missingHealth)` for a valuable, "is anything missing" for a monster (the host heals it); a heal of 0 (full health, no value, rate 0) refuses the bite before any wear.
5. `Charm.TryUse()` wears the Gold Tooth (10%), then `PlayerHealth.Heal(amount, true)` heals locally (owner only, the game syncs the new health), then `Charm.SendToHost("eat", key, healed)`.

Host (`GoldToothCharm.OnHostRequest`, reached through CharmCore's event 183, which already checked the sender carries the Gold Tooth): resolves the object from the key and checks it is held by the sender (`physGrabObject.playerGrabbing`). A valuable that is not dead and not pocketed (`CharmsApi.CarrierOf`) loses `BiteHealing.ValueEaten(healed, host rate, current value)` through `PhysGrabObjectImpactDetector.Break(.., breakLevelLight, true)`, the game's break routine (the value drops everywhere, the loss number floats up, under 15% of the original value the game destroys it). A small monster is killed with `EnemyHealth.Hurt(1000000, ...)` (the large number beats any damage resistance) and the sender is healed with its `healthCurrent` through `PlayerHealth.HealOther`; only the host knows that health. If the monster survives the hit nobody is healed.

## Bomb thrower head

Players know this enemy as the Cleanup Crew; `EnemyBombThrower` is its internal name in the game code.

`BombHeads.EdibleHead` accepts a held object that has an `EnemyBombThrowerHead` whose `currentState` is `Spawn` or `Active` (not `Disabled` or `Explode`). The head is the ball the Bomb Thrower detaches and sends after the players; it explodes after a few seconds. The owner heals a fixed 20 HP (`HeadHeal`, limited by the missing health) and sends `SendToHost("eat", key, amount)`; the host makes the sender let go (`PhysGrabber.OverrideGrabRelease`) and calls `EnemyBombThrowerHead.UpdateState(State.Disabled)`, which the game replicates to everyone. The thrower grows a new head later. The amount sent is ignored for a head.

### Settings
| Key | Type | Range | Default | Meaning |
|---|---|---|---|---|
| `HealPerHundredDollars` | float, HP per $100 | 0 to 100 | 20 | 0 disables the heal (and so the bite). Not negative: eating must not hurt. |
| `WearPercent` (CharmCore) | float | 0 to 100 | 10 | Wear per bite. |


## Game members used

Checked by `CharmGoldTooth.Tests/GameContractTests.cs`:
- `InputKey.Interact`, `SemiFunc.InputDown(InputKey)`, `SemiFunc.IsMultiplayer()`.
- `PhysGrabber.instance`, `.grabbed`, `.grabbedPhysGrabObject`, `.playerAvatar`.
- `PhysGrabObject.playerGrabbing`, `.photonView`, `.dead`, `.impactDetector`; `PhysGrabObjectImpactDetector.Break(float, Vector3, int, bool)`, `.breakLevelLight`.
- `EnemyRigidbody.enemy`, `Enemy.Type/Health/HasHealth`, `EnemyHealth.Hurt(int, Vector3)/dead/healthCurrent`, `PlayerHealth.HealOther(int, bool)`, `EnemyType.VeryLight/Light`.
- `ValuableObject.dollarValueCurrent`.
- `PlayerHealth.Heal(int, bool)`, `.health`, `.maxHealth`; `PlayerAvatar.instance`, `.playerHealth`, `.deadSet`, `.isDisabled`.

No Harmony patch of its own.

## Debug mode

Provided by CharmCore: the `Debug.DebugMode` setting (off by default) places the valuable on the floor at the start of each level and enables `Charm.LogDebug` output.

## Known limits

- Looked up by exact prefab name; a game update that renames the prefab needs a mod update.
- The Gold Tooth wears when the owner presses E, before the host confirms. If the host refuses (lag, object gone), the tooth wore for nothing; there is no confirmation channel.

## Not verified (needs the game)
The build and unit tests prove the logic and that the game members exist, not the behaviour in a running game. Unverified:
- That E (`Interact`) is not consumed by another system while holding a valuable, and that `grabbedPhysGrabObject` is set for held valuables.
- That the host-side `Break` on a held valuable drops its value on every machine and that a fully eaten valuable leaves the grabber and haul list clean.
- That a held small monster can be bitten (the grab holds it) and that the host-side kill plus `HealOther` heal the owner correctly in multiplayer.
- That `PlayerHealth.Heal` shows the effect and syncs health to other players in multiplayer.
- That `PhotonView.Find(key)` resolves the valuable on the host and that an `int` argument survives the Photon event.
- Whether `dollarValueCurrent` is in the unit the player sees as "$100" (assumed dollars).

## Decisions
- **Rounding:** nearest whole point, halves up, minimum 1 for any positive value and rate, never more than the missing health. A heal of 0 refuses the bite.
- **Full health:** nothing happens (no heal, no cost, no wear).
- **Local heal, host cost:** health belongs to the owner's machine; changing a valuable or a monster is master-only, so the owner sends `eat` with the health it healed and the host validates and applies the cost with its own rate.
- **Double-heal guard:** `RecentKeys` remembers the bitten object for 0.5 s (its new value or health takes a moment to arrive) and is cleared when the charm deactivates. Key: view id in multiplayer, instance id alone (same rule as Pockets' `PocketedValuable.Key`).
- **No cooldown:** the cost of the bite is the limit; `TryUse()` only applies the wear.
- **Dead players** cannot eat. Small monsters are the game's `VeryLight` and `Light` types.

## Held description

`GoldToothCharm.Description` returns `Domain/GoldenBiteText.Describe`; CharmCore shows it while the valuable is held. Needs a CharmCore build that has `Charm.Description`.

## Runtime hygiene

Checked against `RepoKit/references/runtime-hygiene.md`, item by item (not verified in game; build and unit tests only).

1. Lifetime of references: fixed. `Resolve` no longer calls `Object.FindObjectsByType<PhysGrabObject>` (scene-wide). Alone it compares the key with the sender's held valuable, in multiplayer it uses `PhotonView.Find`; the validation rules (held by sender, not pocketed) are unchanged. `Recent` (ids and times only) is now also cleared in `OnLevelEnded`, not only `OnDeactivated`.
2. Work frequency: `Update` returns at once while the charm is inactive, and the "recently eaten" prune now runs only on an E press instead of every frame. ok otherwise (no scans).
3. Allocations: fixed. `RecentKeys.Prune` reuses a buffer; `IsHeldBy` no longer copies the grabber list with `ToArray`. Debug lines that interpolate strings are guarded with a debug-mode check. No LINQ, `Find...` or new collections in per-frame code.
4. UI: not applicable, this mod touches no UI.
5. Patches: not applicable, this mod has no Harmony patches.
