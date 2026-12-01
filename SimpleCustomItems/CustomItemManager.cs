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
            int i = 0;
            foreach (var subdirectory in subdirectories)
            {
                var pack = new CustomItemPack(subdirectory);
                customItemPacks.Add(pack.id, pack);
                foreach (var item in pack.items)
                {
                    customItems.Add(item.Key, item.Value);
                }
                packs.SetValue(pack, i);
                i++;
            }
            return packs;
        }

        public static CustomItemPack LoadPackInDirectory(string directoryPath)
        {
            var pack = new CustomItemPack(directoryPath);
            customItemPacks.Add(pack.id, pack);
            foreach (var item in pack.items)
            {
                customItems.Add(item.Key, item.Value);
            }
            return pack;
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
