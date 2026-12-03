import packageInfo from "../../package.json";

/** package.json is synced from the app manifest by scripts/sync-version.mjs. */
export const APP_VERSION = packageInfo.version;

const REPO = "sidpi/LyricsOverlay";
const LATEST_RELEASE = `https://api.github.com/repos/${REPO}/releases/latest`;

export interface ReleaseInfo {
  version: string;
  url: string;
  notes: string;
}

export type UpdateCheck =
  | { state: "upToDate" }
  | { state: "available"; info: ReleaseInfo }
  | { state: "failed" };

const parse = (value: string) => {
  const [core, pre] = value.replace(/^v/i, "").split("-");
  const numbers = core.split(".").map((part) => Number.parseInt(part, 10) || 0);
  while (numbers.length < 3) numbers.push(0);
  return { numbers: numbers.slice(0, 3), pre: pre ?? "" };
};

/** Semver comparison, including prerelease < release. */
export const compareVersions = (left: string, right: string): number => {
  const a = parse(left);
  const b = parse(right);
  for (let i = 0; i < 3; i += 1) {
    if (a.numbers[i] !== b.numbers[i]) return a.numbers[i] - b.numbers[i];
  }
  if (a.pre === b.pre) return 0;
  if (!a.pre) return 1;
  if (!b.pre) return -1;
  return a.pre.localeCompare(b.pre);
};

export const checkForUpdates = async (): Promise<UpdateCheck> => {
  const controller = new AbortController();
  const timeout = window.setTimeout(() => controller.abort(), 8000);
  try {
    const response = await fetch(LATEST_RELEASE, {
      headers: {
        Accept: "application/vnd.github+json",
        "User-Agent": `LyricsOverlay/${APP_VERSION}`,
      },
      signal: controller.signal,
    });
    if (!response.ok) return { state: "failed" };

    const release = (await response.json()) as {
      tag_name?: string;
      html_url?: string;
      body?: string;
    };
    if (!release.tag_name) return { state: "failed" };

    const version = release.tag_name.replace(/^v/i, "");
    if (compareVersions(version, APP_VERSION) <= 0) return { state: "upToDate" };

    return {
      state: "available",
      info: {
        version,
        url: release.html_url ?? `https://github.com/${REPO}/releases/latest`,
        notes: release.body ?? "",
      },
    };
  } catch {
    // Offline, aborted or rate-limited: never throw into the UI.
    return { state: "failed" };
  } finally {
    window.clearTimeout(timeout);
  }
};
