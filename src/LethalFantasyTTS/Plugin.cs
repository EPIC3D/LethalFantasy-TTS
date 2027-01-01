using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LethalFantasyTTS
{
    [BepInPlugin(Guid, "Text to Speech", "0.5.5")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "com.epicopy.claude.lethalfantasytts";
        private const string LegacyCfg = "com.epicopy.copilot.lethalfantasytts.cfg"; // pre-0.5.0 config name

        internal static ManualLogSource Log;
        internal static Settings Cfg;

        /// <summary>Shown and editable in game by LF Mod Menu (our settings live in lf-tts.cfg, not in the BepInEx
        /// Config). Numbers need an AcceptableValueRange there to get a slider.</summary>
        public static System.Collections.Generic.IEnumerable<ConfigEntryBase> ModMenuEntries =>
            Cfg == null ? new ConfigEntryBase[0]
                        : new ConfigEntryBase[] { Cfg.Enabled, Cfg.Volume, Cfg.HideTextWhenVoiced, Cfg.Telepathy, Cfg.TelepathyAboveHeight,
                                                  Cfg.SmallVoice, Cfg.SmallPitchPerTenth, Cfg.SmallVolumePerTenth };
        private Harmony _harmony;

        /// <summary>Short config name BepInEx/config/lf-tts.cfg instead of the GUID-based one; the GUID stays the
        /// same. An existing GUID-named config is copied over once, so players keep their settings.</summary>
        private static ConfigFile OpenConfig()
        {
            string path = System.IO.Path.Combine(Paths.ConfigPath, "lf-tts.cfg");
            string old = System.IO.Path.Combine(Paths.ConfigPath, LegacyCfg);
            if (!System.IO.File.Exists(path) && System.IO.File.Exists(old))
                System.IO.File.Copy(old, path);
            return new ConfigFile(path, true);
        }

        private void Awake()
        {
            Log = Logger;
            Cfg = new Settings(OpenConfig());

            SceneManager.activeSceneChanged += (_, __) =>
            {
                if (SpeechPlayer.Instance != null) SpeechPlayer.Instance.Stop();
            };

            _harmony = new Harmony(Guid);
            _harmony.PatchAll(typeof(Plugin).Assembly);
            Log.LogInfo("LethalFantasy TTS loaded; server " + Cfg.ServerUrl.Value);
            if (Cfg.ExportLines.Value)
                Log.LogInfo("[TTS] ExportLines is on: the export is written to "
                    + System.IO.Path.Combine(Paths.BepInExRootPath, "LFTTS-export")
                    + " when the first dialogue line appears in game.");
        }

        private static bool _exported;

        /// <summary>Runs once, from the first dialogue line (the plugin's own Start() never runs in this game).</summary>
        internal static void ExportOnce()
        {
            if (_exported || !Cfg.ExportLines.Value) return;
            _exported = true;
            try
            {
                string path = System.IO.Path.Combine(Paths.BepInExRootPath, "LFTTS-export", "english_lines.jsonl");
                Log.LogInfo("[TTS] exported " + LineExporter.Export(path));
            }
            catch (System.Exception e)
            {
                Log.LogError("[TTS] export failed: " + e);
            }
        }
    }

    // DialogueManager.SetupNextString runs once per displayed line and leaves the
    // final localized text in nextText and the speaker in nextCharacter.
    [HarmonyPatch(typeof(DialogueManager), "SetupNextString")]
    internal static class DialogueCapture
    {
        private static readonly Regex RichTextTags = new Regex("<[^>]+>", RegexOptions.Compiled);

        [HarmonyPostfix]
        private static void Postfix(DialogueManager __instance)
        {
            // Never let a plugin error break the game's own dialogue.
            Plugin.ExportOnce();
            try { Capture(__instance); }
            catch (System.Exception e) { Plugin.Log.LogError("[TTS] capture failed: " + e); }
        }

        private static void Capture(DialogueManager __instance)
        {
            if (__instance == null || string.IsNullOrWhiteSpace(__instance.nextText))
                return;

            string text = RichTextTags.Replace(__instance.nextText, string.Empty).Trim();
            DialogueType type = __instance.lastExpression.type;
            CharacterType character = __instance.nextCharacter;
            Plugin.Log.LogInfo("[Dialogue] " + character + " (" + type + ", " +
                Localization.SelectedLanguage + "): " + text);

            if (text.Length > 0)
                SpeechPlayer.Ensure().Speak(character, type, text, __instance.lastExpression.text);

            // Synthesize the queued next lines now so they are ready when shown.
            // (Same text pipeline as SetupNextString, minus the rare affection-title format.)
            if (__instance.textSequence != null)
            {
                foreach (var next in __instance.textSequence)
                {
                    string t = Localization.AddIdentity(Localization.GetString(next.text));
                    SpeechPlayer.Prefetch(next.character, next.type,
                        RichTextTags.Replace(t ?? string.Empty, string.Empty).Trim(), next.text);
                }
            }
        }
    }

    // Game bug (1.0.3, 1.0.4): the English he/she/they words are only set up while the language is English, so after
    // starting in another language and switching to English, every line containing {they} throws inside
    // SetupNextString (before our postfix runs). Applying the player's own setting again sets them up.
    [HarmonyPatch(typeof(Localization), nameof(Localization.SetLanguage))]
    internal static class LanguageSwitch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            try { Localization.SetIdentity(Localization.SelectedIdentity); }
            catch (System.Exception ex) { Plugin.Log.LogError("[TTS] language switch: " + ex); }
        }
    }

    // Memory Orb: UpdateDialogue runs when the orb opens and on every page turn (keys[index] = page key).
    [HarmonyPatch(typeof(MemoryManager), "UpdateDialogue")]
    internal static class MemoryPage
    {
        private static readonly System.Reflection.FieldInfo KeysField = AccessTools.Field(typeof(MemoryManager), "keys");

        [HarmonyPostfix]
        private static void Postfix(MemoryManager __instance)
        {
            try
            {
                var keys = KeysField?.GetValue(__instance) as string[];
                if (keys == null || __instance.index < 0 || __instance.index >= keys.Length) return;
                SpeechPlayer.Ensure().PlayStory(keys[__instance.index]);
            }
            catch (System.Exception ex) { Plugin.Log.LogError("[TTS] Memory Orb page: " + ex); }
        }
    }

    // EndDialogue clears the whole queue and closes the box at once – this is what "hold right click to
    // skip" (and the end of a scripted scene) does, so the voice must stop too.
    [HarmonyPatch(typeof(DialogueManager), nameof(DialogueManager.EndDialogue))]
    internal static class DialogueEnd
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            try
            {
                var p = SpeechPlayer.Instance;
                if (p != null) p.Stop();
            }
            catch (System.Exception ex) { Plugin.Log.LogError("[TTS] EndDialogue: " + ex); }
        }
    }

    // Diagnostics only: the game may call this mid-sequence, so it does not stop speech (yet).
    [HarmonyPatch(typeof(DialogueManager), nameof(DialogueManager.InterruptCurrentDialogue), new System.Type[0])]
    internal static class DialogueInterrupt
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            if (Plugin.Cfg.DebugLog.Value) Plugin.Log.LogInfo("[TTS] InterruptCurrentDialogue");
        }
    }
}
