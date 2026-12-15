import { AnimatePresence, motion } from "framer-motion";
import { Check, RefreshCw, RotateCcw } from "lucide-react";
import { useEffect, useRef, useState, type ReactNode } from "react";
import { argbToRgb, withArgbAlpha } from "../lib/color";
import { fontStack } from "../lib/styles";
import { APP_VERSION, checkForUpdates, type ReleaseInfo } from "../lib/updater";
import { useAppStore, useT, type InspectorView } from "../store/useAppStore";

function Toggle({
  on,
  onChange,
  disabled = false,
}: {
  on: boolean;
  onChange: (value: boolean) => void;
  disabled?: boolean;
}) {
  return (
    <button
      role="switch"
      aria-checked={on}
      disabled={disabled}
      onClick={() => onChange(!on)}
      className="relative mt-0.5 h-[20px] w-[34px] shrink-0 rounded-full transition-colors duration-200"
      style={{
        background: on ? "#EA7B24" : "rgba(255,255,255,0.14)",
        opacity: disabled ? 0.45 : 1,
      }}
    >
      <motion.span
        layout
        transition={{ type: "spring", stiffness: 520, damping: 34 }}
        className="absolute top-[3px] h-[14px] w-[14px] rounded-full bg-white shadow-[0_1px_4px_rgba(0,0,0,0.5)]"
        style={{ left: on ? 17 : 3 }}
      />
    </button>
  );
}

function Row({
  title,
  subtitle,
  children,
}: {
  title: string;
  subtitle?: string;
  children: ReactNode;
}) {
  return (
    <div className="flex items-start justify-between gap-3 py-[7px]">
      <div className="min-w-0">
        <p className="text-[12.5px] font-medium leading-tight text-white/88">{title}</p>
        {subtitle ? (
          <p className="mt-[3px] text-[10.5px] leading-tight text-white/36">{subtitle}</p>
        ) : null}
      </div>
      {children}
    </div>
  );
}

function SizeView() {
  const textScale = useAppStore((state) => state.overlay.textScale);
  const apply = useAppStore((state) => state.apply);
  const t = useT();
  const percent = Math.round(textScale * 100);
  const fill = ((percent - 60) / 140) * 100;

  return (
    <div>
      <p className="ui-label mb-3">{t("studio.textSize")}</p>
      <div className="flex items-center gap-3">
        <span className="text-[10px] font-semibold text-white/40">A</span>
        <input
          aria-label={t("studio.textSize")}
          type="range"
          min={60}
          max={200}
          step={1}
          value={percent}
          onChange={(event) => apply({ textScale: Number(event.target.value) / 100 })}
          className="range-amber"
          style={{
            background: `linear-gradient(to right, #EA7B24 0%, #EA7B24 ${fill}%, rgba(255,255,255,0.16) ${fill}%, rgba(255,255,255,0.16) 100%)`,
          }}
        />
        <span className="text-[18px] font-semibold leading-none text-white/40">A</span>
      </div>
      <div className="mt-3 flex items-center justify-between">
        <span className="text-[11px] font-medium tabular-nums text-white/55">{percent}%</span>
        <button
          onClick={() => apply({ textScale: 1 })}
          className="text-[11px] font-medium text-white/45 transition-colors hover:text-white"
        >
          {t("studio.reset")}
        </button>
      </div>
    </div>
  );
}

function FontView() {
  const font = useAppStore((state) => state.overlay.font);
  const fonts = useAppStore((state) => state.overlay.fonts);
  const apply = useAppStore((state) => state.apply);
  const t = useT();

  return (
    <div>
      <p className="ui-label mb-2">{t("studio.typeface")}</p>
      <div className="scroll-area -mr-1 max-h-[272px] overflow-y-auto pr-1">
        {fonts.map((name) => {
          const active = name === font;
          return (
            <button
              key={name}
              onClick={() => apply({ font: name })}
              className={`mb-[3px] flex w-full items-center justify-between rounded-[9px] px-2.5 py-[9px] text-left text-[14px] transition-colors duration-150 ${
                active ? "bg-white/10 text-white" : "text-white/68 hover:bg-white/[0.05]"
              }`}
              style={{ fontFamily: fontStack(name) }}
            >
              <span className="truncate">{name}</span>
              {active ? (
                <span className="ml-2 h-[5px] w-[5px] shrink-0 rounded-full bg-[#EA7B24]" />
              ) : null}
            </button>
          );
        })}
      </div>
    </div>
  );
}

function LanguageView() {
  const language = useAppStore((state) => state.overlay.language);
  const languages = useAppStore((state) => state.overlay.languages);
  const apply = useAppStore((state) => state.apply);
  const t = useT();

  return (
    <div>
      <p className="ui-label mb-2">{t("studio.language")}</p>
      <p className="mb-3 whitespace-normal text-[10.5px] leading-tight text-white/36">
        {t("studio.languageHint")}
      </p>
      <div className="grid grid-cols-1 gap-[3px]">
        {languages.map((option) => {
          const active = option.code === language;
          return (
            <button
              key={option.code}
              onClick={() => apply({ language: option.code })}
              aria-pressed={active}
              className={`flex w-full items-center justify-between rounded-[9px] px-2.5 py-[9px] text-left text-[13.5px] transition-colors duration-150 ${
                active ? "bg-white/10 text-white" : "text-white/68 hover:bg-white/[0.05]"
              }`}
            >
              <span className="whitespace-nowrap">{option.name}</span>
              {active ? <Check size={14} strokeWidth={2.4} style={{ color: "#EA7B24" }} /> : null}
            </button>
          );
        })}
      </div>
    </div>
  );
}

const timingButton =
  "flex h-6 w-6 items-center justify-center rounded-[7px] bg-white/[0.07] text-[13px] leading-none text-white/70 transition-colors hover:bg-white/15 hover:text-white";

type UpdateState = "idle" | "checking" | "upToDate" | "available" | "failed";

let autoCheckStarted = false;

function UpdatesView() {
  const t = useT();
  const setNotice = useAppStore((state) => state.setUpdateNotice);
  const dismissNotice = useAppStore((state) => state.dismissUpdateNotice);
  const [auto, setAuto] = useState(() =>
    typeof localStorage === "undefined" ? true : localStorage.getItem("lyricoverlay.autoCheck") !== "false",
  );
  const [state, setState] = useState<UpdateState>("idle");
  const [info, setInfo] = useState<ReleaseInfo | null>(null);

  const run = async (silent = false) => {
    if (!silent) setState("checking");
    const result = await checkForUpdates();
    if (result.state === "available") {
      setInfo(result.info);
      setState("available");
      if (!silent) setNotice(result.info);
    } else if (result.state === "upToDate") {
      setState("upToDate");
      setNotice(null);
    } else {
      setState("failed");
    }
  };

  useEffect(() => {
    if (auto && !autoCheckStarted) {
      autoCheckStarted = true;
      void run(true);
    }
  }, []);

  const toggleAuto = (value: boolean) => {
    setAuto(value);
    if (typeof localStorage !== "undefined") {
      localStorage.setItem("lyricoverlay.autoCheck", String(value));
    }
    if (value) void run(true);
  };

  return (
    <div className="mt-3 border-t border-white/[0.08] pt-3">
      <p className="ui-label mb-2">{t("studio.updates")}</p>
      <div className="rounded-[10px] border border-white/[0.07] bg-white/[0.03] p-2.5">
        <div className="flex items-center justify-between gap-2">
          <span className="text-[11px] text-white/65">
            {t("studio.update.current")} <span className="tabular-nums text-white/40">v{APP_VERSION}</span>
          </span>
          <button
            onClick={() => void run()}
            disabled={state === "checking"}
            className="flex shrink-0 items-center gap-1.5 rounded-[7px] bg-white/[0.07] px-2 py-[5px] text-[10.5px] font-medium text-white/70 transition-colors hover:bg-white/12 disabled:opacity-50"
          >
            <RefreshCw size={11} className={state === "checking" ? "animate-spin" : ""} />
            {t(state === "checking" ? "studio.update.checking" : "studio.update.check")}
          </button>
        </div>

        <Row title={t("studio.update.auto")}>
          <Toggle on={auto} onChange={toggleAuto} />
        </Row>

        {state === "upToDate" ? (
          <p className="mt-1 text-[10.5px] text-white/45">{t("studio.update.upToDate")}</p>
        ) : null}

        {state === "available" && info ? (
          <div className="mt-1">
            <p className="text-[11.5px] font-medium" style={{ color: "#F5A35C" }}>
              {t("studio.update.available").replace("{0}", info.version)}
            </p>
            <p className="mt-1 line-clamp-2 text-[10.5px] leading-tight text-white/45">
              {info.notes.replace(/\s+/g, " ").trim() || t("update.noNotes")}
            </p>
            <div className="mt-2 flex items-center gap-2">
              <button
                onClick={() => window.open(info.url, "_blank", "noopener,noreferrer")}
                className="rounded-[7px] px-2.5 py-[6px] text-[10.5px] font-semibold transition-opacity hover:opacity-85"
                style={{ background: "rgba(234,123,36,0.18)", color: "#F5A35C" }}
              >
                {t("studio.update.updateNow")}
              </button>
              <button
                onClick={dismissNotice}
                className="text-[10.5px] text-white/45 transition-colors hover:text-white"
              >
                {t("studio.update.dismiss")}
              </button>
            </div>
          </div>
        ) : null}

        {state === "failed" ? (
          <div className="mt-1 flex items-center justify-between gap-2">
            <p className="text-[10.5px] text-white/45">{t("studio.update.failed")}</p>
            <button
              onClick={() => void run()}
              className="text-[10.5px] font-medium text-white/65 transition-colors hover:text-white"
            >
              {t("studio.update.retry")}
            </button>
          </div>
        ) : null}
      </div>
    </div>
  );
}

function ScreenView() {
  const overlay = useAppStore((state) => state.overlay);
  const apply = useAppStore((state) => state.apply);
  const t = useT();
  const shiftTiming = (delta: number) =>
    apply({ offsetMs: Math.max(-3000, Math.min(3000, overlay.offsetMs + delta)) });

  return (
    <div>
      <Row title={t("studio.showLyrics")}>
        <Toggle on={!overlay.hidden} onChange={(value) => apply({ hidden: !value })} />
      </Row>

      <div className="my-2 h-px w-full bg-white/[0.09]" />

      <p className="ui-label mb-2">{t("studio.displayMode")}</p>
      <div className="flex gap-1 rounded-[9px] bg-white/[0.04] p-1">
        {[
          { id: "desktopOnly", label: t("studio.desktop") },
          { id: "alwaysOnTop", label: t("studio.anyApp") },
        ].map((mode) => {
          const active = overlay.displayMode === mode.id;
          return (
            <button
              key={mode.id}
              onClick={() => apply({ displayMode: mode.id })}
              className={`flex-1 rounded-[7px] py-[6px] text-[11.5px] font-medium transition-colors ${
                active ? "bg-white/12 text-white" : "text-white/45 hover:text-white/75"
              }`}
            >
              {mode.label}
            </button>
          );
        })}
      </div>
      <p className="mt-[6px] text-[10.5px] leading-tight text-white/36">
        {t(overlay.displayMode === "alwaysOnTop" ? "studio.anyAppHint" : "studio.desktopHint")}
      </p>

      <Row title={t("studio.autoHide")} subtitle={t("studio.autoHideHint")}>
        <Toggle
          on={overlay.hideInFullscreen}
          onChange={(value) => apply({ hideInFullscreen: value })}
        />
      </Row>

      <div className="my-2 h-px w-full bg-white/[0.09]" />

      <Row title={t("studio.keepAwake")} subtitle={t("studio.keepAwakeHint")}>
        <Toggle on={overlay.keepAwake} onChange={(value) => apply({ keepAwake: value })} />
      </Row>
      <Row title={t("studio.fullScreen")} subtitle={t("studio.fullScreenHint")}>
        <Toggle on={overlay.fullScreen} onChange={(value) => apply({ fullScreen: value })} />
      </Row>
      <Row title={t("studio.timing")} subtitle={t("studio.timingHint")}>
        <div className="flex items-center gap-1">
          <button onClick={() => shiftTiming(-100)} className={timingButton} aria-label={t("studio.earlier")}>
            −
          </button>
          <span className="w-[44px] text-center text-[11px] font-medium tabular-nums text-white/60">
            {overlay.offsetMs > 0 ? "+" : ""}
            {(overlay.offsetMs / 1000).toFixed(1)}s
          </span>
          <button onClick={() => shiftTiming(100)} className={timingButton} aria-label={t("studio.later")}>
            +
          </button>
        </div>
      </Row>
      <Row title={t("studio.startWindows")} subtitle={t("studio.startWindowsHint")}>
        <Toggle on={overlay.autoStart} onChange={(value) => apply({ autoStart: value })} />
      </Row>

      <div className="my-3 h-px w-full bg-white/[0.09]" />

      <p className="ui-label mb-2">{t("studio.lyricsSource")}</p>
      <div className="flex gap-1 rounded-[9px] bg-white/[0.04] p-1">
        {["lrc.red", "lrclib"].map((provider) => {
          const active = overlay.lyricsProvider === provider;
          return (
            <button
              key={provider}
              onClick={() => apply({ lyricsProvider: provider })}
              className={`flex-1 rounded-[7px] py-[6px] text-[11.5px] font-medium transition-colors ${
                active ? "bg-white/12 text-white" : "text-white/45 hover:text-white/75"
              }`}
            >
              {provider}
            </button>
          );
        })}
      </div>

      <UpdatesView />
    </div>
  );
}

function ColorRow({
  label,
  value,
  disabled,
  onChange,
}: {
  label: string;
  value: string;
  disabled: boolean;
  onChange: (value: string) => void;
}) {
  return (
    <div className="flex items-center justify-between py-[7px]">
      <span
        className="text-[12.5px] font-medium transition-opacity"
        style={{ color: "rgba(255,255,255,0.78)", opacity: disabled ? 0.4 : 1 }}
      >
        {label}
      </span>
      <input
        type="color"
        aria-label={label}
        value={argbToRgb(value)}
        disabled={disabled}
        onChange={(event) => onChange(withArgbAlpha(value, event.target.value))}
        className="swatch-input"
        style={{ opacity: disabled ? 0.4 : 1, cursor: disabled ? "not-allowed" : "pointer" }}
      />
    </div>
  );
}

function AestheticsView() {
  const overlay = useAppStore((state) => state.overlay);
  const apply = useAppStore((state) => state.apply);
  const t = useT();

  return (
    <div>
      <Row title={t("studio.matchCover")} subtitle={t("studio.matchCoverHint")}>
        <Toggle on={overlay.matchArtwork} onChange={(value) => apply({ matchArtwork: value })} />
      </Row>

      <Row title={t("studio.semanticEmojis")} subtitle={t("studio.semanticEmojisHint")}>
        <Toggle
          on={overlay.semanticEmojis}
          onChange={(value) => apply({ semanticEmojis: value })}
        />
      </Row>

      {overlay.semanticEmojis ? (
        <>
          <p className="ui-label mb-2">{t("studio.emojiDensity")}</p>
          <div className="flex gap-1 rounded-[9px] bg-white/[0.04] p-1">
            {[
              { id: "low", label: t("studio.emojiDensityLow") },
              { id: "medium", label: t("studio.emojiDensityMedium") },
              { id: "high", label: t("studio.emojiDensityHigh") },
            ].map((option) => {
              const active = overlay.emojiDensity === option.id;
              return (
                <button
                  key={option.id}
                  onClick={() => apply({ emojiDensity: option.id })}
                  className={`flex-1 rounded-[7px] py-[6px] text-[11.5px] font-medium transition-colors ${
                    active ? "bg-white/12 text-white" : "text-white/45 hover:text-white/75"
                  }`}
                >
                  {option.label}
                </button>
              );
            })}
          </div>
          <p className="mt-[6px] text-[10.5px] leading-tight text-white/36">
            {t("studio.emojiDensityHint")}
          </p>
        </>
      ) : null}

      <div className="my-2 h-px w-full bg-white/[0.09]" />

      <ColorRow
        label={t("studio.lyricText")}
        value={overlay.textColor}
        disabled={overlay.matchArtwork}
        onChange={(value) => apply({ textColor: value })}
      />
      <ColorRow
        label={t("studio.highlight")}
        value={overlay.highlightColor}
        disabled={overlay.matchArtwork}
        onChange={(value) => apply({ highlightColor: value })}
      />
      <ColorRow
        label={t("studio.secondary")}
        value={overlay.secondaryColor}
        disabled={overlay.matchArtwork}
        onChange={(value) => apply({ secondaryColor: value })}
      />

      <div className="mt-2 flex justify-end">
        <button
          onClick={() => apply({ resetColors: true })}
          disabled={overlay.matchArtwork}
          className="flex items-center gap-1.5 text-[11px] font-medium text-white/45 transition-colors hover:text-white disabled:cursor-not-allowed disabled:opacity-35"
        >
          <RotateCcw size={11} strokeWidth={2.2} /> {t("studio.resetColors")}
        </button>
      </div>
    </div>
  );
}

export function InspectorCard() {
  const view = useAppStore((state) => state.inspector);
  const connected = useAppStore((state) => state.overlay.connected);
  const t = useT();
  const lastView = useRef<InspectorView>("size");
  if (view) lastView.current = view;
  const shown = view ?? lastView.current;

  return (
    <motion.aside
      layout
      initial={{ opacity: 0, y: -8, scale: 0.98 }}
      animate={{ opacity: 1, y: 0, scale: 1 }}
      exit={{ opacity: 0, y: -8, scale: 0.98 }}
      transition={{ type: "spring", stiffness: 380, damping: 32 }}
      style={{ transformOrigin: "top right" }}
      className="glass fixed right-5 top-[56px] z-50 w-[270px] overflow-hidden rounded-[16px] p-4"
    >
      <AnimatePresence mode="wait" initial={false}>
        <motion.div
          key={shown}
          initial={{ opacity: 0, y: 4 }}
          animate={{ opacity: 1, y: 0 }}
          exit={{ opacity: 0, y: -4 }}
          transition={{ duration: 0.18, ease: "easeOut" }}
        >
          {shown === "size" ? <SizeView /> : null}
          {shown === "font" ? <FontView /> : null}
          {shown === "screen" ? <ScreenView /> : null}
          {shown === "aesthetics" ? <AestheticsView /> : null}
          {shown === "language" ? <LanguageView /> : null}
        </motion.div>
      </AnimatePresence>

      {!connected ? (
        <p className="mt-3 border-t border-white/[0.07] pt-2.5 text-[10.5px] leading-tight text-white/30">
          {t("studio.waiting")}
        </p>
      ) : null}
    </motion.aside>
  );
}
