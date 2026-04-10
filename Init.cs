using Modding;
using System.Collections.Generic;
using UnityEngine;

namespace RadianceRush
{
    public class RadianceRush : Mod
    {
        internal static RadianceRush Instance;
        internal static readonly Dictionary<string, GameObject> PreloadedObjects = new Dictionary<string, GameObject>();

        public RadianceRush() : base("Radiance Rush") { }
        public override string GetVersion() => "0.1.0";

        public override List<(string, string)> GetPreloadNames() => new List<(string, string)>
        {
            ("GG_Workshop", "GG_Statue_Hornet/Inspect"),
        };

        public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
        {
            Instance = this;
            PreloadedObjects["Inspect"] = preloadedObjects["GG_Workshop"]["GG_Statue_Hornet/Inspect"];

            ModHooks.AfterSavegameLoadHook += OnSaveLoad;
            ModHooks.NewGameHook += AddRushManager;
        }

        private void OnSaveLoad(SaveGameData _) => AddRushManager();

        private static void AddRushManager()
        {
            // rushStage siempre empieza en 0 al nueva run
            if (GameManager.instance.gameObject.GetComponent<RushManager>() == null)
                GameManager.instance.gameObject.AddComponent<RushManager>();
        }
    }
}