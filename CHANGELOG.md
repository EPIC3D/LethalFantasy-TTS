# Changelog

## 0.5.5 – 2027-01-01

For LethalFantasy beta 1.0.3 and 1.0.4.

- Fix: no voices after the game was started in another language and switched to English in the settings. The cause
  is in the game (the he/she/they words are missing after the switch), which could also break its own dialogue lines
  with such a word; the plugin now sets them up.
- Fix: in every game language except English, lines with a he/she/they version stayed silent instead of using the
  English voice.
- The mod is now called "Text to Speech" in LF Mod Menu and in the log. Settings and voice packs are not affected.

## 0.5.4 – 2026-12-28

For LethalFantasy beta 1.0.3.

- **Voice only (off by default):** `[Text] HideWhenVoiced` hides the dialogue box while its line is spoken. The text
  still appears when you could not hear the line: no voice file, voice disabled, volume 0, or the speaker out of
  hearing range. Your answer choices stay visible. Also in LF Mod Menu.
- The zip contains `game-versions.txt`, so the LethalFantasy Mod Manager can show which game versions it was tested with.

## 0.5.3 – 2026-12-27

For LethalFantasy beta 1.0.3. Works with Handle With Care 0.10.0 and the coming 0.11.0 (its muffle signal is unchanged).

- Fix: the text could stay half written. When the game interrupted a line (e.g. a growth spurt starting), the box
  stayed open for the voice but the rest of the text never appeared; now it is shown at once. Lines ending with
  icons (e.g. the crystals) could also stop before the end and keep the box open.
- Fix: a line shown twice in a row appeared at once the second time instead of following the voice.
- **Small characters:** when a mod shrinks a character (e.g. Manabound, Handle With Care), her voice carries less
  far, and below natural human size it gets higher and quieter. Giants sound as before. Settings: `SmallVoice`,
  `SmallPitchPerTenth`, `SmallVolumePerTenth` in `[Effects]`, also in LF Mod Menu. No other mod is needed.

## 0.5.2 – 2026-12-20

Tested against LethalFantasy beta 1.0.3 (with Handle With Care and LF Mod Menu).

- New "inside" muffle, separate from the indoor one: when another mod reports that the player is enclosed
  (AppDomain flag `LF.MuffleInside`, e.g. Handle With Care), voices sound deep and dull (low-pass ~500 Hz)
  and switch in and out within a moment. Off together with `IndoorMuffle`.
- **LF Mod Menu** (comes with [RealityCheck](https://github.com/EPIC3D/LethalFantasy-RealityCheck)): with it
  installed, TTS on/off, volume, telepathy on/off and the telepathy size can be changed in game, in the MODS tab of
  the game's settings (saved to `lf-tts.cfg`).
- Telepathy now starts above giantess size **3000 m** (was 1440 m, her normal max size), so her physical
  voice lasts longer. Existing configs keep their value: set `Telepathy.AboveHeight` to 3000 to follow.

## 0.5.1 – 2026-11-27 (bug fixes collected after 0.5.0)

Tested against LethalFantasy beta 1.0.3.

- Docs/config: `ExportLines` writes the export when the **first dialogue line appears in game**, not at
  the main menu (the docs said "start the game once"); the log says where and when at startup.
- The export folder is now `BepInEx/LFTTS-export/` (was `BepInEx/LethalFantasyTTS/`, easy to confuse with
  the plugin folder `BepInEx/plugins/LethalFantasyTTS/`).
- Mouth sync: when the other Twin answers right away (follow-up line), her mouth moves now – before, the
  first speaker's mouth kept moving to the second voice.

- Voices in every game language: the plugin looks in `voices/<language>/` (`hu`, `ja`, `zh`, `es`, `fr`,
  `pt-BR`, `ru`) first and falls back to the English pack, so the characters speak (in English) whatever
  language the game shows. Packs for other languages can be added per folder later. A language the game
  adds in a later version works too: its folder is the game's language name (e.g. `voices/German/`).
- Docs: `THIRD_PARTY_NOTICES.md` lists where every voice comes from (Kokoro reference clips for Akipo, Red
  and Blue – a temporary starting point; Qwen3-TTS for the acting demo and the audiobook narrators).
- Text sync: Japanese and Chinese text is revealed at the game's own (slower) rate, so the text no longer
  stops part-way and jumps to the end when the voice finishes.

## 0.5.0 – first release (pre-release): voice pack player, text follows the voice

Tested against LethalFantasy beta 1.0.3 (English).


- Hold-right-click skip works with voices: holding the skip button no longer resets the skip bar, and
  the voice stops when a dialogue is skipped or closed (`EndDialogue`, or the box closed while still speaking).
- Memory Orb audiobook: the pages you read play `voices/en/STORY/<page key>.ogg` (narrator + character
  voices), stopping when you turn the page or close the orb (`[Story] ReadMemoryOrb`).
- Voice packs have their own license (`LICENSE-VOICES.md`): free for LethalFantasy only, no selling, no use
  in other games or media, cloning/AI training for personal use only.
- `[Mouth] Sync` (default on): the speaker's mouth follows the voice loudness (closed in pauses,
  wider on loud syllables) until the voice ends, instead of the game's random mouth that stops when the
  text is shown; `ShapesPerSecond` sets how often the shape may change.

Voice packs (separate downloads, `LICENSE-VOICES.md`; unzip into the game folder):

- `Voices-Akipo` (3598 lines), `Voices-Red` (1447), `Voices-Blue` (1429) – tech-demo voices (Chatterbox,
  no per-line acting direction), `Voices-All` = all of them plus the audiobook.
- `Voices-MemoryOrb-Audiobook` – the 12 Memory Orb pages: male narrator, the narrator's friend, the Twins
  in their own voices, with the game's own sound effects (footsteps, destruction, growth, rumble, mana).
- `Voices-Akipo-Interactions-Acting-WIP` – optional work-in-progress demo of the acted version (1017 Akipo
  interaction lines, replaces those files in `AKIPO/`; `FilePitch = 0.95` recommended).

- Plugin file renamed to `LFTTS.dll` (remove an old `LethalFantasyTTS.dll` from `BepInEx/plugins`).
- Settings file renamed to `BepInEx/config/lf-tts.cfg` (an existing
  `com.epicopy.copilot.lethalfantasytts.cfg` is copied over on first start).

Also in this release (developed as the unreleased 0.4.0):

- New voice pack layout: `voices/en/<AKIPO|RED|BLUE>/<Weblate KEY>[__he|she|they].ogg` – one folder per
  speaker, file name = the line's translation key, so single lines can be swapped by hand. Older flat
  and hash-named packs still work as fallback.
- Per-character `FilePitch` for the voice files (`[Voice.English.<Character>]`, default 1.0; e.g. 0.95 =
  slightly deeper, recommended for the optional Akipo acting pack).
- Story lines spoken by a character (`StoryDialogue`, e.g. Akipo in the nightgown story) are voiced;
  only real narration (`StoryPoise`) follows `ReadStory`.
- `UseServer` now defaults to **false** (the live Kokoro server is an optional add-on) and `ReadStory`
  to **false** (narration is not voiced). Existing configs keep their values.
- Recommended install: `BepInEx/plugins/LethalFantasyTTS/` with the voice packs in its `voices/` folder.

## 0.3.0 – voice packs, telepathy, atmosphere

Tested against LethalFantasy beta 1.0.2 (English).

- Pre-generated voice packs: lines are looked up by translation key
  (`voices/<lang>/KEY[__Character][__he|she|they].ogg`), falling back to the
  older hash-named packs (`UseVoicePack`, `VoicePackDir`).
- `UseServer`: the live TTS server is only asked for lines missing from the pack
  (and for narration).
- `[Developer] ExportLines`: writes all English lines and dialogue events as
  JSONL for voice pack generation.
- Telepathy: above giantess size 1440 m she speaks inside your head – clear,
  non-positional, with a fade range and an optional ethereal touch (`[Telepathy]`).
- Atmosphere: air absorbs high frequencies over the real distance, so far
  voices become a deep rumble (`Atmosphere`, `AtmosphereLossDb`).
- `DeepenMode` (Physical / Gentle) and `DeepenStrength`; `ReverbAmount`.
- Indoor muffle is now partial: `IndoorStrength` (default 40%), `IndoorCutoff`
  default raised to 2500 Hz. Existing configs keep their old value (1000).
- `[Lines] OverlapMode`: Queue (finish the current line, then say the newest)
  or Cut.
- Red's placeholder voice: softer accent (`af_bella*0.6+af_sarah*0.4`, pitch 1.08).
- Effects are only computed while a line is being spoken.

## 0.2.0 – live TTS prototype

Tested against LethalFantasy beta 1.0.2 (English).

- Local Kokoro-82M TTS server (`server/tts_server.py`, CPU by default).
- Dialogue lines (Normal, Followup, Story) are spoken in-game from the speaker's
  mouth (3D), with placeholder voices for Akipo, Red and Blue.
- Upcoming lines are prefetched and cached, so most lines play without waiting.
- Loudness scales with the giantess' size; distance low-pass, deeper voice and
  open-air reverb/echo as she grows; muffled while the player is under a roof.
- Optional speed-of-sound delay (off by default).
- Pauses with the ESC menu, stops on scene change.

## 0.1.0 – skeleton

- Logs every dialogue line (speaker, type, text).
