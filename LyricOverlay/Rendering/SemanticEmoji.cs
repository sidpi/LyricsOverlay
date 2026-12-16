using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SkiaSharp;

namespace LyricOverlay.Rendering;

/// <summary>
/// Maps lyric words to subtle semantic emojis and deterministically gates their density.
/// Mirrors the frontend SemanticEmoji helper so preview and overlay match.
/// </summary>
internal static class SemanticEmoji
{
    private static readonly Dictionary<string, string> Map = new(StringComparer.Ordinal)
    {
        ["fire"] = "🔥",
        ["flame"] = "🔥",
        ["burn"] = "🔥",
        ["blaze"] = "🔥",
        ["hell"] = "🔥",
        ["love"] = "❤️",
        ["heart"] = "❤️",
        ["crush"] = "💘",
        ["kiss"] = "💋",
        ["hug"] = "🤗",
        ["broken"] = "💔",
        ["night"] = "🌙",
        ["moon"] = "🌙",
        ["star"] = "⭐",
        ["sparkle"] = "✨",
        ["shine"] = "✨",
        ["glow"] = "🌟",
        ["dawn"] = "🌅",
        ["sunrise"] = "🌅",
        ["sunset"] = "🌇",
        ["evening"] = "🌆",
        ["midnight"] = "🌌",
        ["sky"] = "🌤️",
        ["cloud"] = "☁️",
        ["rain"] = "🌧️",
        ["storm"] = "⛈️",
        ["thunder"] = "⛈️",
        ["lightning"] = "⚡",
        ["snow"] = "❄️",
        ["winter"] = "❄️",
        ["ice"] = "🧊",
        ["freeze"] = "🥶",
        ["cold"] = "🥶",
        ["hot"] = "🥵",
        ["summer"] = "☀️",
        ["sun"] = "☀️",
        ["sunny"] = "☀️",
        ["sunshine"] = "☀️",
        ["ocean"] = "🌊",
        ["sea"] = "🌊",
        ["wave"] = "🌊",
        ["beach"] = "🏖️",
        ["island"] = "🏝️",
        ["mountain"] = "⛰️",
        ["forest"] = "🌲",
        ["tree"] = "🌳",
        ["flower"] = "🌸",
        ["rose"] = "🌹",
        ["bloom"] = "🌸",
        ["spring"] = "🌷",
        ["leaf"] = "🍃",
        ["wind"] = "💨",
        ["dance"] = "💃",
        ["music"] = "🎵",
        ["song"] = "🎵",
        ["sing"] = "🎤",
        ["guitar"] = "🎸",
        ["piano"] = "🎹",
        ["drum"] = "🥁",
        ["party"] = "🎉",
        ["smile"] = "😊",
        ["happy"] = "😊",
        ["laugh"] = "😂",
        ["joy"] = "😂",
        ["cry"] = "😢",
        ["tears"] = "😢",
        ["sad"] = "😞",
        ["lonely"] = "🥺",
        ["dream"] = "💭",
        ["sleep"] = "😴",
        ["tired"] = "😴",
        ["eyes"] = "👀",
        ["look"] = "👀",
        ["see"] = "👀",
        ["free"] = "🕊️",
        ["fly"] = "🕊️",
        ["home"] = "🏠",
        ["house"] = "🏠",
        ["city"] = "🌆",
        ["road"] = "🛣️",
        ["travel"] = "✈️",
        ["journey"] = "🧳",
        ["car"] = "🚗",
        ["money"] = "💰",
        ["gold"] = "🪙",
        ["diamond"] = "💎",
        ["crown"] = "👑",
        ["king"] = "👑",
        ["queen"] = "👑",
        ["angel"] = "👼",
        ["devil"] = "😈",
        ["ghost"] = "👻",
        ["magic"] = "✨",
        ["battle"] = "⚔️",
        ["war"] = "⚔️",
        ["blood"] = "🩸",
        ["time"] = "⏰",
        ["clock"] = "⏰",
        ["forever"] = "♾️",
        ["always"] = "♾️",
        ["hope"] = "🌈",
        ["rainbow"] = "🌈",
        ["cat"] = "🐱",
        ["dog"] = "🐶",
        ["bird"] = "🐦",
        ["fish"] = "🐟",
        ["butterfly"] = "🦋",
        ["bee"] = "🐝",
        ["wolf"] = "🐺",
        ["lion"] = "🦁",
        ["tiger"] = "🐯",
        ["dragon"] = "🐉",
        ["apple"] = "🍎",
        ["cherry"] = "🍒",
        ["strawberry"] = "🍓",
        ["grape"] = "🍇",
        ["coffee"] = "☕",
        ["tea"] = "🍵",
        ["wine"] = "🍷",
        ["beer"] = "🍺",
        ["pizza"] = "🍕",
        ["cake"] = "🍰",
        ["candy"] = "🍬",
        ["sweet"] = "🍬",
        ["honey"] = "🍯",
        ["run"] = "🏃",
        ["walk"] = "🚶",
        ["swim"] = "🏊",
        ["win"] = "🏆",
        ["trophy"] = "🏆",
        ["goal"] = "🎯",
        ["book"] = "📖",
        ["read"] = "📚",
        ["write"] = "✍️",
        ["letter"] = "💌",
        ["dark"] = "🌑",
        ["black"] = "🖤",
        ["white"] = "🤍",
        ["blue"] = "💙",
        ["green"] = "💚",
        ["yellow"] = "💛",
        ["purple"] = "💜",
        ["pink"] = "💗",
        ["red"] = "❤️",
        ["beautiful"] = "✨",
        ["pretty"] = "🌸",
        ["young"] = "🌱",
        ["life"] = "🌱",
        ["death"] = "💀",
        ["dead"] = "💀",
        ["strong"] = "💪",
        ["power"] = "💪",
        ["water"] = "💧",
        ["drink"] = "🥤",
        ["baby"] = "👶",
        ["unstoppable"] = "🚀",
        ["soulmate"] = "💞",
        ["afraid"] = "😨",
        ["alone"] = "😔",
        ["light"] = "💡",
        ["lost"] = "🧭",
        ["waiting"] = "⏳",
        ["searching"] = "🔍",
        ["memories"] = "💭",
        ["stuck"] = "😖",
        ["pain"] = "😣",
        ["friends"] = "🤝",
        ["remember"] = "💭",
        ["mind"] = "🧠",
        ["find"] = "🔍",
        ["call"] = "📞",
        ["real"] = "💯",
        ["wrong"] = "❌",
        ["best"] = "🏆",
        ["care"] = "🫶",
        ["please"] = "🙏",
        ["god"] = "🙏",
        ["words"] = "💬",
        ["lose"] = "😞",
        ["crazy"] = "🤯",
        ["believe"] = "🙏",
        ["soul"] = "💫",
        ["together"] = "🤝",
        ["hate"] = "😠",
        // Hindi singles
        ["आँखों"] = "👀",
        ["रात"] = "🌙",
        ["दिन"] = "☀️",
        ["दुनिया"] = "🌍",
        ["याद"] = "💭",
        ["हाथ"] = "🤝",
        ["दूर"] = "🛤️",
        ["साथ"] = "🫂",
        ["चाँद"] = "🌙",
        ["मन"] = "💭",
        ["raat"] = "🌙",
        ["din"] = "☀️",
        ["पास"] = "🫂",
        ["yaad"] = "💭",
        ["संग"] = "🤝",
        ["जीने"] = "🌱",
        ["जहाँ"] = "🌍",
        // Korean singles
        ["곁에"] = "🫂",
        ["사랑을"] = "💕",
        ["그대"] = "💕",
        ["함께"] = "🤝",
        ["시간이"] = "⏳",
        ["그댈"] = "💕",
        ["혼자"] = "😔",
        ["손을"] = "🤝",
        ["사랑은"] = "💕",
        ["맘을"] = "💗",
        ["마음을"] = "💗",
        ["사랑이"] = "💕",
        ["눈물이"] = "😢",
    };

    private static readonly Dictionary<string, string> Phrases = new(StringComparer.Ordinal)
    {
        // Love & heartbreak (20)
        ["in love with"] = "🥰",
        ["fall in love"] = "💘",
        ["falling in love"] = "💘",
        ["first kiss"] = "💋",
        ["true love"] = "💞",
        ["my heart beats"] = "💓",
        ["heart beats"] = "💓",
        ["soul mate"] = "💞",
        ["hold my hand"] = "🤝",
        ["my everything"] = "💖",
        ["broken heart"] = "💔",
        ["my heart broke"] = "💔",
        ["torn apart"] = "💔",
        ["love is gone"] = "🥀",
        ["no more us"] = "🥀",
        ["last goodbye"] = "👋",
        ["say goodbye"] = "👋",
        ["i miss you"] = "😔",
        ["miss you"] = "😔",
        ["without you"] = "🥺",
        // Hope & resilience (8)
        ["better days"] = "🌅",
        ["light at the end"] = "🌟",
        ["fresh start"] = "🌱",
        ["new beginning"] = "🌱",
        ["never give up"] = "💪",
        ["wish upon a star"] = "🌠",
        ["brighter days"] = "☀️",
        ["after the rain"] = "🌈",
        // Loneliness (10)
        ["all alone"] = "😔",
        ["on my own"] = "🚶",
        ["all by myself"] = "🚶",
        ["by myself"] = "🚶",
        ["empty room"] = "🏚️",
        ["empty house"] = "🏚️",
        ["out in the cold"] = "🥶",
        ["talk to myself"] = "🗣️",
        ["shadows on the wall"] = "🌑",
        ["no one there"] = "🫥",
        // Celebration & party (10)
        ["raise a glass"] = "🥂",
        ["cheers to"] = "🥂",
        ["let's dance"] = "💃",
        ["dance all night"] = "🎉",
        ["happy birthday"] = "🎂",
        ["best day ever"] = "🎉",
        ["pop the champagne"] = "🍾",
        ["we made it"] = "🏆",
        ["good times"] = "🎉",
        ["hands up"] = "🙌",
        // Nostalgia & colored hearts (14)
        ["back in the day"] = "📼",
        ["old times"] = "🕰️",
        ["remember when"] = "💭",
        ["childhood days"] = "🧸",
        ["yellow heart"] = "💛",
        ["blue heart"] = "💙",
        ["green heart"] = "💚",
        ["purple heart"] = "💜",
        ["pink heart"] = "💗",
        ["black heart"] = "🖤",
        ["white heart"] = "🤍",
        ["red heart"] = "❤️",
        ["orange heart"] = "🧡",
        ["brown heart"] = "🤎",
        // Strength & defiance (9)
        ["stand tall"] = "💪",
        ["stay strong"] = "💪",
        ["can't break me"] = "🛡️",
        ["never back down"] = "🦁",
        ["rise up"] = "🦅",
        ["face the storm"] = "⛈️",
        ["fight for it"] = "🥊",
        ["warrior heart"] = "⚔️",
        ["power within"] = "⚡",
        // Nature & sky (12)
        ["ocean waves"] = "🌊",
        ["calm sea"] = "🏖️",
        ["golden sunset"] = "🌇",
        ["morning light"] = "🌅",
        ["starry night"] = "🌌",
        ["full moon"] = "🌕",
        ["cherry blossom"] = "🌸",
        ["autumn leaves"] = "🍂",
        ["spring flowers"] = "🌷",
        ["gentle rain"] = "🌦️",
        ["deep forest"] = "🌲",
        ["wild flowers"] = "🌼",
        // Freedom & journey (9)
        ["set me free"] = "🕊️",
        ["spread my wings"] = "🦅",
        ["open road"] = "🛣️",
        ["no chains"] = "🔓",
        ["break free"] = "🔓",
        ["wild and free"] = "🐎",
        ["on the road"] = "🚗",
        ["far away"] = "✈️",
        ["wide open sky"] = "🌤️",
        // Peace & calm (9)
        ["inner peace"] = "🧘",
        ["at peace"] = "🕊️",
        ["peace of mind"] = "🕊️",
        ["quiet night"] = "🌃",
        ["breathe in"] = "🌬️",
        ["slow down"] = "🍃",
        ["let it go"] = "🍃",
        ["soft rain"] = "🌧️",
        ["calm down"] = "🌿",
        // Passion (1)
        ["heart on fire"] = "❤️‍🔥",
        // Round 2 phrases (27)
        ["i love you"] = "💕",
        ["love me"] = "🥺",
        ["every time"] = "🔁",
        ["looking for"] = "🔍",
        ["to find"] = "🔍",
        ["all night"] = "🎉",
        ["tired of"] = "😩",
        ["the world"] = "🌍",
        ["the light"] = "🌟",
        ["the pain"] = "😣",
        ["my soul"] = "💫",
        ["come on"] = "🙌",
        ["my love"] = "💖",
        ["your light"] = "✨",
        ["after rain"] = "🌈",
        ["been waiting"] = "⏳",
        ["i've been waiting"] = "⏳",
        ["in love"] = "🥰",
        ["run away"] = "💨",
        ["close my eyes"] = "😌",
        ["music in my soul"] = "🎶",
        ["feel your love"] = "💞",
        ["sunshine after rain"] = "🌈",
        ["the sunshine after rain"] = "🌈",
        ["dream with me"] = "💫",
        ["my baby"] = "🥰",
        ["looking back"] = "💭",
        // Round 3 phrases (7)
        ["music in my life"] = "🎵",
        ["shine your light"] = "✨",
        ["fade away"] = "🍂",
        ["see the light"] = "🌟",
        ["oh baby"] = "🥰",
        ["take me home"] = "🏡",
        ["the darkness"] = "🌑",
        // All-out expansion (43)
        ["love it"] = "😍",
        ["in my heart"] = "💖",
        ["i lost"] = "💔",
        ["go away"] = "😢",
        ["the silence"] = "🤫",
        ["last night"] = "💭",
        ["hurt you"] = "💔",
        ["hurt me"] = "💔",
        ["time for liberation"] = "✊",
        ["calling me"] = "📞",
        ["can't sleep"] = "😔",
        ["so lost"] = "😔",
        ["drove away"] = "💔",
        ["time to die"] = "⚰️",
        ["a time to plant"] = "🌱",
        ["a time to reap"] = "🌾",
        ["a time to kill"] = "🔪",
        ["a time to heal"] = "🩹",
        ["time to weep"] = "😭",
        ["a time to mourn"] = "🕯️",
        ["a time for hate"] = "😠",
        ["a time for peace"] = "🕊️",
        ["away from me"] = "🥺",
        ["long time"] = "⏳",
        ["a long time"] = "⏳",
        ["running out"] = "⏳",
        ["love for you"] = "💕",
        ["baby girl"] = "🥰",
        ["write a song"] = "🎶",
        ["love you so"] = "💕",
        ["tonight tonight"] = "🌃",
        ["a shame"] = "😞",
        ["love with you"] = "🥰",
        ["you hurt"] = "💔",
        ["proud of"] = "🥹",
        ["time for peace"] = "🕊️",
        ["not alone"] = "🫂",
        ["close your eyes"] = "😌",
        ["fell in love"] = "💘",
        ["scared of"] = "😨",
        ["you're gone"] = "😢",
        ["time to heal"] = "🩹",
        ["follow your star"] = "🌟",
        // Hindi phrases
        ["तू ही"] = "💕",
        ["मेरे दिल"] = "💖",
        ["दिल में"] = "❤️",
        ["आँखों में"] = "👀",
        ["दिल को"] = "❤️",
        ["दिल का"] = "❤️",
        ["दिल की"] = "❤️",
        ["tu hi"] = "💕",
        ["ये दिल"] = "💓",
        ["ये मन"] = "💭",
        ["tere bina"] = "💔",
        ["aankhon mein"] = "👀",
        ["तुम ही"] = "💕",
        ["दिल के"] = "❤️",
        ["दिल से"] = "💖",
        ["दिल मेरा"] = "💓",
        ["मैं तेरा"] = "💕",
        ["mere dil"] = "💖",
        ["होंठों पे"] = "💋",
        ["dil ki"] = "❤️",
        ["मेरा दिल"] = "💓",
        ["तेरे बिन"] = "💔",
        ["dil se"] = "💖",
        ["तेरे बिना"] = "💔",
        ["mera dil"] = "💓",
        ["राहों में"] = "🛤️",
        ["dil mera"] = "💓",
        ["प्रेम का"] = "💕",
        ["dil mein"] = "❤️",
        ["love you"] = "❤️",
        ["ये चाहत"] = "💘",
        ["दिल ने"] = "💓",
        ["तारों की"] = "✨",
        ["रात भी"] = "🌙",
        ["आजा रे"] = "🥺",
        ["प्यार में"] = "💕",
        ["चाहत का"] = "💘",
        ["रोम रोम"] = "🔥",
        ["प्यार की"] = "💕",
        ["तेरी आँखों"] = "👀",
        ["की छाँव"] = "🌿",
        ["dil ka"] = "❤️",
        ["मेरे दिल का"] = "💖",
        ["का दीया"] = "🪔",
        ["जुदाई का"] = "💔",
        ["मेरे पिया"] = "💕",
        ["अब आजा"] = "🥺",
        ["रे मेरे पिया"] = "💕",
        ["आजा रे मेरे पिया"] = "💕",
        ["tere bin"] = "💔",
        ["पिया अब आजा"] = "🥺",
        ["मेरे पिया अब आजा"] = "🥺",
        ["पिया अब आजा रे"] = "🥺",
        ["याद में"] = "💭",
        ["meri zindagi"] = "🌟",
        ["हो मेरे पिया"] = "💕",
        ["क्या पता"] = "🤷",
        ["meri jaan"] = "💖",
        ["ये चाहत का"] = "💘",
        ["सिलसिला ये चाहत का"] = "💘",
        ["ना मैंने बुझने दिया"] = "🔥",
        ["फ़ासला था"] = "💔",
        ["दूरी थी"] = "💔",
        ["फ़ासला था दूरी थी"] = "💔",
        ["जल रहे"] = "🔥",
        ["जल रहे थे"] = "🔥",
        ["जल रहे थे हम"] = "🔥",
        ["मिल गया"] = "🤝",
        ["dil ko"] = "❤️",
        ["मिल के"] = "🤝",
        ["मेरे संग"] = "🫂",
        ["जाने क्यूँ"] = "🤔",
        ["ओ पिया"] = "💕",
        ["ये दीया"] = "🪔",
        ["ओ पिया ये दीया"] = "🪔",
        ["जल रहा"] = "🔥",
        // Korean phrases
        ["내 곁에"] = "🫂",
        ["내 맘"] = "💗",
        ["너의 곁에"] = "🫂",
        ["이 밤"] = "🌙",
        ["내 마음"] = "💗",
        ["너를 위해"] = "💕",
        ["내 맘을"] = "💗",
        ["잠 못"] = "🌙",
        ["내 품에"] = "🫂",
        ["너를 찾고"] = "💭",
        ["내가 미워질만큼"] = "😔",
        ["이런 내가 미워질만큼"] = "😔",
        ["사랑했던 기억이"] = "💔",
        ["사랑이란 변명에"] = "💔",
        ["이러면 안되지만"] = "😔",
        ["너를 찾고 있지만"] = "💭",
        ["추억들이 너를 찾고 있지만"] = "💭",
        ["더 이상 사랑이란 변명에"] = "💔",
        ["울고 있는"] = "😢",
        ["아무리 기다려도"] = "😔",
        ["상처만 주는"] = "💔",
        ["상처만 주는 나를"] = "💔",
        ["떠나가란 말야"] = "💔",
        ["기다리니 떠나가란 말야"] = "💔",
        ["떠나야만 한다고"] = "💔",
        ["너를 위해 떠나야만 한다고"] = "💔",
        ["보고 싶다"] = "🥺",
        ["내 사랑"] = "💕",
        ["미칠듯 사랑했던"] = "💔",
        ["미칠듯 사랑했던 기억이"] = "💔",
        ["난 못가"] = "😔",
        ["기다려도 난 못가"] = "😔",
        ["아무리 기다려도 난 못가"] = "😔",
        ["바보처럼 울고 있는"] = "😭",
        ["울고 있는 너의 곁에"] = "🫂",
        ["울고 싶다"] = "😭",
        ["네게 무릎꿇고"] = "🙏",
        ["믿고 싶다"] = "🙏",
        ["믿고 싶다 옳은 길이라고"] = "🙏",
        ["잊고 싶다"] = "💔",
        ["보고 싶다 보고 싶다"] = "🥺",
        ["죽을만큼 보고 싶다"] = "🥺",
        ["울고 싶다 네게 무릎꿇고"] = "😭",
        ["죽을만큼 잊고 싶다"] = "💔",
        ["너 없는"] = "😔",
        ["좋은 걸"] = "😊",
        ["기분 좋은"] = "😊",
        ["기분 up"] = "🎉",
        ["are you happy"] = "😊",
        ["더 좋은"] = "✨",
        ["shine on me"] = "✨",
        ["생각이 나"] = "💭",
        ["학교 가는 길에"] = "🎒",
    };

    internal static readonly Dictionary<string, (string Mood, double Weight)> MoodLexicon = new(StringComparer.Ordinal)
    {
        ["gone"] = ("sad", 1.0),
        ["found"] = ("hope", 1.0),
        ["wild"] = ("energy", 1.0),
        ["fade"] = ("sad", 1.0),
        ["fading"] = ("sad", 1.0),
        ["missing"] = ("sad", 2.0),
        ["chasing"] = ("energy", 1.0),
        ["scared"] = ("sad", 1.0),
        ["empty"] = ("sad", 2.0),
        ["golden"] = ("joy", 1.0),
        ["memory"] = ("nostalgia", 2.0),
        ["yesterday"] = ("nostalgia", 1.0),
        ["darkness"] = ("sad", 1.0),
        ["silence"] = ("peace", 1.0),
        ["shame"] = ("sad", 1.0),
        ["cursed"] = ("sad", 1.0),
        ["tomorrow"] = ("hope", 1.0),
        ["proud"] = ("joy", 1.0),
        ["hurt"] = ("sad", 2.0),
        ["bleeding"] = ("sad", 2.0),
        ["shadow"] = ("sad", 1.0),
        ["disappear"] = ("sad", 1.0),
        ["hiding"] = ("lonely", 1.0),
        ["screaming"] = ("sad", 1.0),
        ["angry"] = ("anger", 2.0),
        ["hopeless"] = ("sad", 2.0),
        ["trapped"] = ("sad", 2.0),
        ["healing"] = ("hope", 1.0),
        ["drowning"] = ("sad", 2.0),
        ["calm"] = ("peace", 1.0),
        ["faded"] = ("sad", 1.0),
        ["silent"] = ("peace", 1.0),
        ["sinking"] = ("sad", 1.0),
        ["bitter"] = ("anger", 1.0),
        ["nervous"] = ("sad", 1.0),
        ["hollow"] = ("sad", 2.0),
        ["jealous"] = ("anger", 1.0),
        ["helpless"] = ("sad", 2.0),
        ["guilt"] = ("sad", 2.0),
        ["gray"] = ("sad", 1.0),
        ["longing"] = ("lonely", 1.0),
        ["aching"] = ("sad", 2.0),
        ["rage"] = ("anger", 2.0),
        ["seeking"] = ("hope", 1.0),
        ["worried"] = ("sad", 1.0),
        // Hindi mood lexicon
        ["दिल"] = ("love", 2.0),
        ["dil"] = ("love", 2.0),
        ["प्यार"] = ("love", 2.0),
        ["दर्द"] = ("sad", 2.0),
        ["pyaar"] = ("love", 2.0),
        ["ishq"] = ("love", 2.0),
        ["मोहब्बत"] = ("love", 2.0),
        ["dard"] = ("sad", 2.0),
        ["आँसू"] = ("sad", 2.0),
        ["चाहत"] = ("love", 2.0),
        ["mohabbat"] = ("love", 2.0),
        ["ग़म"] = ("sad", 2.0),
        ["जुदाई"] = ("sad", 2.0),
        ["यादें"] = ("nostalgia", 2.0),
        ["डर"] = ("sad", 1.0),
        ["gham"] = ("sad", 2.0),
        ["khushi"] = ("joy", 2.0),
        ["इश्क़"] = ("love", 2.0),
        ["aansu"] = ("sad", 2.0),
        ["yaadein"] = ("nostalgia", 2.0),
        ["ख़ुशी"] = ("joy", 2.0),
        ["akela"] = ("lonely", 2.0),
        ["chahat"] = ("love", 2.0),
        ["तन्हाई"] = ("lonely", 2.0),
        ["sukoon"] = ("peace", 2.0),
        ["आस"] = ("hope", 2.0),
        ["अकेला"] = ("lonely", 2.0),
        ["मिलन"] = ("love", 2.0),
        ["बेचैनी"] = ("sad", 1.0),
        ["judai"] = ("sad", 2.0),
        ["gam"] = ("sad", 2.0),
        ["tanhai"] = ("lonely", 2.0),
        ["सुकून"] = ("peace", 2.0),
        ["tadap"] = ("sad", 2.0),
        // Korean mood lexicon
        ["사랑"] = ("love", 2.0),
        ["눈물"] = ("sad", 2.0),
        ["꿈"] = ("hope", 1.0),
        ["아픔"] = ("sad", 2.0),
        ["sarang"] = ("love", 2.0),
        ["이별"] = ("sad", 2.0),
        ["슬픔"] = ("sad", 2.0),
        ["행복"] = ("joy", 2.0),
        ["기쁨"] = ("joy", 2.0),
        ["그리움"] = ("nostalgia", 2.0),
        ["외로움"] = ("lonely", 2.0),
        ["설렘"] = ("love", 1.0),
        ["nunmul"] = ("sad", 2.0),
        ["떨림"] = ("love", 1.0),
        ["분노"] = ("anger", 2.0),
        ["평화"] = ("peace", 2.0),
    };

    private static readonly Dictionary<string, string> MapRomanIndex = BuildRomanIndex(Map);
    private static readonly Dictionary<string, string> PhrasesRomanIndex = BuildPhraseRomanIndex(Phrases);
    private static readonly Dictionary<string, (string Mood, double Weight)> MoodRomanIndex = BuildRomanIndex(MoodLexicon);

    private static readonly Dictionary<string, string> MoodEmojis = new(StringComparer.Ordinal)
    {
        ["joy"] = "😊",
        ["sad"] = "😢",
        ["love"] = "❤️",
        ["lonely"] = "🥺",
        ["hope"] = "🌈",
        ["anger"] = "😠",
        ["peace"] = "🕊️",
        ["nostalgia"] = "💭",
        ["energy"] = "⚡",
    };

    private static readonly HashSet<string> Negators = new(StringComparer.Ordinal)
    {
        "no", "not", "never", "without", "hardly", "barely", "ain't",
    };

    private static bool IsNegator(string norm) =>
        Negators.Contains(norm) || norm.EndsWith("n't", StringComparison.Ordinal);

    public static string? ForWord(string? word)
    {
        var norm = Normalize(word);
        if (norm.Length == 0)
        {
            return null;
        }

        if (TryLookupStemmed(norm, Map, out var emoji))
        {
            return emoji;
        }

        return MapRomanIndex.TryGetValue(RomanVariantKey(norm), out emoji) ? emoji : null;
    }

    private static bool TryLookupStemmed<T>(string norm, Dictionary<string, T> dict, out T value)
    {
        if (dict.TryGetValue(norm, out value!))
        {
            return true;
        }

        if (norm.Length > 3 && norm.EndsWith("ies", StringComparison.Ordinal) &&
            dict.TryGetValue(norm[..^3] + "y", out value!))
        {
            return true;
        }

        if (norm.Length > 3 && norm.EndsWith("es", StringComparison.Ordinal))
        {
            var stem = norm[..^2];
            if ((stem.EndsWith("s", StringComparison.Ordinal) ||
                 stem.EndsWith("x", StringComparison.Ordinal) ||
                 stem.EndsWith("z", StringComparison.Ordinal) ||
                 stem.EndsWith("ch", StringComparison.Ordinal) ||
                 stem.EndsWith("sh", StringComparison.Ordinal)) &&
                dict.TryGetValue(stem, out value!))
            {
                return true;
            }
        }

        if (norm.Length > 2 && norm.EndsWith("s", StringComparison.Ordinal) &&
            !norm.EndsWith("ss", StringComparison.Ordinal) &&
            dict.TryGetValue(norm[..^1], out value!))
        {
            return true;
        }

        if (norm.Length > 4 && norm.EndsWith("ing", StringComparison.Ordinal))
        {
            var stem = norm[..^3];
            if (dict.TryGetValue(stem, out value!) || dict.TryGetValue(stem + "e", out value!))
            {
                return true;
            }
        }

        if (norm.Length > 3 && norm.EndsWith("ed", StringComparison.Ordinal))
        {
            var stem = norm[..^2];
            if (dict.TryGetValue(stem, out value!) || dict.TryGetValue(stem + "e", out value!))
            {
                return true;
            }
            if (stem.Length >= 2 && stem[^1] == stem[^2] &&
                dict.TryGetValue(stem[..^1], out value!))
            {
                return true;
            }
        }

        value = default!;
        return false;
    }

    public static bool Allows(string? word, string emoji, int lineIndex, int wordIndex, string? density)
    {
        var normalized = Normalize(word);
        var input = $"{lineIndex}:{wordIndex}:{normalized}:{emoji}";

        uint hash = 2166136261u;
        foreach (var b in Encoding.UTF8.GetBytes(input))
        {
            hash ^= b;
            hash *= 16777619u;
        }

        var u = hash / 4294967296.0;
        var threshold = density?.ToLowerInvariant() switch
        {
            EmojiDensities.Low => 0.25,
            EmojiDensities.High => 1.0,
            _ => 0.5,
        };

        return u < threshold;
    }

    public static string? Resolve(OverlayStyle style, string? word, int lineIndex, int wordIndex)
    {
        if (!style.SemanticEmojis || string.IsNullOrWhiteSpace(word))
        {
            return null;
        }

        var emoji = ForWord(word);
        return emoji is not null && Allows(word, emoji, lineIndex, wordIndex, style.EmojiDensity)
            ? emoji
            : null;
    }

    public static string?[] ResolveLine(OverlayStyle style, IReadOnlyList<string> words, int lineIndex, bool allowFallback = true)
    {
        var result = new string?[words.Count];
        if (!style.SemanticEmojis || words.Count == 0)
        {
            return result;
        }

        var tokens = new List<(string Norm, int OrigIndex)>(words.Count);
        for (var i = 0; i < words.Count; i++)
        {
            var norm = Normalize(words[i]);
            if (norm.Length > 0)
            {
                tokens.Add((norm, i));
            }
        }

        var anyMatched = false;
        var pos = 0;
        while (pos < tokens.Count)
        {
            var matchedLen = 0;
            string? matchedEmoji = null;

            var maxLen = Math.Min(4, tokens.Count - pos);
            for (var len = maxLen; len >= 2; len--)
            {
                var candidate = JoinTokens(tokens, pos, len);
                if (Phrases.TryGetValue(candidate, out var emoji))
                {
                    matchedLen = len;
                    matchedEmoji = emoji;
                    break;
                }
            }

            if (matchedEmoji is null)
            {
                for (var len = maxLen; len >= 2; len--)
                {
                    var candidate = JoinRomanTokens(tokens, pos, len);
                    if (PhrasesRomanIndex.TryGetValue(candidate, out var emoji))
                    {
                        matchedLen = len;
                        matchedEmoji = emoji;
                        break;
                    }
                }
            }

            if (matchedEmoji is not null)
            {
                var negated = pos > 0 && IsNegator(tokens[pos - 1].Norm);
                if (!negated)
                {
                    var anchor = pos + matchedLen - 1;
                    if (Allows(tokens[anchor].Norm, matchedEmoji, lineIndex, anchor, style.EmojiDensity))
                    {
                        result[tokens[anchor].OrigIndex] = matchedEmoji;
                        anyMatched = true;
                    }
                }
                pos += matchedLen;
                continue;
            }

            var single = ForWord(tokens[pos].Norm);
            if (single is not null && Allows(tokens[pos].Norm, single, lineIndex, pos, style.EmojiDensity))
            {
                result[tokens[pos].OrigIndex] = single;
                anyMatched = true;
            }
            pos++;
        }

        if (!anyMatched && allowFallback)
        {
            ApplyFeelingFallback(style, tokens, lineIndex, result);
        }

        return result;
    }

    private static void ApplyFeelingFallback(OverlayStyle style, List<(string Norm, int OrigIndex)> tokens,
        int lineIndex, string?[] result)
    {
        var scores = new Dictionary<string, double>(StringComparer.Ordinal);
        var maxContrib = new Dictionary<string, double>(StringComparer.Ordinal);
        var bestAnchor = new Dictionary<string, int>(StringComparer.Ordinal);

        for (var i = 0; i < tokens.Count; i++)
        {
            if (!TryLookupStemmed(tokens[i].Norm, MoodLexicon, out var entry) &&
                !MoodRomanIndex.TryGetValue(RomanVariantKey(tokens[i].Norm), out entry))
            {
                continue;
            }

            var mood = entry.Mood;
            if (i > 0 && IsNegator(tokens[i - 1].Norm))
            {
                mood = mood switch
                {
                    "joy" => "sad",
                    "hope" => "lonely",
                    "love" => "sad",
                    "sad" => "peace",
                    "lonely" => "peace",
                    _ => string.Empty,
                };
                if (mood.Length == 0)
                {
                    continue;
                }
            }

            scores[mood] = scores.GetValueOrDefault(mood) + entry.Weight;
            if (!maxContrib.TryGetValue(mood, out var prevMax) || entry.Weight > prevMax)
            {
                maxContrib[mood] = entry.Weight;
                bestAnchor[mood] = i;
            }
        }

        string? winner = null;
        var winnerScore = 0.0;
        var runnerUpScore = 0.0;
        foreach (var (mood, score) in scores)
        {
            if (score > winnerScore)
            {
                runnerUpScore = winnerScore;
                winnerScore = score;
                winner = mood;
            }
            else if (score > runnerUpScore)
            {
                runnerUpScore = score;
            }
        }

        if (winner is null || winnerScore < 2.0 || winnerScore - runnerUpScore < 1.0)
        {
            return;
        }

        if (!MoodEmojis.TryGetValue(winner, out var moodEmoji))
        {
            return;
        }

        var anchorIdx = bestAnchor[winner];
        var anchor = tokens[anchorIdx];
        if (Allows(anchor.Norm, moodEmoji, lineIndex, anchorIdx, style.EmojiDensity))
        {
            result[anchor.OrigIndex] = moodEmoji;
        }
    }

    private static string JoinTokens(List<(string Norm, int OrigIndex)> tokens, int start, int len) =>
        len switch
        {
            2 => $"{tokens[start].Norm} {tokens[start + 1].Norm}",
            3 => $"{tokens[start].Norm} {tokens[start + 1].Norm} {tokens[start + 2].Norm}",
            4 => $"{tokens[start].Norm} {tokens[start + 1].Norm} {tokens[start + 2].Norm} {tokens[start + 3].Norm}",
            _ => string.Empty,
        };

    private static string JoinRomanTokens(List<(string Norm, int OrigIndex)> tokens, int start, int len) =>
        len switch
        {
            2 => $"{RomanVariantKey(tokens[start].Norm)} {RomanVariantKey(tokens[start + 1].Norm)}",
            3 => $"{RomanVariantKey(tokens[start].Norm)} {RomanVariantKey(tokens[start + 1].Norm)} {RomanVariantKey(tokens[start + 2].Norm)}",
            4 => $"{RomanVariantKey(tokens[start].Norm)} {RomanVariantKey(tokens[start + 1].Norm)} {RomanVariantKey(tokens[start + 2].Norm)} {RomanVariantKey(tokens[start + 3].Norm)}",
            _ => string.Empty,
        };

    private static bool IsLatinToken(string s)
    {
        if (s.Length == 0)
        {
            return false;
        }

        foreach (var c in s)
        {
            if ((c < 'a' || c > 'z') && c != '\'')
            {
                return false;
            }
        }
        return true;
    }

    private static bool IsLatinPhrase(string s)
    {
        if (s.Length == 0)
        {
            return false;
        }

        foreach (var c in s)
        {
            if ((c < 'a' || c > 'z') && c != ' ' && c != '\'')
            {
                return false;
            }
        }
        return true;
    }

    internal static string RomanVariantKey(string token)
    {
        if (!IsLatinToken(token))
        {
            return token;
        }

        var decomposed = token.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }

        var s = sb.ToString().Replace("ph", "p", StringComparison.Ordinal);

        sb.Clear();
        char prev = '\0';
        foreach (var c in s)
        {
            if (c >= 'a' && c <= 'z' && c == prev)
            {
                continue;
            }
            sb.Append(c);
            prev = c;
        }

        if (sb.Length > 3)
        {
            if (sb[^2] == 'o' && sb[^1] == 'u')
            {
                sb.Length -= 1;
            }
            else if (sb[^2] == 'o' && sb[^1] == 'h')
            {
                sb.Length -= 1;
            }
        }

        return sb.ToString();
    }

    private static Dictionary<string, T> BuildRomanIndex<T>(Dictionary<string, T> source)
    {
        var index = new Dictionary<string, T>(StringComparer.Ordinal);
        foreach (var (key, value) in source)
        {
            if (IsLatinToken(key))
            {
                index.TryAdd(RomanVariantKey(key), value);
            }
        }
        return index;
    }

    private static Dictionary<string, string> BuildPhraseRomanIndex(Dictionary<string, string> source)
    {
        var index = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, value) in source)
        {
            if (!IsLatinPhrase(key))
            {
                continue;
            }

            var parts = key.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < parts.Length; i++)
            {
                parts[i] = RomanVariantKey(parts[i]);
            }
            index.TryAdd(string.Join(' ', parts), value);
        }
        return index;
    }

    public static float EmojiGap(float wordSize) => Math.Max(2f, wordSize * 0.08f);

    public static float EmojiWidth(string? emoji, float wordSize)
    {
        if (string.IsNullOrEmpty(emoji))
        {
            return 0f;
        }

        var emojiTypeface = TextFonts.Emoji();
        if (emojiTypeface is null)
        {
            return 0f;
        }

        var emojiSize = Math.Max(12f, wordSize * 0.72f);
        return TextShaping.MeasureShaped(emoji, RenderCache.Font(emojiTypeface, emojiSize));
    }

    public static float EmojiExtra(string? emoji, float wordSize)
    {
        if (string.IsNullOrEmpty(emoji))
        {
            return 0f;
        }

        var width = EmojiWidth(emoji, wordSize);
        return width > 0f ? width + EmojiGap(wordSize) : 0f;
    }

    public static void DrawEmoji(SKCanvas canvas, string? emoji, float x, float baseline,
        float wordSize, float alpha, float raise = 0f, float sizeFactor = 0.72f)
    {
        if (string.IsNullOrEmpty(emoji))
        {
            return;
        }

        var byteAlpha = (byte)Math.Clamp((int)Math.Round(alpha * 255f), 0, 255);
        if (byteAlpha == 0)
        {
            return;
        }

        var emojiTypeface = TextFonts.Emoji();
        if (emojiTypeface is null)
        {
            return; // no color emoji font on this system: skip instead of drawing tofu
        }

        var emojiSize = Math.Max(12f, wordSize * sizeFactor);
        var emojiFont = RenderCache.Font(emojiTypeface, emojiSize);
        using var paint = new SKPaint
        {
            IsAntialias = true,
            Color = new SKColor(255, 255, 255, byteAlpha),
        };

        var y = baseline - wordSize * raise;
        TextShaping.DrawShaped(canvas, emoji, x, y, emojiFont, paint);
    }

    public static void DrawInline(SKCanvas canvas, string? emoji, float x, float baseline, float wordSize, float alpha) =>
        DrawEmoji(canvas, emoji, x, baseline, wordSize, alpha, raise: 0f, sizeFactor: 0.72f);

    /// <summary>
    /// Draws a superscribed semantic emoji right after a word without advancing layout cursors.
    /// </summary>
    public static void DrawSuperscribed(SKCanvas canvas, OverlayStyle style, string? wordText,
        int lineIndex, int wordIndex, float wordRightX, float baseline, float wordSize, float alpha)
    {
        var emoji = Resolve(style, wordText, lineIndex, wordIndex);
        if (emoji is null)
        {
            return;
        }

        DrawEmoji(canvas, emoji, wordRightX + EmojiGap(wordSize), baseline, wordSize, alpha, raise: 0.30f, sizeFactor: 0.62f);
    }

    private static string Normalize(string? word)
    {
        if (string.IsNullOrWhiteSpace(word))
        {
            return string.Empty;
        }

        var s = word.Trim().Normalize(NormalizationForm.FormC);
        var start = 0;
        var end = s.Length - 1;
        while (start <= end && IsTrimChar(s[start]))
        {
            start++;
        }
        while (end >= start && IsTrimChar(s[end]))
        {
            end--;
        }

        return start > end ? string.Empty : s.Substring(start, end - start + 1).ToLowerInvariant();
    }

    private static bool IsTrimChar(char c) =>
        char.IsPunctuation(c) || char.IsSymbol(c) || char.IsWhiteSpace(c);
}
