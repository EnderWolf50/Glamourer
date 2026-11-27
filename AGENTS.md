# Glamourer Taiwan API 13 branch

`api13` keeps Ottermandias/Glamourer at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Keep the Glamourer IPC surface and the pinned Penumbra.Api revision unchanged when maintaining Taiwan compatibility.
- Taiwan name and world exceptions apply only to `ClientLanguage.TraditionalChinese` (7). Preserve the validators for other clients.
- The Penumbra.GameData pin comes from EnderWolf50/Penumbra.GameData branch `api13`; coordinate shared changes with Penumbra and other consumers of its Worlds DataShare.
