export type EmojiDensity = "low" | "medium" | "high";

/** Diacritic-stripped, spelling-collapsed key for latin tokens and phrases. */
export const romanVariantKey = (token: string): string | null => {
  let s = token.normalize("NFD").replace(/[\u0300-\u036f]/g, "");
  if (!/^[a-z][a-z']*$/.test(s)) return null;
  s = s.replace(/ph/g, "p");
  s = s.replace(/([aeiou])\1+/g, "$1");
  s = s.replace(/([bcdfghjklmnpqrstvwxyz])\1+/g, "$1");
  if (s.length > 3) s = s.replace(/ou$/, "o");
  if (s.length > 3) s = s.replace(/oh$/, "o");
  return s;
};

const romanKeyForPhrase = (key: string): string | null => {
  if (!/^[a-z][a-z' ]*$/.test(key)) return null;
  const parts: string[] = [];
  for (const token of key.split(" ")) {
    const roman = romanVariantKey(token);
    if (!roman) return null;
    parts.push(roman);
  }
  return parts.join(" ");
};

const buildRomanIndex = <T>(source: Record<string, T>): Map<string, T> => {
  const index = new Map<string, T>();
  for (const [key, value] of Object.entries(source)) {
    const roman = romanKeyForPhrase(key);
    if (roman && !index.has(roman)) index.set(roman, value);
  }
  return index;
};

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
  unstoppable: "🚀",
  soulmate: "💞",
  afraid: "😨",
  alone: "😔",
  light: "💡",
  lost: "🧭",
  waiting: "⏳",
  searching: "🔍",
  memories: "💭",
  stuck: "😖",
  pain: "😣",
  friends: "🤝",
  remember: "💭",
  mind: "🧠",
  find: "🔍",
  call: "📞",
  real: "💯",
  wrong: "❌",
  best: "🏆",
  care: "🫶",
  please: "🙏",
  god: "🙏",
  words: "💬",
  lose: "😞",
  crazy: "🤯",
  believe: "🙏",
  soul: "💫",
  together: "🤝",
  hate: "😠",
  世界: "🌍",
  寂寞: "🥺",
  快樂: "😊",
  孤單: "🥺",
  永遠: "♾️",
  一起: "🤝",
  等待: "⏳",
  相信: "🙏",
  明白: "💡",
  微笑: "😊",
  回憶: "💭",
  心裡: "💗",
  一生: "♾️",
  心中: "💗",
  你我: "💞",
  今天: "📅",
  昨天: "💭",
  勇敢: "💪",
  生活: "🌱",
  擁抱: "🤗",
  眼淚: "😢",
  未來: "🌅",
  期待: "🌈",
  流浪: "🍃",
  明天: "🌅",
  過去: "💭",
  眼睛: "👀",
  為何: "❓",
  為什麼: "❓",
  離開: "🚶",
  "520": "💕",
  "1314": "♾️",
  いい: "👍",
  いつも: "🔁",
  また: "🔁",
  今日: "📅",
  きっと: "✨",
  明日: "🌅",
  忘れ: "🙈",
  未来: "🔮",
  いつ: "❓",
  生き: "🌱",
  いつか: "🌅",
  二人: "👫",
  想い: "💭",
  ずっと: "♾️",
  僕ら: "👥",
  言葉: "💬",
  ここ: "📍",
  誰か: "👤",
  日々: "📅",
  自分: "👤",
  一人: "🧍",
  好き: "🫶",
  大好き: "💗",
  すき: "🫶",
  だいすき: "💗",
  suki: "🫶",
  daisuki: "💗",
  思い出: "📸",
  そば: "📍",
  どこ: "❓",
  時間: "⏳",
  もっと: "🔝",
  見え: "👀",
  気持ち: "💓",
  伝え: "💬",
  全て: "🌐",
  思い: "💭",
  आँखों: "👀",
  रात: "🌙",
  दिन: "☀️",
  दुनिया: "🌍",
  याद: "💭",
  हाथ: "🤝",
  दूर: "🛤️",
  साथ: "🫂",
  चाँद: "🌙",
  मन: "💭",
  raat: "🌙",
  din: "☀️",
  पास: "🫂",
  yaad: "💭",
  संग: "🤝",
  जीने: "🌱",
  जहाँ: "🌍",
  곁에: "🫂",
  사랑을: "💕",
  그대: "💕",
  함께: "🤝",
  시간이: "⏳",
  그댈: "💕",
  혼자: "😔",
  손을: "🤝",
  사랑은: "💕",
  맘을: "💗",
  마음을: "💗",
  사랑이: "💕",
  눈물이: "😢",
  爱情: "💘",
  永远: "♾️",
  拥抱: "🤗",
  月亮: "🌙",
  喜欢: "🫶",
};

const SEMANTIC_ROMAN_INDEX = buildRomanIndex(SEMANTIC_EMOJI);

export const PHRASE_EMOJI: Record<string, string> = {
  "in love with": "🥰",
  "fall in love": "💘",
  "falling in love": "💘",
  "first kiss": "💋",
  "true love": "💞",
  "my heart beats": "💓",
  "heart beats": "💓",
  "soul mate": "💞",
  "hold my hand": "🤝",
  "my everything": "💖",
  "broken heart": "💔",
  "my heart broke": "💔",
  "torn apart": "💔",
  "love is gone": "🥀",
  "no more us": "🥀",
  "last goodbye": "👋",
  "say goodbye": "👋",
  "i miss you": "😔",
  "miss you": "😔",
  "without you": "🥺",
  "better days": "🌅",
  "light at the end": "🌟",
  "fresh start": "🌱",
  "new beginning": "🌱",
  "never give up": "💪",
  "wish upon a star": "🌠",
  "brighter days": "☀️",
  "after the rain": "🌈",
  "all alone": "😔",
  "on my own": "🚶",
  "all by myself": "🚶",
  "by myself": "🚶",
  "empty room": "🏚️",
  "empty house": "🏚️",
  "out in the cold": "🥶",
  "talk to myself": "🗣️",
  "shadows on the wall": "🌑",
  "no one there": "🫥",
  "raise a glass": "🥂",
  "cheers to": "🥂",
  "let's dance": "💃",
  "dance all night": "🎉",
  "happy birthday": "🎂",
  "best day ever": "🎉",
  "pop the champagne": "🍾",
  "we made it": "🏆",
  "good times": "🎉",
  "hands up": "🙌",
  "back in the day": "📼",
  "old times": "🕰️",
  "remember when": "💭",
  "childhood days": "🧸",
  "yellow heart": "💛",
  "blue heart": "💙",
  "green heart": "💚",
  "purple heart": "💜",
  "pink heart": "💗",
  "black heart": "🖤",
  "white heart": "🤍",
  "red heart": "❤️",
  "orange heart": "🧡",
  "brown heart": "🤎",
  "stand tall": "💪",
  "stay strong": "💪",
  "can't break me": "🛡️",
  "never back down": "🦁",
  "rise up": "🦅",
  "face the storm": "⛈️",
  "fight for it": "🥊",
  "warrior heart": "⚔️",
  "power within": "⚡",
  "ocean waves": "🌊",
  "calm sea": "🏖️",
  "golden sunset": "🌇",
  "morning light": "🌅",
  "starry night": "🌌",
  "full moon": "🌕",
  "cherry blossom": "🌸",
  "autumn leaves": "🍂",
  "spring flowers": "🌷",
  "gentle rain": "🌦️",
  "deep forest": "🌲",
  "wild flowers": "🌼",
  "set me free": "🕊️",
  "spread my wings": "🦅",
  "open road": "🛣️",
  "no chains": "🔓",
  "break free": "🔓",
  "wild and free": "🐎",
  "on the road": "🚗",
  "far away": "✈️",
  "wide open sky": "🌤️",
  "inner peace": "🧘",
  "at peace": "🕊️",
  "peace of mind": "🕊️",
  "quiet night": "🌃",
  "breathe in": "🌬️",
  "slow down": "🍃",
  "let it go": "🍃",
  "soft rain": "🌧️",
  "calm down": "🌿",
  "heart on fire": "❤️‍🔥",
  "i love you": "💕",
  "love me": "🥺",
  "every time": "🔁",
  "looking for": "🔍",
  "to find": "🔍",
  "all night": "🎉",
  "tired of": "😩",
  "the world": "🌍",
  "the light": "🌟",
  "the pain": "😣",
  "my soul": "💫",
  "come on": "🙌",
  "my love": "💖",
  "your light": "✨",
  "after rain": "🌈",
  "been waiting": "⏳",
  "i've been waiting": "⏳",
  "in love": "🥰",
  "run away": "💨",
  "close my eyes": "😌",
  "music in my soul": "🎶",
  "feel your love": "💞",
  "sunshine after rain": "🌈",
  "the sunshine after rain": "🌈",
  "dream with me": "💫",
  "my baby": "🥰",
  "looking back": "💭",
  "music in my life": "🎵",
  "shine your light": "✨",
  "fade away": "🍂",
  "see the light": "🌟",
  "oh baby": "🥰",
  "take me home": "🏡",
  "the darkness": "🌑",
  "love it": "😍",
  "in my heart": "💖",
  "i lost": "💔",
  "go away": "😢",
  "the silence": "🤫",
  "last night": "💭",
  "hurt you": "💔",
  "hurt me": "💔",
  "time for liberation": "✊",
  "calling me": "📞",
  "can't sleep": "😔",
  "so lost": "😔",
  "drove away": "💔",
  "time to die": "⚰️",
  "a time to plant": "🌱",
  "a time to reap": "🌾",
  "a time to kill": "🔪",
  "a time to heal": "🩹",
  "time to weep": "😭",
  "a time to mourn": "🕯️",
  "a time for hate": "😠",
  "a time for peace": "🕊️",
  "away from me": "🥺",
  "long time": "⏳",
  "a long time": "⏳",
  "running out": "⏳",
  "love for you": "💕",
  "baby girl": "🥰",
  "write a song": "🎶",
  "love you so": "💕",
  "tonight tonight": "🌃",
  "a shame": "😞",
  "love with you": "🥰",
  "you hurt": "💔",
  "proud of": "🥹",
  "time for peace": "🕊️",
  "not alone": "🫂",
  "close your eyes": "😌",
  "fell in love": "💘",
  "scared of": "😨",
  "you're gone": "😢",
  "time to heal": "🩹",
  "follow your star": "🌟",
  愛你: "💗",
  我心: "💗",
  愛是: "💗",
  的雲: "☁️",
  的月: "🌙",
  我的心: "💗",
  的思念: "💭",
  的心: "💗",
  你的天空: "🌤️",
  我的天空: "🌤️",
  的淚: "😢",
  任寂寞: "🥺",
  世界的另一邊: "🌍",
  在世界的另一邊: "🌍",
  濕的淚: "😢",
  掛滿濕的淚: "😭",
  灰的臉: "😔",
  的歌: "🎵",
  層層的思念: "💭",
  飄流在世界: "🍃",
  寂寞侵犯: "🥺",
  任寂寞侵犯: "🥺",
  一遍一遍: "🔁",
  長長的思念: "💭",
  劃著長長的思念: "💭",
  冷的月: "🌙",
  放逐在世界: "🚶",
  寂寞佔據: "🥺",
  任寂寞佔據: "🥺",
  一夜一夜: "🌙",
  深深的思念: "💭",
  藏著深深的思念: "💭",
  等待在世界: "⏳",
  寂寞嬉笑: "🥺",
  任寂寞嬉笑: "🥺",
  一年一年: "⏳",
  你的臉: "😊",
  風中: "💨",
  的風: "💨",
  我想你: "😔",
  但願: "🌈",
  孤單的: "🥺",
  記起: "💭",
  的秘密: "🤫",
  的路: "🛣️",
  的夢: "💭",
  心裡面: "💗",
  的夜: "🌙",
  的愛: "💗",
  幸福的: "😊",
  快樂的: "😊",
  我願: "🌠",
  的雨: "🌧️",
  我笑: "😊",
  的日子: "📅",
  你的心: "💗",
  我心裡面: "💗",
  的痛: "😣",
  原諒我: "🙏",
  你心: "💗",
  你的夢: "💭",
  如風: "💨",
  昨天的: "💭",
  手を: "🤝",
  探し: "🔍",
  抱き: "🤗",
  今日も: "📅",
  強く: "💪",
  笑って: "😊",
  信じ: "🙏",
  生きて: "🌱",
  愛し: "💗",
  泣い: "😢",
  何も: "🚫",
  目を: "👀",
  心の: "💗",
  見て: "👀",
  僕らは: "👥",
  今も: "⏳",
  そばに: "📍",
  夢を: "💭",
  風に: "🍃",
  知って: "🧠",
  の心: "💗",
  溢れ: "💧",
  泣いて: "😢",
  待って: "⏳",
  見つめ: "👀",
  を探し: "🔍",
  あの日: "📅",
  止ま: "🛑",
  忘れない: "📌",
  心に: "💗",
  を探: "🔍",
  いつまでも: "♾️",
  気づ: "💡",
  空に: "🌌",
  歩い: "🚶",
  知らない: "🤷",
  ここに: "📍",
  前に: "⏩",
  大人に: "🧑",
  消えて: "💨",
  胸に: "💗",
  恋を: "💘",
  今は: "⏳",
  の声: "🔊",
  優しさ: "🥰",
  優しく: "🥰",
  忘れて: "🙈",
  抱きしめ: "🤗",
  一緒に: "👫",
  手に: "✋",
  "तू ही": "💕",
  "मेरे दिल": "💖",
  "दिल में": "❤️",
  "आँखों में": "👀",
  "दिल को": "❤️",
  "दिल का": "❤️",
  "दिल की": "❤️",
  "tu hi": "💕",
  "ये दिल": "💓",
  "ये मन": "💭",
  "tere bina": "💔",
  "aankhon mein": "👀",
  "तुम ही": "💕",
  "दिल के": "❤️",
  "दिल से": "💖",
  "दिल मेरा": "💓",
  "मैं तेरा": "💕",
  "mere dil": "💖",
  "होंठों पे": "💋",
  "dil ki": "❤️",
  "मेरा दिल": "💓",
  "तेरे बिन": "💔",
  "dil se": "💖",
  "तेरे बिना": "💔",
  "mera dil": "💓",
  "राहों में": "🛤️",
  "dil mera": "💓",
  "प्रेम का": "💕",
  "dil mein": "❤️",
  "love you": "❤️",
  "ये चाहत": "💘",
  "दिल ने": "💓",
  "तारों की": "✨",
  "रात भी": "🌙",
  "आजा रे": "🥺",
  "प्यार में": "💕",
  "चाहत का": "💘",
  "रोम रोम": "🔥",
  "प्यार की": "💕",
  "तेरी आँखों": "👀",
  "की छाँव": "🌿",
  "dil ka": "❤️",
  "मेरे दिल का": "💖",
  "का दीया": "🪔",
  "जुदाई का": "💔",
  "मेरे पिया": "💕",
  "अब आजा": "🥺",
  "रे मेरे पिया": "💕",
  "आजा रे मेरे पिया": "💕",
  "tere bin": "💔",
  "पिया अब आजा": "🥺",
  "मेरे पिया अब आजा": "🥺",
  "पिया अब आजा रे": "🥺",
  "याद में": "💭",
  "meri zindagi": "🌟",
  "हो मेरे पिया": "💕",
  "क्या पता": "🤷",
  "meri jaan": "💖",
  "ये चाहत का": "💘",
  "सिलसिला ये चाहत का": "💘",
  "ना मैंने बुझने दिया": "🔥",
  "फ़ासला था": "💔",
  "दूरी थी": "💔",
  "फ़ासला था दूरी थी": "💔",
  "जल रहे": "🔥",
  "जल रहे थे": "🔥",
  "जल रहे थे हम": "🔥",
  "मिल गया": "🤝",
  "dil ko": "❤️",
  "मिल के": "🤝",
  "मेरे संग": "🫂",
  "जाने क्यूँ": "🤔",
  "ओ पिया": "💕",
  "ये दीया": "🪔",
  "ओ पिया ये दीया": "🪔",
  "जल रहा": "🔥",
  "내 곁에": "🫂",
  "내 맘": "💗",
  "너의 곁에": "🫂",
  "이 밤": "🌙",
  "내 마음": "💗",
  "너를 위해": "💕",
  "내 맘을": "💗",
  "잠 못": "🌙",
  "내 품에": "🫂",
  "너를 찾고": "💭",
  "내가 미워질만큼": "😔",
  "이런 내가 미워질만큼": "😔",
  "사랑했던 기억이": "💔",
  "사랑이란 변명에": "💔",
  "이러면 안되지만": "😔",
  "너를 찾고 있지만": "💭",
  "추억들이 너를 찾고 있지만": "💭",
  "더 이상 사랑이란 변명에": "💔",
  "울고 있는": "😢",
  "아무리 기다려도": "😔",
  "상처만 주는": "💔",
  "상처만 주는 나를": "💔",
  "떠나가란 말야": "💔",
  "기다리니 떠나가란 말야": "💔",
  "떠나야만 한다고": "💔",
  "너를 위해 떠나야만 한다고": "💔",
  "보고 싶다": "🥺",
  "내 사랑": "💕",
  "미칠듯 사랑했던": "💔",
  "미칠듯 사랑했던 기억이": "💔",
  "난 못가": "😔",
  "기다려도 난 못가": "😔",
  "아무리 기다려도 난 못가": "😔",
  "바보처럼 울고 있는": "😭",
  "울고 있는 너의 곁에": "🫂",
  "울고 싶다": "😭",
  "네게 무릎꿇고": "🙏",
  "믿고 싶다": "🙏",
  "믿고 싶다 옳은 길이라고": "🙏",
  "잊고 싶다": "💔",
  "보고 싶다 보고 싶다": "🥺",
  "죽을만큼 보고 싶다": "🥺",
  "울고 싶다 네게 무릎꿇고": "😭",
  "죽을만큼 잊고 싶다": "💔",
  "너 없는": "😔",
  "좋은 걸": "😊",
  "기분 좋은": "😊",
  "기분 up": "🎉",
  "are you happy": "😊",
  "더 좋은": "✨",
  "shine on me": "✨",
  "생각이 나": "💭",
  "학교 가는 길에": "🎒",
  爱你: "💗",
};

const PHRASE_ROMAN_INDEX = buildRomanIndex(PHRASE_EMOJI);

const isCjkCodePoint = (codePoint: number): boolean =>
  (codePoint >= 0x1100 && codePoint <= 0x11ff) ||
  (codePoint >= 0x3130 && codePoint <= 0x318f) ||
  (codePoint >= 0xac00 && codePoint <= 0xd7af) ||
  (codePoint >= 0x3040 && codePoint <= 0x30ff) ||
  (codePoint >= 0x3400 && codePoint <= 0x4dbf) ||
  (codePoint >= 0x4e00 && codePoint <= 0x9fff) ||
  (codePoint >= 0xf900 && codePoint <= 0xfaff) ||
  (codePoint >= 0xff66 && codePoint <= 0xff9d) ||
  (codePoint >= 0xffa0 && codePoint <= 0xffdc) ||
  (codePoint >= 0x20000 && codePoint <= 0x2fa1f);

const isCjkOnly = (text: string): boolean => {
  let hasCodePoint = false;
  for (const ch of text) {
    const codePoint = ch.codePointAt(0);
    if (codePoint === undefined || !isCjkCodePoint(codePoint)) return false;
    hasCodePoint = true;
  }
  return hasCodePoint;
};

const containsCjk = (text: string): boolean => {
  for (const ch of text) {
    const codePoint = ch.codePointAt(0);
    if (codePoint !== undefined && isCjkCodePoint(codePoint)) return true;
  }
  return false;
};

const runeLength = (text: string): number => [...text].length;

type CjkSubstringCandidate = {
  match: string;
  key: string;
  emoji: string;
  length: number;
};

const buildCjkSubstringSingles = (): CjkSubstringCandidate[] => {
  const seen = new Set<string>();
  const list: (CjkSubstringCandidate & { order: number })[] = [];
  const add = (match: string, key: string, emoji: string): void => {
    const length = runeLength(match);
    if (length < 2 || seen.has(match)) return;
    seen.add(match);
    list.push({ match, key, emoji, length, order: list.length });
  };

  for (const [key, emoji] of Object.entries(PHRASE_EMOJI)) {
    add(key.replace(/ /g, ""), key, emoji);
  }
  for (const [key, emoji] of Object.entries(SEMANTIC_EMOJI)) {
    if (isCjkOnly(key)) {
      add(key, key, emoji);
    }
  }

  return list
    .sort((a, b) => b.length - a.length || a.order - b.order)
    .map(({ match, key, emoji, length }) => ({ match, key, emoji, length }));
};

const CJK_SUBSTRING_SINGLES = buildCjkSubstringSingles();

const findCjkSingleSubstring = (norm: string): { emoji: string; key: string } | null => {
  if (!containsCjk(norm)) return null;

  let best: { candidate: CjkSubstringCandidate; index: number } | null = null;
  for (const candidate of CJK_SUBSTRING_SINGLES) {
    if (best && candidate.length < best.candidate.length) break;
    const index = norm.indexOf(candidate.match);
    if (index < 0) continue;
    if (
      !best ||
      candidate.length > best.candidate.length ||
      (candidate.length === best.candidate.length && index < best.index)
    ) {
      best = { candidate, index };
    }
  }

  return best ? { emoji: best.candidate.emoji, key: best.candidate.key } : null;
};

const THRESHOLDS: Record<EmojiDensity, number> = { low: 0.25, medium: 0.5, high: 1.0 };

/** Lowercase, trim, and drop non-letter/mark/digit edges while keeping internal apostrophes. */
export const normalizeWord = (word: string): string =>
  word
    .trim()
    .normalize("NFC")
    .toLowerCase()
    .replace(/^[^\p{L}\p{M}\p{N}\u200C\u200D]+|[^\p{L}\p{M}\p{N}\u200C\u200D]+$/gu, "");

const lookupSemanticEmoji = (word: string): { emoji: string; key: string } | null => {
  const normalized = normalizeWord(word);
  if (!normalized) return null;

  const hit = (candidate: string): { emoji: string; key: string } | null => {
    const emoji = SEMANTIC_EMOJI[candidate];
    return emoji ? { emoji, key: candidate } : null;
  };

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

  const roman = romanVariantKey(normalized);
  if (roman) {
    const emoji = SEMANTIC_ROMAN_INDEX.get(roman);
    if (emoji) return { emoji, key: roman };
  }

  return null;
};

/** Strip common English inflections and return the first map hit. */
export const semanticEmojiForWord = (word: string): string | null =>
  lookupSemanticEmoji(word)?.emoji ?? null;

/** FNV-1a 32-bit over UTF-8 bytes, matching the backend's density draw. */
const fnv1a = (input: string): number => {
  let hash = 2166136261;
  for (const byte of new TextEncoder().encode(input)) {
    hash ^= byte;
    hash = Math.imul(hash, 16777619);
  }
  return hash >>> 0;
};

const passesOccurrenceGate = (
  lineIndex: number,
  matchedKey: string,
  occurrence: number,
  emoji: string,
  density: EmojiDensity,
): boolean => {
  const hash = fnv1a(`${lineIndex}:${matchedKey}:${occurrence}:${emoji}`);
  return hash / 4294967296 < THRESHOLDS[density];
};

/** Legacy single-word API: occurrence is the caller's wordIndex. */
export const emojiForWord = (
  word: string,
  lineIndex: number,
  wordIndex: number,
  density: EmojiDensity,
): string | null => {
  const match = lookupSemanticEmoji(word);
  if (!match) return null;
  return passesOccurrenceGate(lineIndex, match.key, wordIndex, match.emoji, density)
    ? match.emoji
    : null;
};

const NEGATORS = new Set(["no", "not", "never", "without", "hardly", "barely", "ain't"]);

const isNegator = (token: string): boolean => NEGATORS.has(token) || token.endsWith("n't");

export type Mood = "joy" | "sad" | "love" | "lonely" | "hope" | "anger" | "peace" | "nostalgia" | "energy";

/** Whole-line feeling lexicon: each word contributes a weighted mood. */
export const MOOD_LEXICON: Record<string, { mood: Mood; weight: number }> = {
  gone: { mood: "sad", weight: 1 },
  found: { mood: "hope", weight: 1 },
  wild: { mood: "energy", weight: 1 },
  fade: { mood: "sad", weight: 1 },
  fading: { mood: "sad", weight: 1 },
  missing: { mood: "sad", weight: 2 },
  chasing: { mood: "energy", weight: 1 },
  scared: { mood: "sad", weight: 1 },
  empty: { mood: "sad", weight: 2 },
  golden: { mood: "joy", weight: 1 },
  memory: { mood: "nostalgia", weight: 2 },
  yesterday: { mood: "nostalgia", weight: 1 },
  darkness: { mood: "sad", weight: 1 },
  silence: { mood: "peace", weight: 1 },
  shame: { mood: "sad", weight: 1 },
  cursed: { mood: "sad", weight: 1 },
  tomorrow: { mood: "hope", weight: 1 },
  proud: { mood: "joy", weight: 1 },
  hurt: { mood: "sad", weight: 2 },
  bleeding: { mood: "sad", weight: 2 },
  shadow: { mood: "sad", weight: 1 },
  disappear: { mood: "sad", weight: 1 },
  hiding: { mood: "lonely", weight: 1 },
  screaming: { mood: "sad", weight: 1 },
  angry: { mood: "anger", weight: 2 },
  hopeless: { mood: "sad", weight: 2 },
  trapped: { mood: "sad", weight: 2 },
  healing: { mood: "hope", weight: 1 },
  drowning: { mood: "sad", weight: 2 },
  calm: { mood: "peace", weight: 1 },
  faded: { mood: "sad", weight: 1 },
  silent: { mood: "peace", weight: 1 },
  sinking: { mood: "sad", weight: 1 },
  bitter: { mood: "anger", weight: 1 },
  nervous: { mood: "sad", weight: 1 },
  hollow: { mood: "sad", weight: 2 },
  jealous: { mood: "anger", weight: 1 },
  helpless: { mood: "sad", weight: 2 },
  guilt: { mood: "sad", weight: 2 },
  gray: { mood: "sad", weight: 1 },
  longing: { mood: "lonely", weight: 1 },
  aching: { mood: "sad", weight: 2 },
  rage: { mood: "anger", weight: 2 },
  seeking: { mood: "hope", weight: 1 },
  worried: { mood: "sad", weight: 1 },
  心: { mood: "love", weight: 2 },
  幸福: { mood: "joy", weight: 2 },
  天空: { mood: "peace", weight: 1 },
  思念: { mood: "lonely", weight: 2 },
  笑: { mood: "joy", weight: 2 },
  想念: { mood: "lonely", weight: 2 },
  雨: { mood: "sad", weight: 1 },
  爱: { mood: "love", weight: 2 },
  光: { mood: "hope", weight: 1 },
  希望: { mood: "hope", weight: 2 },
  月亮: { mood: "nostalgia", weight: 1 },
  泪: { mood: "sad", weight: 2 },
  眼泪: { mood: "sad", weight: 2 },
  孤独: { mood: "lonely", weight: 2 },
  星: { mood: "hope", weight: 1 },
  黑暗: { mood: "sad", weight: 1 },
  温暖: { mood: "joy", weight: 1 },
  恐惧: { mood: "sad", weight: 2 },
  悲伤: { mood: "sad", weight: 2 },
  安静: { mood: "peace", weight: 1 },
  愛: { mood: "love", weight: 2 },
  夢: { mood: "hope", weight: 1 },
  涙: { mood: "sad", weight: 2 },
  恋: { mood: "love", weight: 2 },
  幸せ: { mood: "joy", weight: 2 },
  笑顔: { mood: "joy", weight: 1 },
  悲しみ: { mood: "sad", weight: 2 },
  闇: { mood: "sad", weight: 1 },
  桜: { mood: "nostalgia", weight: 1 },
  怒り: { mood: "anger", weight: 2 },
  恐怖: { mood: "sad", weight: 1 },
  静けさ: { mood: "peace", weight: 2 },
  自慢: { mood: "joy", weight: 1 },
  yume: { mood: "hope", weight: 1 },
  sora: { mood: "peace", weight: 1 },
  egao: { mood: "joy", weight: 1 },
  namida: { mood: "sad", weight: 2 },
  hikari: { mood: "hope", weight: 1 },
  shiawase: { mood: "joy", weight: 2 },
  ame: { mood: "sad", weight: 1 },
  hoshi: { mood: "hope", weight: 1 },
  kanashimi: { mood: "sad", weight: 2 },
  sabishisa: { mood: "lonely", weight: 2 },
  kibou: { mood: "hope", weight: 2 },
  kokoro: { mood: "love", weight: 1 },
  दिल: { mood: "love", weight: 2 },
  dil: { mood: "love", weight: 2 },
  प्यार: { mood: "love", weight: 2 },
  दर्द: { mood: "sad", weight: 2 },
  pyaar: { mood: "love", weight: 2 },
  ishq: { mood: "love", weight: 2 },
  मोहब्बत: { mood: "love", weight: 2 },
  dard: { mood: "sad", weight: 2 },
  आँसू: { mood: "sad", weight: 2 },
  चाहत: { mood: "love", weight: 2 },
  mohabbat: { mood: "love", weight: 2 },
  ग़म: { mood: "sad", weight: 2 },
  जुदाई: { mood: "sad", weight: 2 },
  यादें: { mood: "nostalgia", weight: 2 },
  डर: { mood: "sad", weight: 1 },
  gham: { mood: "sad", weight: 2 },
  khushi: { mood: "joy", weight: 2 },
  इश्क़: { mood: "love", weight: 2 },
  aansu: { mood: "sad", weight: 2 },
  yaadein: { mood: "nostalgia", weight: 2 },
  ख़ुशी: { mood: "joy", weight: 2 },
  akela: { mood: "lonely", weight: 2 },
  chahat: { mood: "love", weight: 2 },
  तन्हाई: { mood: "lonely", weight: 2 },
  sukoon: { mood: "peace", weight: 2 },
  आस: { mood: "hope", weight: 2 },
  अकेला: { mood: "lonely", weight: 2 },
  मिलन: { mood: "love", weight: 2 },
  बेचैनी: { mood: "sad", weight: 1 },
  judai: { mood: "sad", weight: 2 },
  gam: { mood: "sad", weight: 2 },
  tanhai: { mood: "lonely", weight: 2 },
  सुकून: { mood: "peace", weight: 2 },
  tadap: { mood: "sad", weight: 2 },
  사랑: { mood: "love", weight: 2 },
  눈물: { mood: "sad", weight: 2 },
  꿈: { mood: "hope", weight: 1 },
  아픔: { mood: "sad", weight: 2 },
  sarang: { mood: "love", weight: 2 },
  이별: { mood: "sad", weight: 2 },
  슬픔: { mood: "sad", weight: 2 },
  행복: { mood: "joy", weight: 2 },
  기쁨: { mood: "joy", weight: 2 },
  그리움: { mood: "nostalgia", weight: 2 },
  외로움: { mood: "lonely", weight: 2 },
  설렘: { mood: "love", weight: 1 },
  nunmul: { mood: "sad", weight: 2 },
  떨림: { mood: "love", weight: 1 },
  분노: { mood: "anger", weight: 2 },
  평화: { mood: "peace", weight: 2 },
};

const MOOD_ROMAN_INDEX = buildRomanIndex(MOOD_LEXICON);

type MoodKeyCandidate = {
  key: string;
  mood: Mood;
  weight: number;
  length: number;
  order: number;
};

const MOOD_SUBSTRING_KEYS: MoodKeyCandidate[] = Object.entries(MOOD_LEXICON)
  .filter(([key]) => isCjkOnly(key))
  .map(([key, entry], order) => ({
    key,
    mood: entry.mood,
    weight: entry.weight,
    length: runeLength(key),
    order,
  }))
  .sort((a, b) => b.length - a.length || a.order - b.order);

const findMoodSubstring = (norm: string): { mood: Mood; weight: number; key: string } | null => {
  let best: { candidate: MoodKeyCandidate; index: number } | null = null;
  for (const candidate of MOOD_SUBSTRING_KEYS) {
    if (best && candidate.length < best.candidate.length) break;
    const index = norm.indexOf(candidate.key);
    if (index < 0) continue;
    if (
      !best ||
      candidate.length > best.candidate.length ||
      (candidate.length === best.candidate.length && index < best.index)
    ) {
      best = { candidate, index };
    }
  }

  return best
    ? { mood: best.candidate.mood, weight: best.candidate.weight, key: best.candidate.key }
    : null;
};

const MOOD_EMOJI: Record<Mood, string> = {
  joy: "😊",
  sad: "😢",
  love: "❤️",
  lonely: "🥺",
  hope: "🌈",
  anger: "😠",
  peace: "🕊️",
  nostalgia: "💭",
  energy: "⚡",
};

const NEGATED_MOOD: Partial<Record<Mood, Mood>> = {
  joy: "sad",
  hope: "lonely",
  love: "sad",
  sad: "peace",
  lonely: "peace",
};

/** Lexicon candidates for a normalized token, in the shared stemming order. */
const moodCandidates = (norm: string): string[] => {
  const candidates = [norm];

  if (norm.endsWith("ies") && norm.length > 3) {
    candidates.push(`${norm.slice(0, -3)}y`);
  }

  if (norm.endsWith("s") && norm.length > 1) {
    candidates.push(norm.slice(0, -1));
  }

  if (norm.endsWith("ing") && norm.length > 3) {
    const stem = norm.slice(0, -3);
    candidates.push(stem, `${stem}e`);
  }

  if (norm.endsWith("ed") && norm.length > 2) {
    const stem = norm.slice(0, -2);
    candidates.push(stem, `${stem}e`);
    if (/([bcdfghjklmnpqrstvwxyz])\1$/.test(stem)) candidates.push(stem.slice(0, -1));
  }

  return candidates;
};

const moodForToken = (norm: string): { mood: Mood; weight: number; key: string } | null => {
  for (const candidate of moodCandidates(norm)) {
    const hit = MOOD_LEXICON[candidate];
    if (hit) return { mood: hit.mood, weight: hit.weight, key: candidate };
  }
  const roman = romanVariantKey(norm);
  if (roman) {
    const hit = MOOD_ROMAN_INDEX.get(roman);
    if (hit) return { mood: hit.mood, weight: hit.weight, key: roman };
  }
  if (containsCjk(norm)) {
    const substring = findMoodSubstring(norm);
    if (substring) return substring;
  }
  return null;
};

export const resolveLineEmojis = (
  words: string[],
  lineIndex: number,
  density: EmojiDensity,
  enabled: boolean,
): (string | null)[] => {
  const result: (string | null)[] = new Array(words.length).fill(null);
  if (!enabled) return result;

  const compressed: { norm: string; originalIndex: number }[] = [];
  words.forEach((word, originalIndex) => {
    const norm = normalizeWord(word);
    if (norm) compressed.push({ norm, originalIndex });
  });

  const occurrences = new Map<string, number>();
  const nextOccurrence = (key: string): number => {
    const count = occurrences.get(key) ?? 0;
    occurrences.set(key, count + 1);
    return count;
  };

  let i = 0;
  while (i < compressed.length) {
    let matchedLen = 0;
    let matchedEmoji: string | null = null;
    let matchedKey: string | null = null;
    for (let len = 4; len >= 2; len -= 1) {
      if (i + len > compressed.length) continue;
      const parts = compressed.slice(i, i + len).map((entry) => entry.norm);
      // CJK phrase keys are stored spaceless (BE substring matching); try both forms.
      const spacedKey = parts.join(" ");
      const spacelessKey = parts.join("");
      const spacedEmoji = PHRASE_EMOJI[spacedKey];
      if (spacedEmoji) {
        matchedLen = len;
        matchedEmoji = spacedEmoji;
        matchedKey = spacedKey;
        break;
      }
      const spacelessEmoji = PHRASE_EMOJI[spacelessKey];
      if (spacelessEmoji) {
        matchedLen = len;
        matchedEmoji = spacelessEmoji;
        matchedKey = spacelessKey;
        break;
      }
    }

    if (!matchedEmoji) {
      for (let len = 4; len >= 2; len -= 1) {
        if (i + len > compressed.length) continue;
        const parts: string[] = [];
        for (let offset = 0; offset < len; offset += 1) {
          const roman = romanVariantKey(compressed[i + offset].norm);
          if (!roman) break;
          parts.push(roman);
        }
        if (parts.length !== len) continue;
        const romanKey = parts.join(" ");
        const phraseEmoji = PHRASE_ROMAN_INDEX.get(romanKey);
        if (phraseEmoji) {
          matchedLen = len;
          matchedEmoji = phraseEmoji;
          matchedKey = romanKey;
          break;
        }
      }
    }

    if (matchedEmoji && matchedLen > 0 && matchedKey !== null) {
      const anchorIndex = i + matchedLen - 1;
      const anchor = compressed[anchorIndex];
      const occurrence = nextOccurrence(matchedKey);
      const suppressedByNegation =
        !isNegator(compressed[i].norm) && i > 0 && isNegator(compressed[i - 1].norm);
      if (
        !suppressedByNegation &&
        passesOccurrenceGate(lineIndex, matchedKey, occurrence, matchedEmoji, density)
      ) {
        result[anchor.originalIndex] = matchedEmoji;
      }
      i += matchedLen;
      continue;
    }

    const entry = compressed[i];
    const semantic = lookupSemanticEmoji(entry.norm);
    let single = semantic?.emoji ?? PHRASE_EMOJI[entry.norm] ?? null;
    let singleKey = semantic?.key ?? (single ? entry.norm : null);
    if (!single) {
      const substring = findCjkSingleSubstring(entry.norm);
      if (substring) {
        single = substring.emoji;
        singleKey = substring.key;
      }
    }
    if (single && singleKey !== null) {
      const occurrence = nextOccurrence(singleKey);
      if (passesOccurrenceGate(lineIndex, singleKey, occurrence, single, density)) {
        result[entry.originalIndex] = single;
      }
    }
    i += 1;
  }

  const allNull = result.reduce<boolean>((acc, emoji) => acc && emoji === null, true);

  if (allNull) {
    const scores = new Map<Mood, number>();
    const contributions = new Map<
      Mood,
      { compressedIndex: number; originalIndex: number; weight: number; norm: string; hitKey: string }[]
    >();

    compressed.forEach((entry, compressedIndex) => {
      const hit = moodForToken(entry.norm);
      if (!hit) return;

      const negated = compressedIndex > 0 && isNegator(compressed[compressedIndex - 1].norm);
      let mood = hit.mood;
      if (negated) {
        const flipped = NEGATED_MOOD[mood];
        if (!flipped) return;
        mood = flipped;
      }

      scores.set(mood, (scores.get(mood) ?? 0) + hit.weight);
      const list = contributions.get(mood) ?? [];
      list.push({
        compressedIndex,
        originalIndex: entry.originalIndex,
        weight: hit.weight,
        norm: entry.norm,
        hitKey: hit.key,
      });
      contributions.set(mood, list);
    });

    let winner: Mood | null = null;
    let winnerScore = 0;
    let runnerUp = 0;
    for (const [mood, score] of scores) {
      if (score > winnerScore) {
        runnerUp = winnerScore;
        winner = mood;
        winnerScore = score;
      } else if (score > runnerUp) {
        runnerUp = score;
      }
    }

    if (winner && winnerScore >= 2 && winnerScore - runnerUp >= 1) {
      const moodEmoji = MOOD_EMOJI[winner];
      const list = contributions.get(winner) ?? [];
      const maxWeight = Math.max(...list.map((contribution) => contribution.weight));
      const anchor = list.find((contribution) => contribution.weight === maxWeight);
      if (
        anchor &&
        passesOccurrenceGate(lineIndex, anchor.hitKey, 0, moodEmoji, density)
      ) {
        result[anchor.originalIndex] = moodEmoji;
      }
    }
  }

  return result;
};
