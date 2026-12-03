# Napkin — LyricsOverlay

Read before work. Add only lessons that will recur; delete what stops being true.

## Build & verify
- Studio source is `LyricsOverlay/` (Vite + React 19 + TypeScript + Tailwind 4). Run `npm run build` there; it type-checks then bundles into `LyricOverlay/Studio`.
- Full packaging check: `npm run dist` from `LyricsOverlay/`; installer lands in `dist/`.
- Desktop host: `dotnet run --project LyricOverlay/LyricOverlay.csproj` after the studio build.
- No test suite; `npm run build` is the compile/type check.

## Versioning
- Version has one source of truth: `LyricOverlay/LyricOverlay.csproj`. `LyricsOverlay/scripts/sync-version.mjs` fans it out to package.json, manifest and installer. Never edit the version anywhere else.

## Architecture gotchas
- `LyricOverlay/` is the C#/WPF host; `LyricsOverlay/` is the React studio. Similar names, different stacks.
- Studio previews in `LyricsOverlay/src/engines/` are DOM/CSS approximations at 60 fps. The live overlay paints with SkiaSharp at 30 fps. Match by eye, not pixel-for-pixel.
- Studio talks to the host over named pipe `\\.\pipe\LyricOverlayControl` via `LyricsOverlay/src/lib/bridge.ts`; in a normal browser the bridge is a safe no-op.
- Local `lyrics/Artist - Title.lrc` next to the exe always wins over lrc.red and LRCLIB.

## Repo layout
- One git repo at the root; `LyricsOverlay/` has no nested `.git`.
- Generated, do not edit: `LyricOverlay/Studio/`, `LyricOverlay/bin/`, `LyricOverlay/obj/`, `LyricsOverlay/node_modules/`, `dist/`.
- The root README is the user-facing doc; update it when commands, styles or packaging change.

## Learned corrections
- (none yet)
