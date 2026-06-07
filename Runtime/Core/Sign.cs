namespace Pixygon.Signs {
    // ── Engine-portable core (no UnityEngine). ──

    /// <summary>
    /// The nine signs — the celestial nonad. Each is ONE entity with two faces: a Veilwalkers
    /// <b>Zodiac</b> (the sign you're born under) and a Dreadwager <b>Covenant</b> (the faction you
    /// pledge to). The enum <b>values match Dreadwager's Covenants enum</b> so its persisted
    /// covenant ids + async-MP server data map 1:1 — <b>APPEND-ONLY, never renumber.</b>
    /// </summary>
    public enum Sign {
        Flame = 0,         // The Firekeeper
        WhiteWhale = 1,    // The Whale
        TwinBrother = 2,   // The Prince (the sun)
        Beast = 3,         // The Beast (the Arra's corrupted god)
        TwinStar = 4,      // The Tower (the White Tower / the pulsar)
        SeaSerpent = 5,    // The Serpent
        TwinGirl = 6,      // The Princess (the moon)
        CrystalGolem = 7,  // The Golem (the planet-memorizing Watcher)
        Sparrow = 8,       // The Sparrow
    }

    /// <summary>The element a sign carries (the universe's five).</summary>
    public enum SignElement { Fire, Earth, Water, Air, Aether }
}
