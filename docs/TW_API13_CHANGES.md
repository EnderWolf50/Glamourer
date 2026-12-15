# Glamourer Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Ottermandias/Glamourer>, remote `upstream`, surveyed branch `testing`.
- Base: `5b6517aae8259031c8bc9f600f5bdd431a1af3ae`, 2025-11-28, "[CI] Updating repo.json for 1.5.1.5", nearest tag `1.5.1.5`.
- The next first-parent revision `507e1268acb34141a8874e82830fe9b396cd67cf` (2025-12-17, "Update SDK.") changes `Glamourer/Glamourer.csproj` from `Dalamud.NET.Sdk/13.1.0` to `14.0.0`. The base evaluates to `net9.0-windows` against the Taiwan Dalamud. No step back was needed: locked restore, Release build, and all declared signatures pass at this base.
- Reference: <https://github.com/cycleapple/Glamourer>, `api13-tw` tip `d31cadda4211c0375ec08f3f7a23b3ef8c7e874e`, merge base `ac6a726f57a2eefda348425ed6da5aec25bc58cd` (2025-08-08). The selected base is 60 first-parent commits newer. Also inspected `fix-player-detection` tip `645bfba3b4b30ef826b8d6ed89a98d5d94ce1e0b` and its two changes `56613d2` and `645bfba` (name-validation bypass and regional-world inclusion). Neither reference branch is a base.
- Submodules retain the revisions selected by the upstream base, except for the two minimal GameData fixes below:
  - `Glamourer.Api`: `59a7ab5fa9941eb754757b62e4cb189e455e9514`.
  - `Penumbra.Api`: `c23ee05c1e9fa103eaa52e6aa7e855ef568ee669` (unchanged).
  - `Penumbra.String`: `c8611a0c546b6b2ec29214ab319fc2c38fe74793`.
  - `OtterGui`: `1459e2b8f5e1687f659836709e23571235d4206c`; nested `OtterGuiInternal`: `49631aab5c267953f9d442546488ea3bfdf52fa7`.
  - `Penumbra.GameData`: upstream base `d889f9ef918514a46049725052d378b441915b00`, fork <https://github.com/EnderWolf50/Penumbra.GameData>, branch `api13`, pinned at `36e41eed2ddc3b7e3a543d81a8f023f389b81c1a`.
  - Luna belongs to newer upstream revisions; the chosen API 13 tree uses OtterGui and does not require Luna.

## Changes

- `Penumbra.GameData/Actors/ActorIdentifierFactory.cs` and `Penumbra.GameData/Actors/ActorManager.cs`: commit `6eb2c364ab8dca414092c50a47671556136f56c1` adds a Taiwan-only single-part name path, used for player, owned-actor, retainer, and command parsing. ActorManager passes the actual client language. The existing static Western validators are unchanged. Taiwan names use the reference's one-to-six Unicode letter/digit or middle-dot validation; this repairs Chinese names rejected by the Western forename/surname rules without bypassing world or NPC validation.
- `Penumbra.GameData/DataContainers/DictWorld.cs`: commit `36e41eed2ddc3b7e3a543d81a8f023f389b81c1a` includes `UserType == 151` worlds with row IDs at least 4028 only on the Taiwan client. The live Taiwan sheets contain eight public worlds (4028-4035) with `IsPublic == false` and Chinese names, all rejected by the original filter. Internal rows 4036-4051 remain excluded. Only the Taiwan Worlds DataShare version increases from V9 to V10 so an old shared dictionary cannot hide the fix; other client labels remain unchanged.
- `.gitmodules` and the `Penumbra.GameData` gitlink: point to the EnderWolf50 fork and the exact fixed revision above. Glamourer's own source, IPC declarations, project version, manifest version, and interface text are unchanged.
- `AGENTS.md` and `docs/TW_API13_CHANGES.md`: record the branch invariants and verification.
- Traditional Chinese interface (catalog route; P0 and P1 only): `Glamourer/Loc.cs` (from `scripts/zh_tw/template/Loc.cs`), `Glamourer/Localization/zh-TW.json` embedded by `Glamourer/Glamourer.csproj`, `Loc.Init`/`Loc.Dispose` in `Glamourer/Glamourer.cs`; Chinese shows only while Dalamud's language is `tw`. Wrapped strings cover command help and chat output (`Services/CommandService.cs`), notifications, the main window, design, actor, automation, NPC, unlocks and settings tabs, the equipment, customization and advanced-dye drawers, the quick design bar tooltips and the Penumbra changed-item tooltip. The settings tab's private `Checkbox`/`EphemeralCheckbox` helpers now take `ReadOnlySpan<char>` so their labels can be translated; two `const string` tooltips there and `longestLine` in `SetSelector.cs` became locals. Hardcoded: the manifest `Punchline` and `Description` in `Glamourer/Glamourer.json`. Still English: tab labels and design panel headers (`ReadOnlySpan<byte>` returns), height unit names, the cheat-code tooltip, the changelog, the debug tab (P2), and everything drawn by the OtterGui, Penumbra.GameData and other submodules. Inventory: `docs/zh-TW-inventory.tsv`.
- Traditional Chinese gap pass: added null-terminated `Loc.U8` to `Glamourer/Loc.cs` and localized all player-visible `u8` labels with stable ImGui IDs: main window tabs (`Actors`, `Automation`, `Designs`, `Messages`, `NPCs`, `Settings`, `Unlocks`), `DesignPanelFlag` panel headers and settings table labels, `DesignFileSystem` custom sort modes and descriptions, `Copy Support Info to Clipboard`, `HeightDisplayTypeName` options, `NPC Name`/`NPC ID`, and `CodeDrawer` cheat-code tooltip/effects/hints; also localized `HeaderDrawer` incognito tooltips, `NpcFilter` tooltip, `ApplicationType` tooltips, `Filter...`/`Level...` hints/columns, `ContextMenuService` Try On menu item, `RandomDesign`/`QuickSelectedDesign` display names, `ModAssociationsTab` boolean values, `UnlockRequirements` labels, and `DesignResolver`/`ModSettingApplier`/`PenumbraService` player-facing error messages. Updated `Glamourer/Localization/zh-TW.json` (1127 entries) and `docs/zh-TW-inventory.tsv`.

Reference audit: the following disjoint primary dispositions cover all 20 commits after the reference merge base. Version/manifest changes accompanying a functional commit are also skipped.

| Disposition | Count | Commits and reason |
| --- | ---: | --- |
| Adapt required Taiwan validation fixes | 2 | `a19420f` (initial GameData name/world fixes, excluding packaging changes), `e34a170` (refined name validation). Adapted as the two scoped commits above; validation is retained. |
| Skip obsolete sheet/language workarounds | 7 | `c0e502c`, `023781e`, `8578791`, `53ff70e`, `acca0cb`, `5723102`, `a6cba5b`. The installed Dalamud already maps client language 7 to Lumina language 8; its actual GetExcelSheet path and requested English/current-client sheets work. |
| Skip interface localization | 1 | `f262133`. Keep upstream interface text. |
| Skip rebuild/release metadata | 3 | `ceb2667`, `3917f73`, `03e1b36`. Keep upstream SDK and version. |
| Skip behavior changes or fixes not demonstrated to be Taiwan-specific | 7 | Detailed below. |

The seven behavior-related commits:

- `a694469`: bypass name/world validation for live players. The scoped validators repair the demonstrated failure while retaining validation.
- `a70930b`: bypass validation when restoring identifiers. The normal JSON path now succeeds with Taiwan names and worlds, verified in the focused harness.
- `983980f`: synthesize identifiers for Brio GPose actors with unresolved owners or missing world metadata. This broad fallback is not established as a regional failure; leave upstream behavior and verify actual Brio actors in game.
- `97cd7f7`: refresh/register directly discovered actors in caches and add `ApiHelpers.EnsureIdentifier` calls. This changes general third-party actor/cache behavior, with no Taiwan-specific failure demonstrated.
- `c757050`: use a forked OtterGui for design-selector resize persistence. This is general UI behavior; retain the upstream submodule pin.
- `0a18539`: recognize the Ramza coat category and change advanced-dye baselines. The selected base already recognizes category 23 as `ChestLegs` in `Enums/EquipSlot.cs` and `Enums/FullEquipType.cs`; the additional baseline behavior is not regional.
- `d31cadd`: add dye-reset diagnostics and change temporary glasses lookup. Upstream `c3469a1687285f5278182600877201b76b9b3d97`, already in the selected base, uses `HumanSlot.ToSlotIndex` and typed `ChangedEquipData` for glasses. Skip redundant lookup changes and diagnostic logging.

No reference-authored changes to fixed memory offsets or signatures were found in the compared GameData fork range (`17f2f496664b0d69ebd7fcdabe7bc8e3e20b6463..fb135bc4fdd99fbcea9017054e22c5ca600c1c45`). Preserve the selected upstream layouts and ABI; their runtime behavior remains an in-game check.
- Traditional Chinese review fixes on the gap pass: added `Loc.Label` and `Loc.U8Label` to `Glamourer/Loc.cs`, so the seven main tabs and the ten design panel headers (`DesignPanelFlag`) keep upstream's exact English labels and ImGui IDs, and under `tw` show `translation###English`; the gap pass had appended `###English` (or `###<flag>`) unconditionally, which changed the English IDs. The Unlocks table column labels are translated every frame in `PreDraw`, so they follow a language change. Translation review: `Advanced Dyes` 進階染色, mentor 指導者 (OnlineStatus:27), changelog 更新紀錄 throughout.
- Kept-English decisions: Quick Design Bar and QDB read 快速設計列 in every translation, the quick bar's window title goes through `Loc.Label` (ID unchanged) and the design detail row label through `Loc.T`; the Corgi height unit (`({0:F1} Corgis)`, still formatted invariantly), the material and row drag formats (`Material {0}`, `Row {0}{1}`), the default automation set name and the `design`/`designs` nouns passed to OtterGui's delete button go through `Loc.T`/`Loc.F`; OtterGui's sort modes are named and described through literals in `SettingsTab.SortModeName`/`SortModeDescription` (the saved sort mode is unchanged); the Penumbra.GameData slot names Glamourer draws itself (design application checkboxes, the material slot combo, the unlock overview, the automation unlock warning) come from the new `Gui/TwSlotNames.cs`, using the Taiwan slot labels and item categories; the game World reads 伺服器 (actor filter help, `/glamour` help). Fixed the two incognito tooltip rows, whose `zh` held raw line breaks instead of `\n`.
- Translation breakage fix: a new automation set is named `New Automation Set` in English again (`Gui/Tabs/AutomationTab/SetSelector.cs`), as saved in the automation file; `SetSelector.GetSetName` shows 新自動化設定組 only while the name is still that default, in the set list, the panel header and the drag text.
- Customization names: Penumbra.GameData's `CustomizeIndex.ToDefaultName()` is English, and Glamourer shows it wherever the client's character-creator menu has no entry (the highlights, eye-colour and face-paint-reversed pickers, the meta toggles such as `Enable Highlights` and `Small Iris`, the design panel's `Apply Clan`/`Apply Gender`, the automation customization warnings and the unlock overview tooltip). The new `Gui/TwCustomizeNames.cs` gives each a catalog entry in the Taiwan character creator's terms (Lobby sheet); `CustomizeSet.TwOption` translates an option name only when it is still that English fallback, so the client's own menu names stay as the game gives them. Logs and the debug tab keep `ToDefaultName()`.
- Other Penumbra.GameData names Glamourer draws now come from `Gui/TwSlotNames.cs`: equipment and weapon types (`FullEquipType`, in the weapon labels and combos, the unlock overview and the unlock table; weapon names follow ItemUICategory, tool names the Taiwan item names, and the off-hand pieces without a game category, Quiver, Aetherotransformer, Card Holder, Sheathe and Focus, are our own wording), NPC kinds in the actor panel and the automation NPC combo, the `Nothing` and `Smallclothes (NPC)` placeholder items in the equipment combos, and the advanced dye row and slot names (`ToTwLabel`/`ToTwSlotName`, mirroring `MaterialValueIndex.ToString`/`SlotName`, which logs keep). The design-load warnings of `CustomizeService` and `ItemManager` go through `Loc.F`, with race, clan and gender names from the Race and Tribe sheets' Taiwan terms; the `Revert` automation entry goes through `Loc.T`. A design named from a path ending in `/` is still saved as `<Unnamed>` in English, as a persisted name. Still English: OtterGui's file-system selector (folder context menu, rename and quick-move entries and their tooltips), which has no override point in Glamourer, and the `Invalid ...` pseudo-item names.
- Designs from newer Glamourer: upstream after the base saves designs as `FileVersion` 3 (`Glamourer/Designs/Design.cs` on `testing` `2a0fb8f`), which this version refused as having "no valid Version", from a share string or a design file alike. The new `Designs/DesignV3Migration.cs` maps that JSON onto the FileVersion 2 reader (`Design.LoadDesignV3`), and the same material rows onto the FileVersion 1 reader of temporary designs (`DesignBase.LoadDesignV1Base`): Unix-millisecond dates, `ResetAdvancedDyes` as a slot set, mod associations as Penumbra setting presets (`Version`, `State`, `Priority`, `Settings` groups of named options with states), and Dawntrail advanced-dye rows, which omit `SpecularA` and `Gloss` and get upstream's defaults 1 and 20. What this version cannot hold is dropped and listed in one warning per load (`DesignBase.NotifyV3Loss`): Dawntrail dye values, a reset of only some slots (it resets every slot), `RevertAdvancedDyes`, the job and gear set conditions of design links, and mod states Toggle and Keep, an enabled mod without a priority, or options without a name. A `FileVersion` above 3 still fails, now naming the version. `Design.LoadMods` also accepts a mod saved with `Inherit` or `Remove` and no `Enabled`, as our own `SerializeMods` writes it; before, such a mod was skipped as invalid on every load. Upstream's `FileSystemFolder` and `SortOrderName` are ignored, as upstream's own import ignores them.

## Build and package

Use the machine-local `DALAMUD_HOME` for the Taiwan Dalamud. From this repository, in PowerShell:

```powershell
$lib = $env:DALAMUD_HOME + '/'
dotnet restore Glamourer/Glamourer.csproj --locked-mode "-p:DalamudLibPath=$lib" --nologo
dotnet build Glamourer/Glamourer.csproj -c Release --no-restore "-p:DalamudLibPath=$lib" --nologo
```

Last verified build: 2026-11-27, source commit `cd6d11e713ba6777f02c37f3612e43cbe739d9fa`. Only documentation follows it; compiled source is identical to that commit.

- Project: `Glamourer/Glamourer.csproj`; framework `net9.0-windows`; SDK `Dalamud.NET.Sdk/13.1.0`.
- Locked restore and Release build succeeded. An earlier full build emitted only the upstream obsolete `IClientState.LocalPlayer` warning; the final incremental build emitted zero warnings/errors.
- Every project reports the explicit Taiwan Dalamud reference root. No extra build properties are required beyond `DalamudLibPath`.
- Package: `Glamourer/bin/Release/Glamourer/latest.zip`.
- Packaged `DalamudApiLevel`: **13**.
- Packaged `AssemblyVersion`: **9.0.0.1**, unchanged from the upstream project and manifest. Upstream release automation normally supplies release versions; this port does not change version numbers.
- SHA-256: `ca30e2cdbd2e2044ef923f9d5dd099c1377969b063f64e4307bb6cfa2e60e1c6`.
- Reference `api13-tw` tip ships `AssemblyVersion` **1.5.0.18**, in both its project and manifest.
- No deployment or release was performed.

## Runtime verification

Confirmed in game: none.

Mechanical verification on 2026-11-27:

- Signature scanner over the checkout and initialized submodules: **94 patterns, 94 distinct, 0 missing**. Every literal matches at least once in the Taiwan executable. There are no missing mandatory or optional patterns to classify. This does not prove hook ABI or fixed offsets.
- Actual Taiwan assemblies report `ClientLanguage.TraditionalChinese = 7` and `Lumina.Data.Language.TraditionalChinese = 8`; `ClientLanguageExtensions.ToLumina` maps them correctly. The installed `DataManager.GetExcelSheet` delegates to `Excel.GetSheet(language?.ToLumina(), name)`.
- Actual Taiwan Lumina loads Item, Lobby, Tribe, CharaMakeCustomize, ClassJob, World, Addon, HairMakeType, and CharaMakeType with both the explicitly requested English language and current Taiwan language. No UnsupportedLanguageException was reproduced, so the reference's fallback extension is not carried forward.
- Ad-hoc focused verification, using the compiled production GameData and actual Taiwan World sheet: before the fixes, UTF-8/UTF-16 Chinese player names and all eight Taiwan worlds fail. After the fixes, all 901 world rows preserve the global filter's result; eight Taiwan worlds are included only on Taiwan; internal worlds remain excluded. UTF-8/UTF-16 names, invalid/overlong names, Western names, player and retainer creation, JSON identifier reload, and player command parsing pass. English and `ChineseTraditional` (5) keep their previous name rules. The temporary harness uses synthetic name fixtures, not captured player data, and was removed after verification.
- Glamourer API and Penumbra.Api source/pins are unchanged. No IPC endpoint or payload was modified.

Pending in the Taiwan client:

1. Load/reload Glamourer with the separately ported Penumbra; confirm construction, actor list, and UI opening.
2. Select self and another Chinese-named player on Taiwan worlds; apply/revert equipment, customization, dyes, and facewear.
3. Save an automation identifier with a Taiwan world, reload, and verify its application; exercise player-name commands and existing IPC consumers.
4. Verify GPose/Brio actors and redraws, inspect/try-on/dye-preview actors, equipment/weapon/facewear material layouts, and temporary ChangedEquipData reads. Signature matches alone do not verify these fixed offsets or native calling conventions.
5. Exercise advanced dyes and UI resize persistence with upstream behavior; the reference's unrelated behavioral changes were not imported.
6. Traditional Chinese interface: with Dalamud language `tw`, open `/glamourer` and check the main tab bar (`Settings`, `Actors`, `Designs`, `Automation`, `Unlocks`, `NPCs`, `Messages`), design panel collapsing headers and their Settings table, custom sort modes, height unit dropdown, cheat-code tooltip/hints, incognito button tooltip, NPC filter/details, automation application tooltips, `Filter...`/`Level...` hints, item right-click `Try On` menu item, `/glamour help` output, and design-resolver/Penumbra error messages in Chinese; switch Dalamud to English and confirm the same places return to English with stable tab and panel state.

No user decision is required for this branch. Any desired follow-up changes to general Brio/cache/dye behavior are separate work.
- Review fixes: with English, the main tabs, design panel headers and Unlocks table columns read and behave as upstream (open/closed state of the design panels kept); with `tw`, they read in Chinese, keep their state, and the Unlocks columns switch language without a restart.
- Kept-English decisions: under `tw`, Settings shows 快速設計列 options and the sort-mode combo in Chinese (each mode still sorts the same, and the choice survives a restart); a design's Application Rules show 頭部/身體/耳飾 … in the Apply checkboxes; the Advanced Dyes slot combo, the Unlocks overview and the height display in Corgis read Chinese; a new automation set is named 新自動化設定組; the design selector's delete tooltip names 設計; the quick bar keeps its saved position; with English all of these are upstream's text.
- Translation breakage fix: under `tw`, create an automation set: the list reads 新自動化設定組 and the name field and `automation.json` hold `New Automation Set`; after renaming it the list shows the new name; with English the list reads `New Automation Set`.

## Rebase policy

Keep `api13` on the final API 13 upstream revision above; do not cross `507e1268acb34141a8874e82830fe9b396cd67cf`. Review later fixes individually for API, game-binary, and behavior compatibility. Keep all dependency pins coordinated with that upstream base, particularly Penumbra.Api; preserve Glamourer's IPC surface.

GameData branch `api13` starts exactly at `d889f9ef918514a46049725052d378b441915b00`. Additional shared maintenance may append commits there; Glamourer deliberately pins `36e41eed2ddc3b7e3a543d81a8f023f389b81c1a` until any further change is reviewed. Preserve other clients' validators and Worlds DataShare labels.
