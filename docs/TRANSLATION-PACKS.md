# Community translation packs (format 1)

This is a contributor path for translating native game text and fonts without a
fork of the C runtime. It does **not** include a finished Spanish translation,
translate the Companion interface, or load arbitrary translated ROMs/IPS/BPS files.
Those ROM hacks can change game code that this native port does not execute.

## Players

1. Set up the edition required by the translation using your own clean USA ROM.
2. Obtain the author's `.ebtranslation.json` file. On Windows open **Mods & saves →
   Import / select translation**; on Linux, macOS or Android use **Game & setup →
   Import / select translation**.
3. Play normally. The selected translation persists after restarting Companion.
   Re-importing the same file selects it again without resetting its saves.
4. To return, select **Original** or **Redux** from the game selection page.

Translations have their own content-hash save folders. Existing Original/Redux
saves are not moved or rewritten. Back up and explicitly import a normal phone
save if the translation author has confirmed compatibility. Quick saves are not
portable between packs. Story Shuffle and RetroAchievements are unavailable for
translated packs.

A package targets **one exact base pack hash**, not every release of an edition.
If an update changes that base, the author must rebuild the translation against
the new data. A mismatch is rejected rather than silently applying it elsewhere.
Only install packs from authors you trust: validation checks structure and hashes,
not the correctness of every translated script or the author's licensing rights.

## Authors

Download/clone this repository's source to get `scripts/translation_pack.py` and
`Companion/translation-assets.json`; keep their relative directory structure.
Python 3 (standard library only) is sufficient for the supplied tool. Work on
copies of your privately generated `assets.pak`. Never distribute a ROM or a full
asset pack. Share the delta manifest and your own licensed source material.

Format 1 supports the allowlisted assets in
[`translation-assets.json`](https://github.com/rages4calm/earthbound-companion/blob/main/Companion/translation-assets.json): dialogue, inline
text, selected interface text tables, and native fonts. Asset IDs, offsets and
lengths must stay unchanged. This protects the native address layout; it does not
prove that an arbitrary binary edit preserved script logic.

### A small text translation

Start with one line in a scene you can easily revisit. Search for its exact
English text to produce an editable UTF-8 JSON file:

```sh
python scripts/translation_pack.py find --base assets.pak --text "Hello" --output spanish.json
```

This lists every candidate occurrence, using **asset-relative** offsets. It does
not identify the speaker or automatically parse every control-code boundary.
Keep the occurrence(s) you actually want to change; longer, distinctive phrases
reduce ambiguous matches. Search does not match across embedded control codes.
`Translation` initially equals `Source`, so untouched entries keep their text.
Edit `Translation`, keeping `Source`, `Asset` and `Offset` unchanged. For example:

```json
{
  "Text": [
    {
      "Asset": "dialogue/dialogue.bin",
      "Offset": 12345,
      "Source": "Hello",
      "Translation": "Hola"
    }
  ],
  "Glyphs": {},
  "Fonts": {}
}
```

```sh
python scripts/translation_pack.py edit --base assets.pak --edits spanish.json --output spanish-private.pak
python scripts/translation_pack.py create --base assets.pak --translated spanish-private.pak --name "Community Spanish" --language es --edition earthbound-usa --output spanish.ebtranslation.json
```

For Redux use `--edition maternalbound-redux-897d0083` and its exact base pack.
That edition name did not change with the 1.0.46 Redux update, but the base pack did:
a pack made for the earlier Redux keeps working with the earlier data, which the
update keeps, and must be rebuilt to use the new story text.
Keep your private inputs/outputs outside the public checkout, substituting their
paths in these commands. The tool refuses to overwrite an existing output.
`Source` must match the encoded
bytes exactly; the helper pads a shorter translation with spaces and rejects a
longer one. It never relocates script addresses or inserts control codes. Inspect
the original script to choose a **literal**, not an instruction argument that
happens to have the same byte values. Test padding, pauses and line wrapping in
game. The first version deliberately does not provide an automatic ROM-hack
converter, script relocation, RTL shaping or a visual text editor.

### Accents and font work

Ordinary printable ASCII uses EarthBound's byte encoding (`ASCII + 0x30`). UTF-8
in the author file is not automatically a game font. For accented letters supply
`Glyphs`, mapping each character to its encoded game byte, and matching native
font glyph/width assets via `Fonts`, for example:

```json
{
  "Glyphs": { "ñ": 175 },
  "Fonts": {
    "US/fonts/main.gfx": "fonts/main.gfx",
    "US/fonts/main.bin": "fonts/main.bin"
  },
  "Text": []
}
```

Use `extract` to obtain the font data for your edition, for example:

```sh
python scripts/translation_pack.py extract --base assets.pak --asset US/fonts/main.gfx --output main.gfx
python scripts/translation_pack.py extract --base assets.pak --asset US/fonts/main.bin --output main.bin
```

175 is an **example encoded byte**, not a built-in ñ mapping. The glyph index is
`encoded byte - 80`, so that example uses slot 95. Original has 96 glyphs per font;
the supported Redux pack has 128. The helper rejects slots outside the base
edition's fonts. Choose and draw a suitable
slot, update its width, and check every font that uses it (main, battle, Saturn,
etc.). Font files retain their original native dimensions/length. Test that
replacing a slot does not damage existing punctuation or names. The tool reports
unmapped Unicode rather than silently dropping accents. No art editor is bundled.

Authors with existing native data tooling may supply an edited private pack
directly to `create`; all changes must still be within the allowlist and preserve
the index/layout/lengths. Keep bytecode, control-flow targets and Redux metadata
intact. Full text-bank relocation and item/enemy name-table translation are not
part of format 1.

## Manifest and installation

The JSON contains `Format`, `Name`, `Language`, `Edition`, `BaseSha256`,
`ResultSha256`, and ordered `Edits`. Each edit has `Asset`, `Offset`,
`BeforeSha256` and base64 `Data`; replacement length equals source length.
Only changed bytes are emitted by the author tool. The importer rejects wrong
bases, unsupported assets, out-of-range/overlapping edits and output hash failures.
The JSON is limited to 16 MiB. It never executes package scripts or downloads code.

Generated data lives at `UserData/Translations/<result hash>/assets.pak`; saves
use the existing `UserData/ContentProfiles/<hash>/Game` mechanism. Existing packs
stay untouched. RecompLauncher's manifest already preserves `UserData` on all
supported desktop platforms; its startup programs and updater ownership do not
change. Translation selection uses the existing launcher rather than a new EXE.

Before sharing, test a new game, menus, battles, substitutions (names/items),
accents and overflow on each supported platform. Exact hashes establish which
data was used, not that an entire translated playthrough is correct.

## Sharing and troubleshooting

Share only `your-language.ebtranslation.json`, a README naming the required
edition/release, credits/permission for any supplied fonts or translations, and
your tested scenes/platforms. Label unfinished translations as partial. The
private `*-private.pak` is **not** the download to publish.

| Message or symptom | What to check |
|---|---|
| Different base pack | Author and player must use the same edition and exact base data; rebuild the delta after base-data updates. |
| Source text does not match | Use the offset from `find` for this exact pack; preserve punctuation/case. |
| Translation exceeds this literal span | Shorten the text for format 1. Do not delete instructions or shift the rest of the file. |
| No font encoding | Add a glyph mapping **and** matching glyph art/width data; JSON being UTF-8 is not enough. |
| Text looks unchanged | Confirm the imported pack is selected, the right occurrence was edited, and the current scene uses that text asset. |
| Accents look wrong | Check the scene's font family and encoded glyph slot, including battle/Saturn variants. |
| Old save is missing | Each translated content hash intentionally has separate saves. Return to its old pack to access them, or explicitly transfer a compatible phone save. |

After a translation revision, do not assume quick saves work or move them
automatically. Keep the old translation file available to players. When reporting
a translation problem, include the manifest's base/result hashes, edition,
platform, scene, and a screenshot; do not attach ROMs or full asset packs.
