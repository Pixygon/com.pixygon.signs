using System.Collections.Generic;

namespace Pixygon.Signs {
    /// <summary>
    /// Canonical data for one sign. The <b>rich</b> lore lives in the Pixygon Codex; this is the
    /// structural data games read at runtime (names, element, a one-line blurb, and what the sign
    /// turns out to be in the endgame). Engine-portable.
    /// </summary>
    public sealed class SignInfo {
        public readonly Sign Sign;
        public readonly string Name;          // the canonical / Zodiac name
        public readonly string CovenantName;  // the Dreadwager Covenant face
        public readonly SignElement Element;
        public readonly string Blurb;         // the zodiac's verbatim one-liner
        public readonly string MapsTo;        // the endgame entity it is revealed to be (or null)

        public SignInfo(Sign sign, string name, string covenant, SignElement element, string blurb, string mapsTo = null) {
            Sign = sign; Name = name; CovenantName = covenant; Element = element; Blurb = blurb; MapsTo = mapsTo;
        }
    }

    /// <summary>The nine signs, baked in as canonical data (code-defined, engine-portable). Both the
    /// Veilwalkers zodiac UI and the Dreadwager covenant system can read from here.</summary>
    public static class SignTable {
        public static readonly IReadOnlyList<SignInfo> All = new List<SignInfo> {
            new SignInfo(Sign.WhiteWhale,   "The Whale",      "WhiteWhale",   SignElement.Aether,
                "A giant of the ocean. Calm, controlled, and the foundation which everything rests on.",
                "The White Whale — the foundation the Firekeeper must break to restart the world."),
            new SignInfo(Sign.SeaSerpent,   "The Serpent",    "SeaSerpent",   SignElement.Water,
                "Coiling at the depths, with cunning agility, it shapes what is to come."),
            new SignInfo(Sign.TwinBrother,  "The Prince",     "TwinBrother",  SignElement.Fire,
                "The warmth of the sun belongs to The Prince, while he goes out into the world after his moon.",
                "The sun — brother of the Princess."),
            new SignInfo(Sign.CrystalGolem, "The Golem",      "CrystalGolem", SignElement.Earth,
                "In caves of crystals The Golem dreams. The truth is his, and so his protection.",
                "The Crystal Golem — the Watcher that memorizes the planet."),
            new SignInfo(Sign.Beast,        "The Beast",      "Beast",        SignElement.Earth,
                "Storming through the cursed forests of Dread. The Beast is its master, and neither sun nor moon is safe from it.",
                "The Arra's god, corrupted by the Ydrast (Dreadwager's caged beast / Hunted's hunter)."),
            new SignInfo(Sign.TwinGirl,     "The Princess",   "TwinGirl",     SignElement.Air,
                "The moon so bright and pure, but its light so fragile. That is for The Princess to command while she escapes forever.",
                "The moon — sister of the Prince."),
            new SignInfo(Sign.TwinStar,     "The Tower",      "TwinStar",     SignElement.Aether,
                "A massive tower guides them all. The journey's end is so close, and it will all crumble.",
                "The White Tower / the Twin Star — the shaft down to the pulsar at the world's core."),
            new SignInfo(Sign.Sparrow,      "The Sparrow",    "Sparrow",      SignElement.Air,
                "The Sparrow, tiny and insignificant, is the symbol of hope, as it guides those who keep the light to the final temple."),
            new SignInfo(Sign.Flame,        "The Firekeeper", "Flame",        SignElement.Fire,
                "Protect the dying light with all means possible. Nothing else matters, ruin the world if necessary. The light is all.",
                "The Firekeeper — restarts the world (the second apocalypse → the MMO)."),
        };

        private static Dictionary<Sign, SignInfo> _byId;

        public static SignInfo Get(Sign sign) {
            Build();
            return _byId.TryGetValue(sign, out var i) ? i : null;
        }

        public static SignInfo Get(int signId) => Get((Sign)signId);

        private static void Build() {
            if (_byId != null) return;
            _byId = new Dictionary<Sign, SignInfo>();
            foreach (var i in All) _byId[i.Sign] = i;
        }
    }
}
