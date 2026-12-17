import { AnimatePresence, motion } from "framer-motion";
import { useRef } from "react";
import { hexA } from "../lib/color";
import { resolveLineEmojis } from "../lib/emoji";
import { DEMO_TRACK } from "../lib/lyrics";
import { POOL, resamplePath, shapeIndexFor, type ShapePoint } from "../lib/constellationShapes";
import { LyricWord } from "../components/LyricWord";
import type { EngineProps } from "./types";

const W = 1000;
const H = 560;

const BOX_X = 60;
const BOX_Y = 40;
const BOX_W = 880;
const BOX_H = 480;

const LABEL_HALF_W = 100;
const LABEL_TOP = 30;
const LABEL_HEIGHT = 76;
const LABEL_OFFSET = 26;

type Pt = [number, number];

const toViewBox = (points: readonly ShapePoint[]): Pt[] =>
  points.map(([x, y]) => [BOX_X + x * BOX_W, BOX_Y + y * BOX_H]);

const centroidOf = (points: readonly Pt[]): Pt => {
  if (points.length === 0) return [W / 2, H / 2];
  let sx = 0;
  let sy = 0;
  for (const [x, y] of points) {
    sx += x;
    sy += y;
  }
  return [sx / points.length, sy / points.length];
};

const clamp = (value: number, min: number, max: number) =>
  Math.min(Math.max(value, min), max);

/** Offset from the node outward from the shape centroid, clamped to keep the label in view. */
const labelPoint = (point: Pt, centroid: Pt): Pt => {
  const vx = point[0] - centroid[0];
  const vy = point[1] - centroid[1];
  const length = Math.hypot(vx, vy) || 1;
  const x = point[0] + (vx / length) * LABEL_OFFSET;
  const y = point[1] + (vy / length) * LABEL_OFFSET;
  return [
    clamp(x, LABEL_HALF_W, W - LABEL_HALF_W),
    clamp(y, LABEL_TOP, H - LABEL_HEIGHT + LABEL_TOP),
  ];
};

/** Connected glowing star nodes in a seeded classic constellation shape, one word per star. */
export function ConstellationEngine({ frame, colors, font, emojiSettings }: EngineProps) {
  const lineEmojis = resolveLineEmojis(
    frame.line.words.map((word) => word.text),
    frame.lineIndex,
    emojiSettings?.density ?? "medium",
    emojiSettings?.enabled ?? false,
  );
  const words = frame.line.words;
  const wordCount = Math.max(1, words.length);
  const lineIndex = frame.lineIndex;
  const lineText = frame.line.text;
  const songSeed = `${DEMO_TRACK.artist}|${DEMO_TRACK.title}`;

  const prevLine = lineIndex > 0 ? DEMO_TRACK.lines[lineIndex - 1] : null;
  const prevPrevLine = lineIndex > 1 ? DEMO_TRACK.lines[lineIndex - 2] : null;
  const prevSongSeed = prevLine ? songSeed : null;
  const shapeIndex = shapeIndexFor(
    songSeed,
    lineIndex,
    lineText,
    prevSongSeed,
    prevLine?.text ?? null,
    prevLine ? lineIndex - 1 : null,
  );
  const prevShapeIndex = prevLine
    ? shapeIndexFor(
        songSeed,
        lineIndex - 1,
        prevLine.text,
        prevPrevLine ? songSeed : null,
        prevPrevLine?.text ?? null,
        prevPrevLine ? lineIndex - 2 : null,
      )
    : shapeIndex;
  const morphDuration = prevSongSeed !== null && prevSongSeed !== songSeed ? 0.7 : 0.45;

  const points = toViewBox(resamplePath(POOL[shapeIndex], wordCount));
  const startPoints: Pt[] = prevLine
    ? toViewBox(resamplePath(POOL[prevShapeIndex], wordCount))
    : points;
  const centroid = centroidOf(points);

  // Reset AnimatePresence on a track wrap so line 0 does not ghost-fade the last line.
  const cycleRef = useRef({ lineIndex, cycle: 0 });
  if (cycleRef.current.lineIndex !== lineIndex) {
    if (lineIndex < cycleRef.current.lineIndex) cycleRef.current.cycle += 1;
    cycleRef.current.lineIndex = lineIndex;
  }
  const cycle = cycleRef.current.cycle;

  return (
    <div className="absolute inset-0 overflow-hidden" style={{ fontFamily: font }}>
      <svg
        viewBox={`0 0 ${W} ${H}`}
        preserveAspectRatio="xMidYMid meet"
        style={{ position: "absolute", inset: 0, width: "100%", height: "100%" }}
      >
        <defs>
          <radialGradient id="star-halo">
            <stop offset="0%" stopColor="#fff" stopOpacity="0.95" />
            <stop offset="35%" stopColor="#fff" stopOpacity="0.35" />
            <stop offset="100%" stopColor="#fff" stopOpacity="0" />
          </radialGradient>
          <filter id="star-glow" x="-80%" y="-80%" width="260%" height="260%">
            <feGaussianBlur stdDeviation="5" result="b" />
            <feMerge>
              <feMergeNode in="b" />
              <feMergeNode in="SourceGraphic" />
            </feMerge>
          </filter>
        </defs>

        <AnimatePresence key={cycle}>
          <motion.g
            key={`line-${lineIndex}`}
            initial={{ opacity: 1 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: [0.5, 0], y: [0, 16] }}
            transition={{ opacity: { duration: 0.45, ease: "easeOut" }, y: { duration: 0.45, ease: "easeInOut" } }}
          >
            {Array.from({ length: Math.max(0, wordCount - 1) }, (_, i) => {
              const fromStart = startPoints[i];
              const fromEnd = startPoints[i + 1];
              const toStart = points[i];
              const toEnd = points[i + 1];
              const reached = i <= frame.activeWord && i + 1 <= frame.activeWord + 1;
              return (
                <motion.line
                  key={`edge-${i}`}
                  initial={{
                    x1: fromStart[0],
                    y1: fromStart[1],
                    x2: fromEnd[0],
                    y2: fromEnd[1],
                    opacity: 0,
                    stroke: hexA(colors.secondaryText, 0.13),
                    strokeWidth: 0.9,
                  }}
                  animate={{
                    x1: toStart[0],
                    y1: toStart[1],
                    x2: toEnd[0],
                    y2: toEnd[1],
                    opacity: 1,
                    stroke: reached ? hexA("#ffffff", 0.55) : hexA(colors.secondaryText, 0.13),
                    strokeWidth: reached ? 1.3 : 0.9,
                  }}
                  transition={{
                    x1: { duration: morphDuration, ease: "easeInOut" },
                    y1: { duration: morphDuration, ease: "easeInOut" },
                    x2: { duration: morphDuration, ease: "easeInOut" },
                    y2: { duration: morphDuration, ease: "easeInOut" },
                    opacity: { duration: 0.3, delay: i * 0.05, ease: "easeOut" },
                    stroke: { duration: 0.3, ease: "easeOut" },
                    strokeWidth: { duration: 0.3, ease: "easeOut" },
                  }}
                />
              );
            })}

            {words.map((word, i) => {
              const point = points[i] ?? points[points.length - 1];
              const startPoint = startPoints[i] ?? startPoints[startPoints.length - 1];
              const reached = i <= frame.activeWord;
              const active = i === frame.activeWord;
              const dx = startPoint[0] - point[0];
              const dy = startPoint[1] - point[1];
              const label = labelPoint(point, centroid);
              const sinceWordEnd = frame.time - word.end;
              let haloOpacity = 0;
              if (active) {
                haloOpacity = 0.25 + 0.45 * frame.wordProgress;
              } else if (i === frame.activeWord - 1 && sinceWordEnd >= 0 && sinceWordEnd < 0.3) {
                haloOpacity = 0.7 * (1 - sinceWordEnd / 0.3) ** 2;
              }

              return (
                <motion.g
                  key={`node-${i}`}
                  initial={{ opacity: 0 }}
                  animate={{ opacity: 1 }}
                  transition={{ duration: 0.32, delay: i * 0.05, ease: "easeOut" }}
                >
                  <motion.circle
                    fill="url(#star-halo)"
                    initial={{ cx: startPoint[0], cy: startPoint[1], r: 36, opacity: 0 }}
                    animate={{
                      cx: point[0],
                      cy: point[1],
                      r: active ? 54 : 36,
                      opacity: haloOpacity,
                    }}
                    transition={{
                      cx: { duration: morphDuration, ease: "easeInOut" },
                      cy: { duration: morphDuration, ease: "easeInOut" },
                      r: { type: "spring", stiffness: 240, damping: 20 },
                      opacity: { duration: 0.24, ease: "easeOut" },
                    }}
                  />
                  <motion.circle
                    initial={{
                      cx: startPoint[0],
                      cy: startPoint[1],
                      r: active ? 10 : reached ? 6.5 : 4,
                      fill: reached ? "#fff" : hexA(colors.secondaryText, 0.38),
                    }}
                    animate={{
                      cx: point[0],
                      cy: point[1],
                      r: active ? 10 : reached ? 6.5 : 4,
                      fill: reached ? "#fff" : hexA(colors.secondaryText, 0.38),
                    }}
                    filter={reached ? "url(#star-glow)" : undefined}
                    transition={{
                      cx: { duration: morphDuration, ease: "easeInOut" },
                      cy: { duration: morphDuration, ease: "easeInOut" },
                      r: { type: "spring", stiffness: 360, damping: 18 },
                      fill: { duration: 0.25, ease: "easeOut" },
                    }}
                  />
                  <motion.g
                    initial={{ x: dx, y: dy }}
                    animate={{ x: 0, y: 0 }}
                    transition={{
                      x: { duration: morphDuration, ease: "easeInOut" },
                      y: { duration: morphDuration, ease: "easeInOut" },
                    }}
                  >
                    <foreignObject
                      x={label[0] - LABEL_HALF_W}
                      y={label[1] - LABEL_TOP}
                      width={LABEL_HALF_W * 2}
                      height={LABEL_HEIGHT}
                      style={{ overflow: "visible" }}
                    >
                      <LyricWord
                        text={word.text}
                        active={active}
                        emoji={lineEmojis[i]}
                        highlight={hexA(colors.highlight, 0.18)}
                        style={{
                          width: "100%",
                          textAlign: "center",
                          fontSize: 24,
                          fontWeight: 600,
                          color: active ? "#fff" : reached ? colors.lyricText : colors.secondaryText,
                          opacity: active ? 1 : reached ? 0.78 : 0.45,
                          textShadow: active ? `0 0 26px ${hexA(colors.highlight, 0.8)}` : "none",
                          transition: "color 200ms ease, opacity 200ms ease, text-shadow 200ms ease",
                        }}
                      />
                    </foreignObject>
                  </motion.g>
                </motion.g>
              );
            })}
          </motion.g>
        </AnimatePresence>
      </svg>
    </div>
  );
}
