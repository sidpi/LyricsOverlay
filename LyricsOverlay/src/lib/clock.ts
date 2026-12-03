import { useEffect, useState } from "react";
import { DEMO_TRACK, TRACK_LOOP, type LyricLine } from "./lyrics";
import { useAppStore } from "../store/useAppStore";

export interface LyricFrame {
  time: number;
  /** active line index; -1 before the first line */
  activeLineIndex: number;
  activeWordIndex: number;
  line: LyricLine;
  lineProgress: number;
  wordProgress: number;
  /** legacy aliases used by the style engines */
  lineIndex: number;
  activeWord: number;
}

let baseSeconds = 0;
let baseStamp = typeof performance !== "undefined" ? performance.now() : 0;
let hostAnchor: { time: number; stamp: number } | null = null;

/** The host clock is authoritative; an injected <audio> element wins when one is present. */
export const currentTime = (): number => {
  const audio = typeof document === "undefined"
    ? null
    : (document.querySelector("audio") as HTMLAudioElement | null);
  if (audio && Number.isFinite(audio.currentTime)) return audio.currentTime;

  const { connected, positionMs, durationMs } = useAppStore.getState().overlay;
  if (connected && durationMs > 0) {
    const reported = Math.min(positionMs / 1000, durationMs / 1000);
    if (!hostAnchor || Math.abs(reported - hostAnchor.time) > 0.05) {
      hostAnchor = { time: reported, stamp: performance.now() };
    }
    return hostAnchor.time + (performance.now() - hostAnchor.stamp) / 1000;
  }
  hostAnchor = null;

  const now = typeof performance !== "undefined" ? performance.now() : baseStamp;
  return (baseSeconds + (now - baseStamp) / 1000) % TRACK_LOOP;
};

export const frameAt = (time: number): LyricFrame => {
  const lines = DEMO_TRACK.lines;
  let activeLineIndex = 0;
  for (let i = 0; i < lines.length; i += 1) {
    if (lines[i].start <= time) activeLineIndex = i;
  }

  const line = lines[activeLineIndex];
  const nextStart = lines[activeLineIndex + 1]?.start ?? Infinity;
  const lineProgress = Math.min(
    1,
    Math.max(0, (time - line.start) / Math.max(0.001, nextStart - line.start)),
  );

  // Only a word whose own [start, end] contains now is active. A silence or instrumental gap
  // therefore clears the highlight instead of freezing it on the last word of a finished line.
  let activeWordIndex = -1;
  for (let i = 0; i < line.words.length; i += 1) {
    const word = line.words[i];
    if (time >= word.start && time <= word.end) activeWordIndex = i;
  }

  const word = line.words[activeWordIndex];
  const wordProgress = word
    ? Math.min(1, Math.max(0, (time - word.start) / Math.max(0.001, word.end - word.start)))
    : 0;

  return {
    time,
    activeLineIndex,
    activeWordIndex,
    line,
    lineProgress,
    wordProgress,
    lineIndex: activeLineIndex,
    activeWord: activeWordIndex,
  };
};

/** One rAF loop for the hero and every gallery card; never a per-component timer. */
const listeners = new Set<(frame: LyricFrame) => void>();
let rafId = 0;
let currentFrame = frameAt(currentTime());
let lastTime = Number.NaN;

const schedule = (callback: FrameRequestCallback) =>
  typeof requestAnimationFrame === "function"
    ? requestAnimationFrame(callback)
    : window.setTimeout(() => callback(performance.now()), 16);
const cancel = (id: number) => {
  if (typeof cancelAnimationFrame === "function") cancelAnimationFrame(id);
  else window.clearTimeout(id);
};

const tick = () => {
  const time = currentTime();
  if (time !== lastTime) {
    lastTime = time;
    currentFrame = frameAt(time);
    listeners.forEach((listener) => listener(currentFrame));
  }
  rafId = schedule(tick);
};

export const useLyricFrame = (_fps = 60, enabled = true): LyricFrame => {
  const [frame, setFrame] = useState<LyricFrame>(currentFrame);

  useEffect(() => {
    if (!enabled) return;
    listeners.add(setFrame);
    if (!rafId) rafId = schedule(tick);
    return () => {
      listeners.delete(setFrame);
      if (!listeners.size && rafId) {
        cancel(rafId);
        rafId = 0;
      }
    };
  }, [enabled]);

  return frame;
};
