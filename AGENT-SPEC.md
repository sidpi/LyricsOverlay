# Multilingual emoji — CJK (zh/ja) implementation spec (Command Code)

You are in an isolated git worktree of LyricsOverlay. Current system: unified maps in
`LyricsOverlay/src/lib/emoji.ts` + `LyricOverlay/Rendering/SemanticEmoji.cs` (all languages in
one dictionary each), phrase scan + feeling fallback already built. Add zh/ja support + fixes.

## A. `LyricsOverlay/src/lib/emoji.ts`

1. **Fix `normalizeWord`** (current bug: strips combining marks, breaking Hindi matras):
   NFC-normalize first, keep `\p{L}\p{M}\p{N}` plus ZWJ/ZWNJ at edges:
   `word.trim().normalize("NFC").toLowerCase().replace(/^[^\p{L}\p{M}\p{N}\u200C\u200D]+|[^\p{L}\p{M}\p{N}\u200C\u200D]+$/gu, "")`
   (English behavior unchanged.)
2. **Romanized variant key + indexes** (identical algorithm backend-side):
   `romanVariantKey(t)`: only for tokens matching `/^[a-z][a-z']*$/` (after normalize): NFD-strip
   diacritics (`/[\u0300-\u036f]/g`), `ph→p`, collapse doubled vowels (`aa→a` etc via `([aeiou])\1+→$1`),
   collapse doubled consonants (`([bcdfghjklmnpqrstvwxyz])\1+→$1`), trailing `ou→o` (len>3), trailing `oh→o` (len>3).
   Build lazy indexes at module load: for `SEMANTIC_EMOJI`, `PHRASE_EMOJI`, `MOOD_LEXICON` entries whose
   key is latin-only (letters/spaces/apostrophes), map `romanVariantKey(key)→value` (first wins).
   Lookup order additions: singles — after exact+existing stems miss, try roman index with
   `romanVariantKey(normalized)`; phrases — after exact 4→2 scan misses, retry 4→2 with per-token
   romanVariantKey joined key against phrase roman index; mood — `moodForToken` fallback similarly.
   Density hash inputs unchanged (anchor norm as today).
3. **Add zh singles** to `SEMANTIC_EMOJI`: 世界=🌍, 寂寞=🥺, 快樂=😊, 孤單=🥺, 時間=⏰, 永遠=♾️, 一起=🤝, 等待=⏳, 相信=🙏, 明白=💡, 微笑=😊, 回憶=💭, 心裡=💗, 一生=♾️, 心中=💗, 你我=💞, 今天=📅, 昨天=💭, 勇敢=💪, 生活=🌱, 擁抱=🤗, 眼淚=😢, 未來=🌅, 期待=🌈, 流浪=🍃, 明天=🌅, 過去=💭, 眼睛=👀, 為何=❓, 為什麼=❓, 離開=🚶, 520=💕, 1314=♾️
4. **Add ja singles**: いい=👍, いつも=🔁, また=🔁, 今日=📅, きっと=✨, 世界=🌍, 明日=🌅, 忘れ=🙈, 未来=🔮, いつ=❓, 生き=🌱, いつか=🌅, 二人=👫, 想い=💭, ずっと=♾️, 僕ら=👥, 言葉=💬, ここ=📍, 誰か=👤, 日々=📅, 自分=👤, 一人=🧍, 好き=🫶, 大好き=💗, すき=🫶, だいすき=💗, suki=🫶, daisuki=💗, 思い出=📸, そば=📍, どこ=❓, 時間=⏳, もっと=🔝, 見え=👀, 気持ち=💓, 伝え=💬, 全て=🌐, 思い=💭
   (Note: if `好き` already exists with 💗, change it to 🫶.)
5. **Add zh phrases** to `PHRASE_EMOJI` (63): 愛你=💗, 我心=💗, 愛是=💗, 的雲=☁️, 的月=🌙, 我的心=💗, 的思念=💭, 的心=💗, 你的天空=🌤️, 我的天空=🌤️, 的淚=😢, 任寂寞=🥺, 世界的另一邊=🌍, 在世界的另一邊=🌍, 濕的淚=😢, 掛滿濕的淚=😭, 灰的臉=😔, 的歌=🎵, 層層的思念=💭, 飄流在世界=🍃, 寂寞侵犯=🥺, 任寂寞侵犯=🥺, 一遍一遍=🔁, 長長的思念=💭, 劃著長長的思照=💭, 冷的月=🌙, 放逐在世界=🚶, 寂寞佔據=🥺, 任寂寞佔據=🥺, 一夜一夜=🌙, 深深的思念=💭, 藏著深深的思念=💭, 等待在世界=⏳, 寂寞嬉笑=🥺, 任寂寞嬉笑=🥺, 一年一年=⏳, 你的臉=😊, 風中=💨, 的風=💨, 我想你=😔, 但願=🌈, 孤單的=🥺, 記起=💭, 的秘密=🤫, 的路=🛣️, 的夢=💭, 心裡面=💗, 的夜=🌙, 的愛=💗, 幸福的=😊, 快樂的=😊, 我願=🌠, 的雨=🌧️, 我笑=😊, 的日子=📅, 你的心=💗, 我心裡面=💗, 的痛=😣, 原諒我=🙏, 你心=💗, 你的夢=💭, 如風=💨, 昨天的=💭
   (Fix typo check: 劃著長長的思念 is the intended key.)
6. **Add ja phrases** to `PHRASE_EMOJI` (52): 手を=🤝, 探し=🔍, 抱き=🤗, 今日も=📅, 強く=💪, 笑って=😊, 信じ=🙏, 生きて=🌱, 愛し=💗, 泣い=😢, 何も=🚫, 目を=👀, 心の=💗, 見て=👀, 僕らは=👥, 今も=⏳, そばに=📍, 夢を=💭, 風に=🍃, 知って=🧠, の心=💗, 溢れ=💧, 泣いて=😢, 待って=⏳, 見つめ=👀, を探し=🔍, あの日=📅, 止ま=🛑, 忘れない=📌, 心に=💗, を探=🔍, いつまでも=♾️, 気づ=💡, 空に=🌌, 歩い=🚶, 知らない=🤷, ここに=📍, 前に=⏩, 大人に=🧑, 消えて=💨, 胸に=💗, 恋を=💘, 今は=⏳, の声=🔊, 優しさ=🥰, 優しく=🥰, 忘れて=🙈, 抱きしめ=🤗, 一緒に=👫, 手に=✋
7. **Add zh mood lexicon** to `MOOD_LEXICON`: 心 love×2, 幸福 joy×2, 天空 peace×1, 思念 lonely×2, 笑 joy×2, 想念 lonely×2, 雨 sad×1, 爱 love×2, 光 hope×1, 希望 hope×2, 月亮 nostalgia×1, 泪 sad×2, 眼泪 sad×2, 孤独 lonely×2, 星 hope×1, 黑暗 sad×1, 温暖 joy×1, 恐惧 sad×2, 悲伤 sad×2, 安静 peace×1
8. **Add ja mood lexicon**: 愛 love×2, 夢 hope×1, 涙 sad×2, 恋 love×2, 幸せ joy×2, 笑顔 joy×1, 雨 sad×1, 星 hope×1, 悲しみ sad×2, 希望 hope×2, 闇 sad×1, 桜 nostalgia×1, 怒り anger×2, 恐怖 sad×1, 静けさ peace×2, 自慢 joy×1, yume hope×1, sora peace×1, egao joy×1, namida sad×2, hikari hope×1, shiawase joy×2, ame sad×1, hoshi hope×1, kanashimi sad×2, sabishisa lonely×2, kibou hope×2, kokoro love×1

## B. `LyricOverlay/Rendering/SemanticEmoji.cs` (CJK side)

1. **Normalize**: `FormC` first (`word.Trim().Normalize(NormalizationForm.FormC)`), keep existing trim/lower logic. (AG handles the same one-line change region — if you both touch Normalize, keep it identical FormC.)
2. **Roman variant mirror**: `RomanVariantKey(string)` identical algorithm (FormD strip NonSpacingMark only when token chars are all ≤ U+024F or apostrophe; ph→p; collapse doubled vowels; collapse doubled consonants; trailing ou→o / oh→o for len>3). Static roman indexes built from Map/Phrases/MoodLexicon latin-only keys (first wins). `ForWord`: after existing stem attempts, retry roman index with RomanVariantKey(normalized). `ResolveLine` phrases: after exact scan miss, retry 4→2 with per-token RomanVariantKey joined key vs phrase roman index. Fallback lexicon lookup (`TryLookupStemmed` call sites): add roman-index fallback similarly.
3. **Data**: add the SAME zh/ja singles (incl. 520/1314, suki family with 好き=🫶 demotion — set 好き to 🫶 if present, else add), zh/ja phrases, zh/ja mood lexicon entries from §A lists above (identical keys/emojis/weights) into `Map`/`Phrases`/`MoodLexicon`.
4. **Glued-token rejoining (BE CJK matching)**: add `ResolveLineWords(OverlayStyle, IReadOnlyList<TimedWord> words, int lineIndex, bool allowFallback = true)`:
   - Build match units: start new unit at each word unless (word.Glued) OR (previous unit's last token AND this token are both single-rune CJK: Han/Kana/Hangul ranges) — then append to previous unit. Unit text = concat of member texts; keep per-char → original token index map.
   - Matching: (a) token-sequence scan over units using existing logic (phrases by space-joined normalized unit texts for multi-unit phrases; singles by unit text); (b) substring scan inside multi-rune CJK units: spaceless keys (phrase keys with spaces removed + single keys) searched left-to-right longest-first at each position, anchor = original token index containing match end; consume matched char ranges so units' remaining substrings+later units continue (simplify: process units independently for substring matches, then token-sequence scan fills remaining non-overlapping space — document your approach in summary).
   - Density hash: anchor = original token index; norm = normalized anchor token text (for substring matches use matched key's last token norm if single-token key, else unit norm tail — pick one rule, apply consistently, note it).
   - Feeling fallback: score over units (single-token units via lexicon lookup; CJK units via substring lexicon search, anchor char token), same thresholds/flips/gate as existing fallback.
   - Migrate call sites to ResolveLineWords passing TimedWords: KaraokeRenderer (already has words), DrawBranches, DrawFisheye (build array for active row from ctx.Words), DrawConstellation, DrawWholeLineEmojis (ctx.Words available), ScatterRenderer.Draw (words available; ghost stays null). Keep `ResolveLine(string[])` working (delegate with glued info unknown → units = words as-is) for compatibility.
   - Fisheye/Scatter allowFallback: false as now.

## Constraints
- FE: only `LyricsOverlay/src/lib/emoji.ts`. BE: `SemanticEmoji.cs` + call-site files (`KaraokeRenderer.cs`, `StyleRenderers.cs`, `ScatterRenderer.cs`) for the ResolveLineWords migration only. No new packages.
- Builds: `npm run build` (in `LyricsOverlay/`) and `dotnet build LyricOverlay/LyricOverlay.csproj` must pass.

## Verification (report actuals)
- FE node spot-checks (high): `["我爱你"]`→❤️@0? (single 爱 inside compound token — FE Segmenter would tokenize 爱你 as one word token 我爱你; your resolver gets word tokens as given: test `["我","爱","你"]` → 💗@2 via 爱你 phrase), `["mohabat"]` → 💖 (variant of mohabbat lexicon? mohabbat is hi lexicon — FE unified: expect love mood fallback ❤️@0 via roman index), `["好き"]` → 🫶@0, `["520"]` → 💕@0, `["dance","all","night"]` → 🎉@2 (unchanged).
- BE: dotnet build + headless Kinetic renders with texts `我爱你 月亮代表我的心` and `愛してる 涙` (quoted args, Start-Process -Wait, PNGs to %TEMP%) exit 0; describe what rendered (you may not view PNGs — report file exists/size + any debug output).
- Final summary: changed files, spot-check actuals, build/render results, BE substring-anchor rule chosen.