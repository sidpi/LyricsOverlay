export type EmojiDensity = "low" | "medium" | "high";

/** Fonts-safe single pictographs, shared verbatim with the backend. */
export const SEMANTIC_EMOJI: Record<string, string> = {
  fire: "🔥",
  flame: "🔥",
  burn: "🔥",
  blaze: "🔥",
  hell: "🔥",
  love: "❤️",
  heart: "❤️",
  crush: "💘",
  kiss: "💋",
  hug: "🤗",
  broken: "💔",
  night: "🌙",
  moon: "🌙",
  star: "⭐",
  sparkle: "✨",
  shine: "✨",
  glow: "🌟",
  dawn: "🌅",
  sunrise: "🌅",
  sunset: "🌇",
  evening: "🌆",
  midnight: "🌌",
  sky: "🌤️",
  cloud: "☁️",
  rain: "🌧️",
  storm: "⛈️",
  thunder: "⛈️",
  lightning: "⚡",
  snow: "❄️",
  winter: "❄️",
  ice: "🧊",
  freeze: "🥶",
  cold: "🥶",
  hot: "🥵",
  summer: "☀️",
  sun: "☀️",
  sunny: "☀️",
  sunshine: "☀️",
  ocean: "🌊",
  sea: "🌊",
  wave: "🌊",
  beach: "🏖️",
  island: "🏝️",
  mountain: "⛰️",
  forest: "🌲",
  tree: "🌳",
  flower: "🌸",
  rose: "🌹",
  bloom: "🌸",
  spring: "🌷",
  leaf: "🍃",
  wind: "💨",
  dance: "💃",
  music: "🎵",
  song: "🎵",
  sing: "🎤",
  guitar: "🎸",
  piano: "🎹",
  drum: "🥁",
  party: "🎉",
  smile: "😊",
  happy: "😊",
  laugh: "😂",
  joy: "😂",
  cry: "😢",
  tears: "😢",
  sad: "😞",
  lonely: "🥺",
  dream: "💭",
  sleep: "😴",
  tired: "😴",
  eyes: "👀",
  look: "👀",
  see: "👀",
  free: "🕊️",
  fly: "🕊️",
  home: "🏠",
  house: "🏠",
  city: "🌆",
  road: "🛣️",
  travel: "✈️",
  journey: "🧳",
  car: "🚗",
  money: "💰",
  gold: "🪙",
  diamond: "💎",
  crown: "👑",
  king: "👑",
  queen: "👑",
  angel: "👼",
  devil: "😈",
  ghost: "👻",
  magic: "✨",
  battle: "⚔️",
  war: "⚔️",
  blood: "🩸",
  time: "⏰",
  clock: "⏰",
  forever: "♾️",
  always: "♾️",
  hope: "🌈",
  rainbow: "🌈",
  cat: "🐱",
  dog: "🐶",
  bird: "🐦",
  fish: "🐟",
  butterfly: "🦋",
  bee: "🐝",
  wolf: "🐺",
  lion: "🦁",
  tiger: "🐯",
  dragon: "🐉",
  apple: "🍎",
  cherry: "🍒",
  strawberry: "🍓",
  grape: "🍇",
  coffee: "☕",
  tea: "🍵",
  wine: "🍷",
  beer: "🍺",
  pizza: "🍕",
  cake: "🍰",
  candy: "🍬",
  sweet: "🍬",
  honey: "🍯",
  run: "🏃",
  walk: "🚶",
  swim: "🏊",
  win: "🏆",
  trophy: "🏆",
  goal: "🎯",
  book: "📖",
  read: "📚",
  write: "✍️",
  letter: "💌",
  dark: "🌑",
  black: "🖤",
  white: "🤍",
  blue: "💙",
  green: "💚",
  yellow: "💛",
  purple: "💜",
  pink: "💗",
  red: "❤️",
  beautiful: "✨",
  pretty: "🌸",
  young: "🌱",
  life: "🌱",
  death: "💀",
  dead: "💀",
  strong: "💪",
  power: "💪",
  water: "💧",
  drink: "🥤",
  baby: "👶",
  unstoppable: "🚀",
  soulmate: "💞",
  afraid: "😨",
  alone: "😔",
  light: "💡",
  lost: "🧭",
  waiting: "⏳",
  searching: "🔍",
  memories: "💭",
  stuck: "😖",
};

export const PHRASE_EMOJI: Record<string, string> = {
  "in love with": "🥰",
  "fall in love": "💘",
  "falling in love": "💘",
  "first kiss": "💋",
  "true love": "💞",
  "my heart beats": "💓",
  "heart beats": "💓",
  "soul mate": "💞",
  "hold my hand": "🤝",
  "my everything": "💖",
  "broken heart": "💔",
  "my heart broke": "💔",
  "torn apart": "💔",
  "love is gone": "🥀",
  "no more us": "🥀",
  "last goodbye": "👋",
  "say goodbye": "👋",
  "i miss you": "😔",
  "miss you": "😔",
  "without you": "🥺",
  "better days": "🌅",
  "light at the end": "🌟",
  "fresh start": "🌱",
  "new beginning": "🌱",
  "never give up": "💪",
  "wish upon a star": "🌠",
  "brighter days": "☀️",
  "after the rain": "🌈",
  "all alone": "😔",
  "on my own": "🚶",
  "all by myself": "🚶",
  "by myself": "🚶",
  "empty room": "🏚️",
  "empty house": "🏚️",
  "out in the cold": "🥶",
  "talk to myself": "🗣️",
  "shadows on the wall": "🌑",
  "no one there": "🫥",
  "raise a glass": "🥂",
  "cheers to": "🥂",
  "let's dance": "💃",
  "dance all night": "🪩",
  "happy birthday": "🎂",
  "best day ever": "🎉",
  "pop the champagne": "🍾",
  "we made it": "🏆",
  "good times": "🎉",
  "hands up": "🙌",
  "back in the day": "📼",
  "old times": "🕰️",
  "remember when": "💭",
  "childhood days": "🧸",
  "yellow heart": "💛",
  "blue heart": "💙",
  "green heart": "💚",
  "purple heart": "💜",
  "pink heart": "💗",
  "black heart": "🖤",
  "white heart": "🤍",
  "red heart": "❤️",
  "orange heart": "🧡",
  "brown heart": "🤎",
  "stand tall": "💪",
  "stay strong": "💪",
  "can't break me": "🛡️",
  "never back down": "🦁",
  "rise up": "🦅",
  "face the storm": "⛈️",
  "fight for it": "🥊",
  "warrior heart": "⚔️",
  "power within": "⚡",
  "ocean waves": "🌊",
  "calm sea": "🏖️",
  "golden sunset": "🌇",
  "morning light": "🌅",
  "starry night": "🌌",
  "full moon": "🌕",
  "cherry blossom": "🌸",
  "autumn leaves": "🍂",
  "spring flowers": "🌷",
  "gentle rain": "🌦️",
  "deep forest": "🌲",
  "wild flowers": "🌼",
  "set me free": "🕊️",
  "spread my wings": "🦅",
  "open road": "🛣️",
  "no chains": "🔓",
  "break free": "🔓",
  "wild and free": "🐎",
  "on the road": "🚗",
  "far away": "✈️",
  "wide open sky": "🌤️",
  "inner peace": "🧘",
  "at peace": "🕊️",
  "peace of mind": "🕊️",
  "quiet night": "🌃",
  "breathe in": "🌬️",
  "slow down": "🍃",
  "let it go": "🍃",
  "soft rain": "🌧️",
  "calm down": "🌿",
  "heart on fire": "❤️‍🔥",
  "i love you": "💕",
  "love me": "🥺",
  "every time": "🔁",
  "looking for": "🔍",
  "to find": "🔍",
  "all night": "🪩",
  "tired of": "😩",
  "the world": "🌍",
  "the light": "🌟",
  "the pain": "😣",
  "my soul": "💫",
  "come on": "🙌",
  "my love": "💖",
  "your light": "✨",
  "after rain": "🌈",
  "been waiting": "⏳",
  "i've been waiting": "⏳",
  "in love": "🥰",
  "run away": "💨",
  "close my eyes": "😌",
  "music in my soul": "🎶",
  "feel your love": "💞",
  "sunshine after rain": "🌈",
  "the sunshine after rain": "🌈",
  "dream with me": "💫",
  "my baby": "🥰",
  "looking back": "💭",
};

const THRESHOLDS: Record<EmojiDensity, number> = { low: 0.25, medium: 0.5, high: 1.0 };

/** Lowercase, trim, and drop non-letter/digit edges while keeping internal apostrophes. */
export const normalizeWord = (word: string): string =>
  word.toLowerCase().trim().replace(/^[^\p{L}\p{N}]+|[^\p{L}\p{N}]+$/gu, "");

/** Strip common English inflections and return the first map hit. */
export const semanticEmojiForWord = (word: string): string | null => {
  const normalized = normalizeWord(word);
  if (!normalized) return null;

  const hit = (candidate: string): string | null => SEMANTIC_EMOJI[candidate] ?? null;

  const exact = hit(normalized);
  if (exact) return exact;

  if (normalized.endsWith("ies") && normalized.length > 3) {
    const found = hit(`${normalized.slice(0, -3)}y`);
    if (found) return found;
  }

  if (normalized.endsWith("es") && normalized.length > 2) {
    const stem = normalized.slice(0, -2);
    if (/(?:s|x|z|ch|sh)$/.test(stem)) {
      const found = hit(stem);
      if (found) return found;
    }
  }

  if (normalized.endsWith("s") && !normalized.endsWith("ss") && normalized.length > 1) {
    const found = hit(normalized.slice(0, -1));
    if (found) return found;
  }

  if (normalized.endsWith("ing") && normalized.length > 3) {
    const stem = normalized.slice(0, -3);
    const found = hit(stem) ?? hit(`${stem}e`);
    if (found) return found;
  }

  if (normalized.endsWith("ed") && normalized.length > 2) {
    const stem = normalized.slice(0, -2);
    const undoubled = /([bcdfghjklmnpqrstvwxyz])\1$/.test(stem) ? stem.slice(0, -1) : "";
    const found = hit(stem) ?? hit(`${stem}e`) ?? (undoubled ? hit(undoubled) : null);
    if (found) return found;
  }

  return null;
};

/** FNV-1a 32-bit over UTF-8 bytes, matching the backend's density draw. */
const fnv1a = (input: string): number => {
  let hash = 2166136261;
  for (const byte of new TextEncoder().encode(input)) {
    hash ^= byte;
    hash = Math.imul(hash, 16777619);
  }
  return hash >>> 0;
};

/** Stable per-position density draw; no flicker across re-renders or seeks. */
export const emojiForWord = (
  word: string,
  lineIndex: number,
  wordIndex: number,
  density: EmojiDensity,
): string | null => {
  const emoji = semanticEmojiForWord(word);
  if (!emoji) return null;
  const normalized = normalizeWord(word);
  const hash = fnv1a(`${lineIndex}:${wordIndex}:${normalized}:${emoji}`);
  const u = hash / 4294967296;
  return u < THRESHOLDS[density] ? emoji : null;
};

const NEGATORS = new Set(["no", "not", "never", "without", "hardly", "barely", "ain't"]);

const isNegator = (token: string): boolean => NEGATORS.has(token) || token.endsWith("n't");

const passesDensityGate = (
  lineIndex: number,
  anchorIndex: number,
  anchorNorm: string,
  emoji: string,
  density: EmojiDensity,
): boolean => {
  const hash = fnv1a(`${lineIndex}:${anchorIndex}:${anchorNorm}:${emoji}`);
  return hash / 4294967296 < THRESHOLDS[density];
};

export const resolveLineEmojis = (
  words: string[],
  lineIndex: number,
  density: EmojiDensity,
  enabled: boolean,
): (string | null)[] => {
  const result: (string | null)[] = new Array(words.length).fill(null);
  if (!enabled) return result;

  const compressed: { norm: string; originalIndex: number }[] = [];
  words.forEach((word, originalIndex) => {
    const norm = normalizeWord(word);
    if (norm) compressed.push({ norm, originalIndex });
  });

  let i = 0;
  while (i < compressed.length) {
    let matchedLen = 0;
    let matchedEmoji: string | null = null;
    for (let len = 4; len >= 2; len -= 1) {
      if (i + len > compressed.length) continue;
      const key = compressed
        .slice(i, i + len)
        .map((entry) => entry.norm)
        .join(" ");
      const phraseEmoji = PHRASE_EMOJI[key];
      if (phraseEmoji) {
        matchedLen = len;
        matchedEmoji = phraseEmoji;
        break;
      }
    }

    if (matchedEmoji && matchedLen > 0) {
      const anchorIndex = i + matchedLen - 1;
      const anchor = compressed[anchorIndex];
      const suppressedByNegation =
        !isNegator(compressed[i].norm) && i > 0 && isNegator(compressed[i - 1].norm);
      if (
        !suppressedByNegation &&
        passesDensityGate(lineIndex, anchorIndex, anchor.norm, matchedEmoji, density)
      ) {
        result[anchor.originalIndex] = matchedEmoji;
      }
      i += matchedLen;
      continue;
    }

    const entry = compressed[i];
    const single = semanticEmojiForWord(entry.norm);
    if (single && passesDensityGate(lineIndex, i, entry.norm, single, density)) {
      result[entry.originalIndex] = single;
    }
    i += 1;
  }

  return result;
};
