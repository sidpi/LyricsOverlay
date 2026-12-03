import React from "react";
import ReactDOM from "react-dom/client";

import "@fontsource/playfair-display/400.css";
import "@fontsource/noto-sans-devanagari/devanagari-400.css";
import "@fontsource/noto-sans-devanagari/devanagari-700.css";

import "./styles.css";
import App from "./App";
import { DEMO_TRACK, isTrackMonotonic } from "./lib/lyrics";

if (!isTrackMonotonic(DEMO_TRACK)) {
  console.error("Lyric timings are not monotonic");
}

ReactDOM.createRoot(document.getElementById("root") as HTMLElement).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>,
);
