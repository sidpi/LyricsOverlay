import type { CSSProperties } from "react";

interface Props {
  /** One intact word string — never split into UTF-16 units or character spans. */
  text: string;
  active?: boolean;
  highlight?: string;
  emoji?: string | null;
  className?: string;
  style?: CSSProperties;
}

/** A word wrapper whose highlight is a pseudo-element, so it inherits the word's exact geometry. */
export function LyricWord({ text, active = false, highlight = "transparent", emoji, className = "", style }: Props) {
  return (
    <span
      className={`lyric-word ${className}`}
      data-active={active ? "true" : undefined}
      style={{ "--word-highlight": highlight, ...style } as CSSProperties}
    >
      {text}
      {emoji ? (
        <span aria-hidden="true" className="lyric-emoji">
          {emoji}
        </span>
      ) : null}
    </span>
  );
}
