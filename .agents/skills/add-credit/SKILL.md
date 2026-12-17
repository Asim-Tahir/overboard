---
name: add-credit
description: Use when adding or updating a credit for an asset (3D model, character, animation, font, music, SFX, tool, texture, icon) in the Overboard project, or when an asset is removed and its credit must be dropped. Keeps the README Credit section and the main menu CREDITS dialog in sync.
---

# Add Credit (Overboard)

## Overview

Every third-party asset is credited in **two** places that must stay in sync:

1. `README.md` → the `## Credit` list
2. `Assets/UI/MainMenu/MainMenuUIController.cs` → the `CreditEntries` array (rendered by the main menu CREDITS dialog)

Updating only one of them is the most common mistake.

## Steps

1. **README.md** — add a list item under `## Credit`, matching the existing style:
   `- [Asset name](asset-url) by [Author](author-url)`
   - Keep any `utm_*` query params the source gave you (Pixabay attribution links include them).
2. **MainMenuUIController.cs** — add an entry to `CreditEntries`, always with named arguments:
   ```csharp
   new CreditEntry(
       title: "Asset name",
       author: "Author",
       assetUrl: "https://...",
       authorUrl: "https://..."
   ),
   ```
3. **Missing links** — omit the named argument (`assetUrl:` or `authorUrl:`). The name still shows, just not as a link. Never point one at the other's URL as a stand-in.
4. **Verify**:
   - `README.md`: the item is under `## Credit` with the asset link and author link.
   - `MainMenuUIController.cs`: a matching `CreditEntry` exists with named arguments and the same title, author and URLs as the README.
   - Unity console: take the cursor first with `unity command console status --project-path <project> --format json`, make the edits, then check `compilationFailed` is false and read new errors with `unity command console get -- --since <cursor> --level error`. Do not enter Play mode for this.
5. **Removing an asset** — delete its README line *and* its `CreditEntry`; the dialog skips rows with no links.

## Rules

- `title` is the asset name; `author` is the creator/publisher, exactly as in the README.
- Use the README's URLs verbatim (minus `utm_*` except on Pixabay attribution links).
- Author text wraps to a second line; do not truncate it with ellipsis.
- Credit entries are data only: no per-entry code, no special-casing in `BuildCredits`.

## Common mistakes

- Updating only the README (or only the menu).
- Positional `CreditEntry` arguments, which silently swap `assetUrl` and `authorUrl` — always use names.
- Dropping the Pixabay `utm_*` params that the README includes.
- Inventing an author link when the README has none.
