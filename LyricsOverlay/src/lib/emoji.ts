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
};

const THRESHOLDS: Record<EmojiDensity, number> = { low: 0.18, medium: 0.38, high: 0.65 };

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
