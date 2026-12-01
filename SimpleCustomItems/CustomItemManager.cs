using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SimpleCustomItems
{
    public static class CustomItemManager
    {
        public static Dictionary<string, CustomItemRef> customItems { get; private set; } = new();
        public static Dictionary<string, CustomItemPack> customItemPacks { get; private set; } = new();
        public static CustomItemPack[] LoadPacksInDirectory(string directoryPath)
        {
            var subdirectories = Directory.GetDirectories(directoryPath);
            CustomItemPack[] packs = new CustomItemPack[subdirectories.Length];
            for (int i = 0; i < subdirectories.Length; i++)
            {
                try
                {
                    var pack = LoadPackInDirectory(subdirectories[i]);
                    packs.SetValue(pack, i);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error loading Custom Item Pack at \"{subdirectories[i]}\": {ex}");
                }
            }
            return packs;
        }

        public static CustomItemPack LoadPackInDirectory(string directoryPath)
        {
            try
            {
                var pack = new CustomItemPack(directoryPath);
                customItemPacks.Add(pack.id, pack);
                foreach (var item in pack.items)
                {
                    customItems.Add(item.Key, item.Value);
                }
                Plugin.Logger.LogInfo($"Loaded custom item pack: {pack.packName} by {pack.packAuthor}");
                foreach (var item in pack.items)
                {
                    Plugin.Logger.LogInfo($"Loaded custom item: {item.Value.itemName} with ID: {item.Key} from {pack.packName} by {pack.packAuthor}");
                }
                foreach (var assembly in pack.assemblies)
                {
                    Plugin.Logger.LogInfo($"Loaded assembly: {assembly.FullName} from {pack.packName} by {pack.packAuthor}");
                }
                foreach (var assetBundle in pack.assetBundles)
                {
                    Plugin.Logger.LogInfo($"Loaded asset bundle: {assetBundle.name} from {pack.packName} by {pack.packAuthor}");
                }
                return pack;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error loading Custom Item Pack at \"{directoryPath}\": {ex}");
                return null;
            }
        }

        public static void SpawnCustomItem(string itemId, Vector3 pos, Quaternion rot, Action<GameObject> onDone = null)
        {
            var item = customItems[itemId];
            if (item.spawnAtPos) pos = item.customSpawnPos;
            NetworkPrefab.SpawnNetworkPrefab(
                item.prefab,
                behaviour => onDone?.Invoke(behaviour == null ? null : behaviour.gameObject),
                position: pos,
                rotation: rot,
                owner: null,
                bUseChunkSystem: true,
                bSendTransform: true,
                bCheckChunk: true);
        }

        public static bool TryGetSpawnPose(out Vector3 position, out float yaw)
        {
            position = Vector3.zero;
            yaw = 0f;

            var player = GameInstance.Instance.GetFirstLocalPlayerController();
            if (player) return false;
            var character = player.GetPlayerCharacter();
            if (character == null) return false;

            var forward = character.GetPlayerForward();
            position = character.GetPlayerPosition() + forward;
            yaw = Quaternion.LookRotation(new Vector3(forward.x, 0f, forward.z).sqrMagnitude > 0.0001f ? new Vector3(forward.x, 0f, forward.z) : Vector3.forward).eulerAngles.y;
            return true;
        }

    }
}
