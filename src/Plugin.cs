using System.IO;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace BsgCustomCharacters
{
    [BepInPlugin(Guid, "BSG Custom Characters", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "dev.bsgsh.customcharacters";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            string folder = Path.Combine(Path.GetDirectoryName(Info.Location), "characters");
            Directory.CreateDirectory(folder);
            CharacterLibrary.Load(folder);
            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
            Log.LogInfo($"{CharacterLibrary.All.Count} custom characters loaded from {folder}");
        }
    }
}
