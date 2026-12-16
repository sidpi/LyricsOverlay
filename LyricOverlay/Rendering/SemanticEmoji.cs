using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SkiaSharp;
using LyricOverlay.Lyrics;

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
        ["世界"] = "🌍",
        ["寂寞"] = "🥺",
        ["快樂"] = "😊",
        ["孤單"] = "🥺",
        ["永遠"] = "♾️",
        ["一起"] = "🤝",
        ["等待"] = "⏳",
        ["相信"] = "🙏",
        ["明白"] = "💡",
        ["微笑"] = "😊",
        ["回憶"] = "💭",
        ["心裡"] = "💗",
        ["一生"] = "♾️",
        ["心中"] = "💗",
        ["你我"] = "💞",
        ["今天"] = "📅",
        ["昨天"] = "💭",
        ["勇敢"] = "💪",
        ["生活"] = "🌱",
        ["擁抱"] = "🤗",
        ["眼淚"] = "😢",
        ["未來"] = "🌅",
        ["期待"] = "🌈",
        ["流浪"] = "🍃",
        ["明天"] = "🌅",
        ["過去"] = "💭",
        ["眼睛"] = "👀",
        ["為何"] = "❓",
        ["為什麼"] = "❓",
        ["離開"] = "🚶",
        ["520"] = "💕",
        ["1314"] = "♾️",
        ["いい"] = "👍",
        ["いつも"] = "🔁",
        ["また"] = "🔁",
        ["今日"] = "📅",
        ["きっと"] = "✨",
        ["明日"] = "🌅",
        ["忘れ"] = "🙈",
        ["未来"] = "🔮",
        ["いつ"] = "❓",
        ["生き"] = "🌱",
        ["いつか"] = "🌅",
        ["二人"] = "👫",
        ["想い"] = "💭",
        ["ずっと"] = "♾️",
        ["僕ら"] = "👥",
        ["言葉"] = "💬",
        ["ここ"] = "📍",
        ["誰か"] = "👤",
        ["日々"] = "📅",
        ["自分"] = "👤",
        ["一人"] = "🧍",
        ["好き"] = "🫶",
        ["大好き"] = "💗",
        ["すき"] = "🫶",
        ["だいすき"] = "💗",
        ["suki"] = "🫶",
        ["daisuki"] = "💗",
        ["思い出"] = "📸",
        ["そば"] = "📍",
        ["どこ"] = "❓",
        ["時間"] = "⏳",
        ["もっと"] = "🔝",
        ["見え"] = "👀",
        ["気持ち"] = "💓",
        ["伝え"] = "💬",
        ["全て"] = "🌐",
        ["思い"] = "💭",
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
        ["愛你"] = "💗",
        ["我心"] = "💗",
        ["愛是"] = "💗",
        ["的雲"] = "☁️",
        ["的月"] = "🌙",
        ["我的心"] = "💗",
        ["的思念"] = "💭",
        ["的心"] = "💗",
        ["你的天空"] = "🌤️",
        ["我的天空"] = "🌤️",
        ["的淚"] = "😢",
        ["任寂寞"] = "🥺",
        ["世界的另一邊"] = "🌍",
        ["在世界的另一邊"] = "🌍",
        ["濕的淚"] = "😢",
        ["掛滿濕的淚"] = "😭",
        ["灰的臉"] = "😔",
        ["的歌"] = "🎵",
        ["層層的思念"] = "💭",
        ["飄流在世界"] = "🍃",
        ["寂寞侵犯"] = "🥺",
        ["任寂寞侵犯"] = "🥺",
        ["一遍一遍"] = "🔁",
        ["長長的思念"] = "💭",
        ["劃著長長的思念"] = "💭",
        ["冷的月"] = "🌙",
        ["放逐在世界"] = "🚶",
        ["寂寞佔據"] = "🥺",
        ["任寂寞佔據"] = "🥺",
        ["一夜一夜"] = "🌙",
        ["深深的思念"] = "💭",
        ["藏著深深的思念"] = "💭",
        ["等待在世界"] = "⏳",
        ["寂寞嬉笑"] = "🥺",
        ["任寂寞嬉笑"] = "🥺",
        ["一年一年"] = "⏳",
        ["你的臉"] = "😊",
        ["風中"] = "💨",
        ["的風"] = "💨",
        ["我想你"] = "😔",
        ["但願"] = "🌈",
        ["孤單的"] = "🥺",
        ["記起"] = "💭",
        ["的秘密"] = "🤫",
        ["的路"] = "🛣️",
        ["的夢"] = "💭",
        ["心裡面"] = "💗",
        ["的夜"] = "🌙",
        ["的愛"] = "💗",
        ["幸福的"] = "😊",
        ["快樂的"] = "😊",
        ["我願"] = "🌠",
        ["的雨"] = "🌧️",
        ["我笑"] = "😊",
        ["的日子"] = "📅",
        ["你的心"] = "💗",
        ["我心裡面"] = "💗",
        ["的痛"] = "😣",
        ["原諒我"] = "🙏",
        ["你心"] = "💗",
        ["你的夢"] = "💭",
        ["如風"] = "💨",
        ["昨天的"] = "💭",
        ["手を"] = "🤝",
        ["探し"] = "🔍",
        ["抱き"] = "🤗",
        ["今日も"] = "📅",
        ["強く"] = "💪",
        ["笑って"] = "😊",
        ["信じ"] = "🙏",
        ["生きて"] = "🌱",
        ["愛し"] = "💗",
        ["泣い"] = "😢",
        ["何も"] = "🚫",
        ["目を"] = "👀",
        ["心の"] = "💗",
        ["見て"] = "👀",
        ["僕らは"] = "👥",
        ["今も"] = "⏳",
        ["そばに"] = "📍",
        ["夢を"] = "💭",
        ["風に"] = "🍃",
        ["知って"] = "🧠",
        ["の心"] = "💗",
        ["溢れ"] = "💧",
        ["泣いて"] = "😢",
        ["待って"] = "⏳",
        ["見つめ"] = "👀",
        ["を探し"] = "🔍",
        ["あの日"] = "📅",
        ["止ま"] = "🛑",
        ["忘れない"] = "📌",
        ["心に"] = "💗",
        ["を探"] = "🔍",
        ["いつまでも"] = "♾️",
        ["気づ"] = "💡",
        ["空に"] = "🌌",
        ["歩い"] = "🚶",
        ["知らない"] = "🤷",
        ["ここに"] = "📍",
        ["前に"] = "⏩",
        ["大人に"] = "🧑",
        ["消えて"] = "💨",
        ["胸に"] = "💗",
        ["恋を"] = "💘",
        ["今は"] = "⏳",
        ["の声"] = "🔊",
        ["優しさ"] = "🥰",
        ["優しく"] = "🥰",
        ["忘れて"] = "🙈",
        ["抱きしめ"] = "🤗",
        ["一緒に"] = "👫",
        ["手に"] = "✋",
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
        ["心"] = ("love", 2.0),
        ["幸福"] = ("joy", 2.0),
        ["天空"] = ("peace", 1.0),
        ["思念"] = ("lonely", 2.0),
        ["笑"] = ("joy", 2.0),
        ["想念"] = ("lonely", 2.0),
        ["雨"] = ("sad", 1.0),
        ["爱"] = ("love", 2.0),
        ["光"] = ("hope", 1.0),
        ["希望"] = ("hope", 2.0),
        ["月亮"] = ("nostalgia", 1.0),
        ["泪"] = ("sad", 2.0),
        ["眼泪"] = ("sad", 2.0),
        ["孤独"] = ("lonely", 2.0),
        ["星"] = ("hope", 1.0),
        ["黑暗"] = ("sad", 1.0),
        ["温暖"] = ("joy", 1.0),
        ["恐惧"] = ("sad", 2.0),
        ["悲伤"] = ("sad", 2.0),
        ["安静"] = ("peace", 1.0),
        ["愛"] = ("love", 2.0),
        ["夢"] = ("hope", 1.0),
        ["涙"] = ("sad", 2.0),
        ["恋"] = ("love", 2.0),
        ["幸せ"] = ("joy", 2.0),
        ["笑顔"] = ("joy", 1.0),
        ["悲しみ"] = ("sad", 2.0),
        ["闇"] = ("sad", 1.0),
        ["桜"] = ("nostalgia", 1.0),
        ["怒り"] = ("anger", 2.0),
        ["恐怖"] = ("sad", 1.0),
        ["静けさ"] = ("peace", 2.0),
        ["自慢"] = ("joy", 1.0),
        ["yume"] = ("hope", 1.0),
        ["sora"] = ("peace", 1.0),
        ["egao"] = ("joy", 1.0),
        ["namida"] = ("sad", 2.0),
        ["hikari"] = ("hope", 1.0),
        ["shiawase"] = ("joy", 2.0),
        ["ame"] = ("sad", 1.0),
        ["hoshi"] = ("hope", 1.0),
        ["kanashimi"] = ("sad", 2.0),
        ["sabishisa"] = ("lonely", 2.0),
        ["kibou"] = ("hope", 2.0),
        ["kokoro"] = ("love", 1.0),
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

    private static readonly Dictionary<string, string> MapRoman = BuildRomanIndex(Map);
    private static readonly Dictionary<string, string> PhraseRoman = BuildRomanIndex(Phrases);
    private static readonly Dictionary<string, (string Mood, double Weight)> MoodRoman = BuildRomanIndex(MoodLexicon);
    private static readonly (string Match, string Key, string Emoji)[] SubstringKeys = BuildSubstringKeys();
    private static readonly (string Key, (string Mood, double Weight) Entry)[] MoodSubstringKeys = BuildMoodSubstringKeys();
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


    private static string? RomanKeyForPhrase(string key)
    {
        if (string.IsNullOrEmpty(key) || key[0] < 'a' || key[0] > 'z')
        {
            return null;
        }
        foreach (var ch in key)
        {
            if (!((ch >= 'a' && ch <= 'z') || ch == '\'' || ch == ' '))
            {
                return null;
            }
        }

        var parts = key.Split(' ');
        var result = new StringBuilder(key.Length);
        for (var i = 0; i < parts.Length; i++)
        {
            var roman = RomanVariantKey(parts[i]);
            if (roman is null)
            {
                return null;
            }
            if (i > 0)
            {
                result.Append(' ');
            }
            result.Append(roman);
        }
        return result.ToString();
    }

    private static Dictionary<string, T> BuildRomanIndex<T>(IEnumerable<KeyValuePair<string, T>> source)
    {
        var index = new Dictionary<string, T>(StringComparer.Ordinal);
        foreach (var (key, value) in source)
        {
            var roman = RomanKeyForPhrase(key);
            if (roman is not null && !index.ContainsKey(roman))
            {
                index[roman] = value;
            }
        }
        return index;
    }

    private static (string Emoji, string Key)? LookupSingle(string? word)
    {
        var norm = Normalize(word);
        if (norm.Length == 0)
        {
            return null;
        }

        return TryLookupStemmed(norm, Map, out var emoji, out var key, MapRoman)
            ? (emoji, key)
            : null;
    }

    public static string? ForWord(string? word) => LookupSingle(word)?.Emoji;

    private static bool TryLookupStemmed<T>(string norm, Dictionary<string, T> dict, out T value,
        out string key, Dictionary<string, T>? romanIndex = null)
    {
        if (dict.TryGetValue(norm, out value!))
        {
            key = norm;
            return true;
        }

        if (norm.Length > 3 && norm.EndsWith("ies", StringComparison.Ordinal) &&
            dict.TryGetValue(norm[..^3] + "y", out value!))
        {
            key = norm[..^3] + "y";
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
                key = stem;
                return true;
            }
        }

        if (norm.Length > 2 && norm.EndsWith("s", StringComparison.Ordinal) &&
            !norm.EndsWith("ss", StringComparison.Ordinal) &&
            dict.TryGetValue(norm[..^1], out value!))
        {
            key = norm[..^1];
            return true;
        }

        if (norm.Length > 4 && norm.EndsWith("ing", StringComparison.Ordinal))
        {
            var stem = norm[..^3];
            if (dict.TryGetValue(stem, out value!))
            {
                key = stem;
                return true;
            }
            if (dict.TryGetValue(stem + "e", out value!))
            {
                key = stem + "e";
                return true;
            }
        }

        if (norm.Length > 3 && norm.EndsWith("ed", StringComparison.Ordinal))
        {
            var stem = norm[..^2];
            if (dict.TryGetValue(stem, out value!))
            {
                key = stem;
                return true;
            }
            if (dict.TryGetValue(stem + "e", out value!))
            {
                key = stem + "e";
                return true;
            }
            if (stem.Length >= 2 && stem[^1] == stem[^2] &&
                dict.TryGetValue(stem[..^1], out value!))
            {
                key = stem[..^1];
                return true;
            }
        }

        if (romanIndex is not null && RomanVariantKey(norm) is { } roman &&
            romanIndex.TryGetValue(roman, out value!))
        {
            key = roman;
            return true;
        }

        value = default!;
        key = string.Empty;
        return false;
    }

    /// <summary>
    /// Legacy per-position gate kept for the single-word <see cref="Resolve"/> API; line
    /// resolution uses <see cref="PassesOccurrenceGate"/> and intentionally diverges.
    /// </summary>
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

    private static bool PassesOccurrenceGate(int lineIndex, string matchedKey, int occurrence,
        string emoji, string? density)
    {
        var input = $"{lineIndex}:{matchedKey}:{occurrence}:{emoji}";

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

    private static (string Match, string Key, string Emoji)[] BuildSubstringKeys()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var list = new List<(string Match, string Key, string Emoji, int Order)>();
        void Add(string match, string key, string emoji)
        {
            if (match.Length == 0 || !seen.Add(match))
            {
                return;
            }
            list.Add((match, key, emoji, list.Count));
        }

        foreach (var (key, emoji) in Phrases)
        {
            Add(key.Replace(" ", "", StringComparison.Ordinal), key, emoji);
        }
        foreach (var (key, emoji) in Map)
        {
            Add(key, key, emoji);
        }

        return list
            .OrderByDescending(entry => entry.Match.Length)
            .ThenBy(entry => entry.Order)
            .Select(entry => (entry.Match, entry.Key, entry.Emoji))
            .ToArray();
    }

    private static (string Key, (string Mood, double Weight) Entry)[] BuildMoodSubstringKeys()
    {
        var list = new List<(string Key, (string Mood, double Weight) Entry, int Order)>();
        foreach (var (key, entry) in MoodLexicon)
        {
            if (key.Length == 0 || !key.EnumerateRunes().All(rune => IsCjkRune(rune.Value)))
            {
                continue;
            }
            list.Add((key, entry, list.Count));
        }

        return list
            .OrderByDescending(entry => entry.Key.Length)
            .ThenBy(entry => entry.Order)
            .Select(entry => (entry.Key, entry.Entry))
            .ToArray();
    }

    private static bool IsCjkRune(int value) =>
        (value >= 0x1100 && value <= 0x11FF) ||
        (value >= 0x3130 && value <= 0x318F) ||
        (value >= 0xAC00 && value <= 0xD7AF) ||
        (value >= 0x3040 && value <= 0x30FF) ||
        (value >= 0x3400 && value <= 0x4DBF) ||
        (value >= 0x4E00 && value <= 0x9FFF) ||
        (value >= 0xF900 && value <= 0xFAFF) ||
        (value >= 0xFF66 && value <= 0xFF9D) ||
        (value >= 0xFFA0 && value <= 0xFFDC) ||
        (value >= 0x20000 && value <= 0x2FA1F);

    private static bool IsSingleCjkToken(string? token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return false;
        }

        var count = 0;
        var isCjk = false;
        foreach (var rune in token.EnumerateRunes())
        {
            count++;
            if (count > 1)
            {
                return false;
            }
            isCjk = IsCjkRune(rune.Value);
        }
        return count == 1 && isCjk;
    }

    private static bool IsMultiCjk(string text)
    {
        var count = 0;
        foreach (var rune in text.EnumerateRunes())
        {
            if (!IsCjkRune(rune.Value))
            {
                return false;
            }
            count++;
        }
        return count > 1;
    }

    private readonly record struct Unit(
        string Text,
        string Norm,
        int[] CharToToken,
        int FirstToken,
        int LastToken,
        string LastTokenNorm,
        bool CjkMultiRune);

    private static bool IsHangulSyllableToken(string? token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return false;
        }

        var count = 0;
        var isHangul = false;
        foreach (var rune in token.EnumerateRunes())
        {
            count++;
            if (count > 1)
            {
                return false;
            }
            isHangul = rune.Value >= 0xAC00 && rune.Value <= 0xD7A3;
        }
        return count == 1 && isHangul;
    }

    private static bool IsDashChar(char ch) => ch == '-' || (ch >= '\u2010' && ch <= '\u2015');

    private static List<Unit> BuildUnits(IReadOnlyList<TimedWord> words, bool merge)
    {
        var units = new List<Unit>();
        var text = new StringBuilder();
        var charMap = new List<int>();
        var firstToken = -1;
        var lastToken = -1;
        var lastTokenNorm = string.Empty;
        var previousTokenSingleCjk = false;
        var previousTokenHangul = false;

        void Flush()
        {
            if (firstToken < 0)
            {
                return;
            }
            var unitText = text.ToString();
            units.Add(new Unit(
                unitText,
                Normalize(unitText),
                charMap.ToArray(),
                firstToken,
                lastToken,
                lastTokenNorm,
                IsMultiCjk(unitText)));
            text.Clear();
            charMap.Clear();
            firstToken = -1;
            lastToken = -1;
            lastTokenNorm = string.Empty;
            previousTokenSingleCjk = false;
            previousTokenHangul = false;
        }

        for (var i = 0; i < words.Count; i++)
        {
            var wordText = words[i].Text ?? string.Empty;
            if (wordText.Length == 0)
            {
                continue;
            }

            var partStart = 0;
            var partIndex = 0;
            for (var c = 0; c <= wordText.Length; c++)
            {
                if (c < wordText.Length && !IsDashChar(wordText[c]))
                {
                    continue;
                }

                var partText = wordText[partStart..c];
                var partGlued = partIndex == 0 && words[i].Glued;
                partIndex++;
                partStart = c + 1;

                if (partText.Length == 0)
                {
                    continue;
                }

                var tokenNorm = Normalize(partText);
                if (tokenNorm.Length == 0)
                {
                    continue;
                }

                var tokenIsSingleCjk = IsSingleCjkToken(partText);
                var tokenIsHangul = IsHangulSyllableToken(partText);
                var crossBoundaryCoalesce = previousTokenSingleCjk && tokenIsSingleCjk &&
                    !previousTokenHangul && !tokenIsHangul;
                var canAppend = firstToken >= 0 && merge && (partGlued || crossBoundaryCoalesce);
                if (!canAppend)
                {
                    Flush();
                }

                if (firstToken < 0)
                {
                    firstToken = i;
                }
                lastToken = i;
                lastTokenNorm = tokenNorm;
                text.Append(partText);
                for (var ch = 0; ch < partText.Length; ch++)
                {
                    charMap.Add(i);
                }
                previousTokenSingleCjk = tokenIsSingleCjk;
                previousTokenHangul = tokenIsHangul;
            }
        }

        Flush();
        return units;
    }

    private static int CharTokenAt(in Unit unit, int charIndex)
    {
        if (unit.CharToToken.Length == 0)
        {
            return unit.LastToken;
        }
        return unit.CharToToken[Math.Clamp(charIndex, 0, unit.CharToToken.Length - 1)];
    }

    public static string?[] ResolveLine(OverlayStyle style, IReadOnlyList<string> words, int lineIndex, bool allowFallback = true)
    {
        var timed = new TimedWord[words.Count];
        for (var i = 0; i < words.Count; i++)
        {
            timed[i] = new TimedWord(words[i], 0, 0);
        }
        var units = BuildUnits(timed, merge: false);
        return ResolveUnits(style, units, words.Count, lineIndex, allowFallback);
    }

    public static string?[] ResolveLineWords(OverlayStyle style, IReadOnlyList<TimedWord> words, int lineIndex, bool allowFallback = true)
    {
        var units = BuildUnits(words, merge: true);
        return ResolveUnits(style, units, words.Count, lineIndex, allowFallback);
    }

    private static string?[] ResolveUnits(OverlayStyle style, IReadOnlyList<Unit> units, int wordCount,
        int lineIndex, bool allowFallback)
    {
        var result = new string?[wordCount];
        if (!style.SemanticEmojis || units.Count == 0)
        {
            return result;
        }

        var blocked = new bool[units.Count];
        var anyMatched = false;
        var occurrences = new Dictionary<string, int>(StringComparer.Ordinal);
        int NextOccurrence(string key)
        {
            occurrences.TryGetValue(key, out var count);
            occurrences[key] = count + 1;
            return count;
        }

        for (var u = 0; u < units.Count; u++)
        {
            var unit = units[u];
            if (!unit.CjkMultiRune)
            {
                continue;
            }

            var text = unit.Norm;
            var pos = 0;
            while (pos < text.Length)
            {
                (string Match, string Key, string Emoji)? match = null;
                foreach (var entry in SubstringKeys)
                {
                    if (pos + entry.Match.Length <= text.Length &&
                        text.AsSpan(pos, entry.Match.Length).SequenceEqual(entry.Match.AsSpan()))
                    {
                        match = entry;
                        break;
                    }
                }

                if (match is { } found)
                {
                    var endChar = pos + found.Match.Length - 1;
                    var anchorToken = CharTokenAt(unit, endChar);
                    var negated = pos == 0 && u > 0 && IsNegator(units[u - 1].Norm);
                    var occurrence = NextOccurrence(found.Key);
                    if (!negated &&
                        PassesOccurrenceGate(lineIndex, found.Key, occurrence, found.Emoji, style.EmojiDensity))
                    {
                        result[anchorToken] = found.Emoji;
                        anyMatched = true;
                    }
                    blocked[u] = true;
                    pos += found.Match.Length;
                    continue;
                }
                pos++;
            }
        }

        var upos = 0;
        while (upos < units.Count)
        {
            if (blocked[upos])
            {
                upos++;
                continue;
            }

            var matchedLen = 0;
            string? matchedEmoji = null;
            string? matchedKey = null;
            var maxLen = Math.Min(4, units.Count - upos);
            for (var len = maxLen; len >= 2; len--)
            {
                if (RangeBlocked(blocked, upos, len))
                {
                    continue;
                }
                var candidate = JoinUnits(units, upos, len);
                if (Phrases.TryGetValue(candidate, out var emoji))
                {
                    matchedLen = len;
                    matchedEmoji = emoji;
                    matchedKey = candidate;
                    break;
                }
            }

            if (matchedEmoji is null)
            {
                for (var len = maxLen; len >= 2; len--)
                {
                    if (RangeBlocked(blocked, upos, len))
                    {
                        continue;
                    }
                    var parts = new string[len];
                    var valid = true;
                    for (var offset = 0; offset < len; offset++)
                    {
                        var roman = RomanVariantKey(units[upos + offset].Norm);
                        if (roman is null)
                        {
                            valid = false;
                            break;
                        }
                        parts[offset] = roman;
                    }
                    if (!valid)
                    {
                        continue;
                    }
                    var romanKey = string.Join(' ', parts);
                    if (PhraseRoman.TryGetValue(romanKey, out var emoji))
                    {
                        matchedLen = len;
                        matchedEmoji = emoji;
                        matchedKey = romanKey;
                        break;
                    }
                }
            }

            if (matchedEmoji is not null && matchedKey is not null)
            {
                var negated = upos > 0 && IsNegator(units[upos - 1].Norm);
                var occurrence = NextOccurrence(matchedKey);
                if (!negated)
                {
                    var anchor = units[upos + matchedLen - 1];
                    if (PassesOccurrenceGate(lineIndex, matchedKey, occurrence, matchedEmoji, style.EmojiDensity))
                    {
                        result[anchor.LastToken] = matchedEmoji;
                        anyMatched = true;
                    }
                }
                upos += matchedLen;
                continue;
            }

            var single = LookupSingle(units[upos].Norm);
            if (single is { } hit)
            {
                var occurrence = NextOccurrence(hit.Key);
                if (PassesOccurrenceGate(lineIndex, hit.Key, occurrence, hit.Emoji, style.EmojiDensity))
                {
                    result[units[upos].LastToken] = hit.Emoji;
                    anyMatched = true;
                }
            }
            upos++;
        }

        if (!anyMatched && allowFallback)
        {
            ApplyFeelingFallback(style, units, lineIndex, result);
        }

        return result;
    }

    private static bool RangeBlocked(bool[] blocked, int start, int len)
    {
        for (var i = start; i < start + len; i++)
        {
            if (blocked[i])
            {
                return true;
            }
        }
        return false;
    }

    private static void ApplyFeelingFallback(OverlayStyle style, IReadOnlyList<Unit> units,
        int lineIndex, string?[] result)
    {
        var scores = new Dictionary<string, double>(StringComparer.Ordinal);
        var maxContrib = new Dictionary<string, double>(StringComparer.Ordinal);
        var bestAnchor = new Dictionary<string, (int OrigIndex, string HitKey)>(StringComparer.Ordinal);

        void AddContribution(string mood, double weight, int anchorToken, string hitKey, bool negated)
        {
            if (negated)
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
                    return;
                }
            }

            scores[mood] = scores.GetValueOrDefault(mood) + weight;
            if (!maxContrib.TryGetValue(mood, out var prevMax) || weight > prevMax)
            {
                maxContrib[mood] = weight;
                bestAnchor[mood] = (anchorToken, hitKey);
            }
        }

        for (var u = 0; u < units.Count; u++)
        {
            var unit = units[u];
            var negated = u > 0 && IsNegator(units[u - 1].Norm);

            if (unit.CjkMultiRune)
            {
                var text = unit.Norm;
                var pos = 0;
                while (pos < text.Length)
                {
                    (string Key, (string Mood, double Weight) Entry)? match = null;
                    foreach (var entry in MoodSubstringKeys)
                    {
                        if (pos + entry.Key.Length <= text.Length &&
                            text.AsSpan(pos, entry.Key.Length).SequenceEqual(entry.Key.AsSpan()))
                        {
                            match = entry;
                            break;
                        }
                    }

                    if (match is { } moodMatch)
                    {
                        var endChar = pos + moodMatch.Key.Length - 1;
                        var anchorToken = CharTokenAt(unit, endChar);
                        AddContribution(moodMatch.Entry.Mood, moodMatch.Entry.Weight, anchorToken, moodMatch.Key, negated);
                        pos += moodMatch.Key.Length;
                        continue;
                    }
                    pos++;
                }
                continue;
            }

            if (TryLookupStemmed(unit.Norm, MoodLexicon, out var moodEntry, out var hitKey, MoodRoman))
            {
                AddContribution(moodEntry.Mood, moodEntry.Weight, unit.LastToken, hitKey, negated);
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

        var anchor = bestAnchor[winner];
        if (PassesOccurrenceGate(lineIndex, anchor.HitKey, 0, moodEmoji, style.EmojiDensity))
        {
            result[anchor.OrigIndex] = moodEmoji;
        }
    }

    private static string JoinUnits(IReadOnlyList<Unit> units, int start, int len)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < len; i++)
        {
            if (i > 0)
            {
                sb.Append(' ');
            }
            sb.Append(units[start + i].Norm);
        }
        return sb.ToString();
    }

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

    public static float EmojiGap(float wordSize) => Math.Max(2f, wordSize * 0.14f);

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

        var normalized = word.Trim().Normalize(NormalizationForm.FormC);
        var start = 0;
        var end = normalized.Length - 1;
        while (start <= end && IsTrimChar(normalized[start]))
        {
            start++;
        }
        while (end >= start && IsTrimChar(normalized[end]))
        {
            end--;
        }

        return start > end ? string.Empty : normalized.Substring(start, end - start + 1).ToLowerInvariant();
    }

    private static bool IsTrimChar(char c) =>
        char.IsPunctuation(c) || char.IsSymbol(c) || char.IsWhiteSpace(c);
}
