import { useEffect, useState } from "react";

/** Word positions must not be measured until the complex-script faces are actually loaded. */
export const fontsReady: Promise<unknown> =
  typeof document === "undefined"
    ? Promise.resolve()
    : Promise.all([
        document.fonts.load('400 24px "Noto Sans Devanagari"', "दिल"),
        document.fonts.load('700 24px "Noto Sans Devanagari"', "दिल"),
      ]).then(() => document.fonts.ready);

export const useFontsReady = (): boolean => {
  const [ready, setReady] = useState(false);

  useEffect(() => {
    let live = true;
    void fontsReady.then(() => {
      if (live) setReady(true);
    });
    return () => {
      live = false;
    };
  }, []);

  return ready;
};
