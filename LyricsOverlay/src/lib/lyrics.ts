export interface TimedWord {
  text: string;
  /** seconds relative to the start of the track */
  start: number;
  end: number;
}

export interface LyricLine {
  text: string;
  start: number;
  end: number;
  words: TimedWord[];
}

export interface DemoTrack {
  title: string;
  artist: string;
  durationSec: number;
  lines: LyricLine[];
}

/** Intl.Segmenter types are not in the ES2022 lib; declare only the parts we use. */
interface Segment {
  segment: string;
  isWordLike?: boolean;
}
type SegmenterCtor = new (
  locales?: string | string[],
  options?: { granularity?: "grapheme" | "word" | "sentence" },
) => { segment(input: string): Iterable<Segment> };
const Segmenter = (Intl as unknown as { Segmenter?: SegmenterCtor }).Segmenter;

/** Grapheme clusters, never UTF-16 code units: conjuncts and matras stay one visual unit. */
export const graphemeCount = (text: string): number => {
  if (Segmenter) {
    return Array.from(new Segmenter(undefined, { granularity: "grapheme" }).segment(text)).length;
  }
  return Array.from(text).length;
};

/** Whole words as one string each; CJK runs get word-like segments, not character spans. */
const splitWords = (text: string): string[] => {
  if (Segmenter) {
    const words = Array.from(new Segmenter(undefined, { granularity: "word" }).segment(text))
      .filter((part) => part.isWordLike)
      .map((part) => part.segment);
    if (words.length) return words;
  }
  return text.trim().split(/\s+/).filter(Boolean);
};

export const LINE_DURATION = 4.6;

// One demo track spanning Latin, Devanagari, Arabic, Tamil and CJK scripts.
const LYRICS: string[] = [
  "i can hear the rain on the glass",
  "gold light falling on your hands",
  "दिल ने कहा, दिया जलाया",
  "लिए हो तो चलो आगे",
  "مرحبا يا عالم، نور في المساء",
  "வணக்கம் உலகம், இது ஒரு பாடல்",
  "안녕하세요 세계, 빛이 내려와",
  "こんにちは世界、光が降る",
  "你好世界，光落下来",
  "hold on, we are almost home",
];

const lineStart = (index: number) => index * LINE_DURATION + 0.18;

const buildLine = (text: string, index: number): LyricLine => {
  const start = lineStart(index);
  const nextStart = lineStart(index + 1);
  // Never run a word past this line's end, and never into the next line.
  const end = Math.min(start + LINE_DURATION - 0.62, nextStart - 0.05);
  const tokens = splitWords(text);
  const weights = tokens.map(graphemeCount);
  const total = weights.reduce((sum, weight) => sum + weight, 0) || 1;
  const span = Math.max(0.3, end - start);

  let cursor = start;
  const words = tokens.map((token, i) => {
    const share = (span * weights[i]) / total;
    const wordEnd = i === tokens.length - 1 ? Math.min(end, cursor + share) : cursor + share;
    const word: TimedWord = {
      text: token,
      start: cursor,
      end: Math.max(cursor + 0.01, wordEnd),
    };
    cursor = word.end;
    return word;
  });

  return { text, start, end, words };
};

export const DEMO_TRACK: DemoTrack = {
  title: "Neon Hours",
  artist: "Vela Grey",
  durationSec: LYRICS.length * LINE_DURATION,
  lines: LYRICS.map(buildLine),
};

export const TRACK_LOOP = DEMO_TRACK.durationSec;

/** Small invariant check: timings must be ordered and no word may run into the next line. */
export const isTrackMonotonic = (track: DemoTrack): boolean =>
  track.lines.every((line, index, lines) =>
    line.words.every(
      (word, i) =>
        word.end > word.start &&
        (i === 0 || word.start >= line.words[i - 1].start) &&
        word.end <= line.end,
    ) &&
    (index === 0 || line.start >= lines[index - 1].end),
  );
