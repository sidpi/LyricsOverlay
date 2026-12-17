export type ShapePoint = readonly [number, number];

/** Big Dipper: handle tip at left, bowl at right — path reads left-to-right. */
export const BigDipper: readonly ShapePoint[] = [
  [0.12, 0.55],
  [0.34, 0.38],
  [0.52, 0.30],
  [0.70, 0.22],
  [0.72, 0.48],
  [0.90, 0.42],
  [0.88, 0.18],
];

/** Cassiopeia: the five-star W. */
export const Cassiopeia: readonly ShapePoint[] = [
  [0.05, 0.30],
  [0.28, 0.58],
  [0.50, 0.28],
  [0.72, 0.58],
  [0.95, 0.30],
];

/** Orion: shoulders, belt, feet. */
export const Orion: readonly ShapePoint[] = [
  [0.18, 0.14],
  [0.82, 0.16],
  [0.58, 0.54],
  [0.50, 0.50],
  [0.42, 0.46],
  [0.30, 0.88],
  [0.74, 0.90],
  [0.50, 0.70],
];

/** Leo: the sickle and body. */
export const Leo: readonly ShapePoint[] = [
  [0.15, 0.65],
  [0.27, 0.50],
  [0.37, 0.35],
  [0.52, 0.30],
  [0.70, 0.38],
  [0.88, 0.50],
];

/** Lyra: Vega and the little parallelogram. */
export const Lyra: readonly ShapePoint[] = [
  [0.50, 0.12],
  [0.72, 0.45],
  [0.68, 0.78],
  [0.32, 0.82],
  [0.48, 0.48],
];

/** Pegasus: the great square with a trailing leg. */
export const Pegasus: readonly ShapePoint[] = [
  [0.12, 0.28],
  [0.42, 0.14],
  [0.74, 0.24],
  [0.66, 0.62],
  [0.88, 0.82],
];

/** Triangle: a simple three-star wedge. */
export const Triangle: readonly ShapePoint[] = [
  [0.50, 0.15],
  [0.18, 0.82],
  [0.82, 0.82],
];

/** Seeded shape pool; index order is part of the shared selection contract. */
export const POOL: readonly (readonly ShapePoint[])[] = [
  BigDipper,
  Cassiopeia,
  Orion,
  Leo,
  Lyra,
  Pegasus,
  Triangle,
];

/** FNV-1a 32-bit over UTF-8 bytes, matching the backend's seed hash. */
export const fnv1a32 = (input: string): number => {
  let hash = 2166136261;
  for (const byte of new TextEncoder().encode(input)) {
    hash ^= byte;
    hash = Math.imul(hash, 16777619);
  }
  return hash >>> 0;
};

/** Deterministic shape choice per line, avoiding a repeat of the previous line's shape. */
export const shapeIndexFor = (
  songSeed: string,
  lineIndex: number,
  lineText: string,
  prevSongSeed: string | null,
  prevLineText: string | null,
  prevLineIndex: number | null,
): number => {
  let idx = fnv1a32(`${songSeed}|${lineIndex}|${lineText}`) % POOL.length;
  if (prevSongSeed != null && prevLineText != null && prevLineIndex != null) {
    const prevIdx = fnv1a32(`${prevSongSeed}|${prevLineIndex}|${prevLineText}`) % POOL.length;
    if (idx === prevIdx) idx = (idx + 1) % POOL.length;
  }
  return idx;
};

/**
 * Resample a polyline to exactly n points.
 * When shrinking, keep the leading points; when growing, interpolate evenly by arc length
 * with both endpoints preserved.
 */
export const resamplePath = (points: readonly ShapePoint[], n: number): [number, number][] => {
  const count = Math.max(0, Math.floor(n));
  if (count === 0 || points.length === 0) return [];
  if (count <= points.length) {
    return points.slice(0, count).map(([x, y]) => [x, y]);
  }

  const cumulative: number[] = [0];
  for (let i = 1; i < points.length; i += 1) {
    const dx = points[i][0] - points[i - 1][0];
    const dy = points[i][1] - points[i - 1][1];
    cumulative.push(cumulative[i - 1] + Math.hypot(dx, dy));
  }

  const total = cumulative[cumulative.length - 1];
  if (total === 0) {
    return Array.from({ length: count }, () => [points[0][0], points[0][1]] as [number, number]);
  }

  const result: [number, number][] = [];
  let segment = 0;
  for (let k = 0; k < count; k += 1) {
    const target = (total * k) / (count - 1);
    while (segment < points.length - 2 && cumulative[segment + 1] < target) {
      segment += 1;
    }
    const start = cumulative[segment];
    const end = cumulative[segment + 1];
    const t = end > start ? (target - start) / (end - start) : 0;
    const [x0, y0] = points[segment];
    const [x1, y1] = points[segment + 1];
    result.push([x0 + (x1 - x0) * t, y0 + (y1 - y0) * t]);
  }

  result[0] = [points[0][0], points[0][1]];
  result[count - 1] = [points[points.length - 1][0], points[points.length - 1][1]];
  return result;
};
