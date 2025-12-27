using NeoModLoader.api;
using UnityEngine;

namespace WW1Mod
{
    public class Main : Mod
    {
        public override void OnInitialize()
        {
            Debug.Log("[WW1Mod] Initializing...");

            WW1Traits.Register();
            TrenchSystem.Init();
            ShellShockSystem.Init();

            Debug.Log("[WW1Mod] Loaded successfully");
        }
    }
}
