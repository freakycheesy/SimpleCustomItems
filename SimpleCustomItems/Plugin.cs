using BepInEx;
using BepInEx.Logging;
using System;
using System.IO;
using UnityEngine;

namespace SimpleCustomItems
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger;
        public static bool disableSimpleCustomItemsGUI = false;
        private void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;
            Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CustomItems");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            var packs = CustomItemManager.LoadPacksInDirectory(path);
        }
        void Update()
        {
            if (disableSimpleCustomItemsGUI)
            {
                isSpawnMenuOpen = false;
            }
            else
            {
                if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.Q))
                {
                    isSpawnMenuOpen = !isSpawnMenuOpen;
                }
            }       
        }
        private bool isSpawnMenuOpen = false;
        private Vector2 scrollPosition = Vector2.zero;
        void OnGUI()
        {
            if (disableSimpleCustomItemsGUI) return;
            if (!isSpawnMenuOpen) return;
            //scrollPosition = GUILayout.BeginScrollView(scrollPosition, true, true);
            GUILayout.BeginHorizontal();
            foreach(var customItem in CustomItemManager.customItems)
            {
                // Display custom items in the GUI
                GUILayout.BeginVertical();
                if(customItem.Value.itemSprite == null)
                {
                    if (GUILayout.Button("No icon"))
                    {
                        CustomItemManager.SpawnCustomItem(customItem.Key, Vector3.zero, Quaternion.identity, null);
                    }
                }
                else
                {
                    if (GUILayout.Button(customItem.Value.itemSprite.texture))
                    {
                        CustomItemManager.SpawnCustomItem(customItem.Key, Vector3.zero, Quaternion.identity, null);
                    }
                }
                   
                GUILayout.Box(customItem.Value.itemName);
                GUILayout.Box(customItem.Value.itemDescription);
                GUILayout.Box($"Item ID: {customItem.Key}");
                GUILayout.EndVertical();
            }
            GUILayout.EndHorizontal();
            //GUILayout.EndScrollView();
        }
    }
}
