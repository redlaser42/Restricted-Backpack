using BepInEx;
using UnityEngine;

namespace RestrictedBackpack
{
    [BepInPlugin("redlaser42.RestrictedBackpack", "Restricted Backpack", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            new ItemsPanelShow_Patch().Enable();
        }
    }   
}
