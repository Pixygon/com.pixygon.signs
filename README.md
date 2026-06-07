# Pixygon — Signs

The **nine signs** — the celestial nonad — as one shared data source. Each sign is a
single entity with two faces: a Veilwalkers **Zodiac** (the sign you're born under)
and a Dreadwager **Covenant** (the faction you pledge to).

## Why it's shaped this way

- **Engine-portable core.** `Pixygon.Signs.Core` (`noEngineReferences`) holds the
  `Sign` enum + the baked-in canonical data (`SignTable`) — pure C#, available
  everywhere with no assets.
- **The `Sign` enum values match Dreadwager's `Covenants` enum** (Flame=0, WhiteWhale=1,
  TwinBrother=2, Beast=3, TwinStar=4, SeaSerpent=5, TwinGirl=6, CrystalGolem=7,
  Sparrow=8), so its persisted covenant ids + async-MP server data map **1:1**.
  Append-only.
- **Thin Unity adapter.** `SignDefinition : IdObject` (icon + Codex link) +
  `SignCatalog` (the art layer). The rich lore lives in the **Codex**.

## The nine (canonical)

| `Sign` | Zodiac face | Covenant face | Element | Is revealed to be… |
|---|---|---|---|---|
| WhiteWhale | The Whale | WhiteWhale | Aether | the foundation (Firekeeper's final foe) |
| SeaSerpent | The Serpent | SeaSerpent | Water | — |
| TwinBrother | The Prince | TwinBrother | Fire | the sun |
| CrystalGolem | The Golem | CrystalGolem | Earth | the planet-memorizing Watcher |
| Beast | The Beast | Beast | Earth | the Arra's corrupted god |
| TwinGirl | The Princess | TwinGirl | Air | the moon |
| TwinStar | The Tower | TwinStar | Aether | the White Tower / the pulsar |
| Sparrow | The Sparrow | Sparrow | Air | — |
| Flame | The Firekeeper | Flame | Fire | restarts the world (→ the MMO) |

## Dependencies

`com.pixygon.idsystem`.

## Usage

```csharp
SignInfo s = SignTable.Get(Sign.Beast);     // canonical data, no assets needed
s.Name;      // "The Beast"
s.Element;   // Earth
s.Blurb;     // the verbatim zodiac line
// covenant systems persist (int)Sign — same id as Dreadwager's Covenants enum
```

## Status

`0.1.0`. Canonical data is complete (the nine, code-defined). **Next:** author the
`SignDefinition` icon assets per game; wire Veilwalkers' `ZodiacSet` and Dreadwager's
`CovenantCatalog` to read `Sign`/`SignTable`; deep-link each sign to its Codex entry.
