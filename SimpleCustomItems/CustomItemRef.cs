using System;
using UnityEngine;

namespace SimpleCustomItems
{
    [Serializable]
    public struct CustomItemRef
    {
        public string id { get; private set; }
        public string itemName;

        public string itemDescription;

        public Sprite itemSprite;

        public bool spawnAtPos;

        public Vector3 customSpawnPos;

        public GameObject prefab;

        public CustomItemRef(CustomItemPack pack, CustomItems.CustomItem customItem)
        {
            this.id = pack.packName + "." + customItem.itemName;
            this.itemName = customItem.itemName;
            this.itemDescription = customItem.itemDescription;
            this.itemSprite = customItem.itemSprite;
            this.spawnAtPos = customItem.spawnAtPos;
            this.customSpawnPos = customItem.customSpawnPos;
            this.prefab = customItem.gameObject;
        }

        public CustomItemRef(CustomItemPack pack, CustomItems.Unity.CustomItem customItem)
        {
            this.id = pack.packName + "." + customItem.itemName;
            this.itemName = customItem.itemName;
            this.itemDescription = customItem.itemDescription;
            this.itemSprite = customItem.itemSprite;
            this.spawnAtPos = customItem.spawnAtPos;
            this.customSpawnPos = customItem.customSpawnPos;
            this.prefab = customItem.prefab;
        }
    }
}
