using HawkNetworking;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace SimpleCustomItems
{
    public class CustomItemPack
    {
        public string id => packName + "." + packAuthor;
        public string path;
        public string packName;
        public string packAuthor;
        public Dictionary<string, CustomItemRef> items = new();
        public List<AssetBundle> assetBundles = new();
        public List<Assembly> assemblies = new();

        public CustomItemPack(string path)
        {
            this.path = path;

            var jsonPath = $"{path}/data.json";
            var json = File.ReadAllText(jsonPath);
            var data = JsonUtility.FromJson<CustomItems.CustomItemPackData>(json);

            packName = data.name;
            packAuthor = data.author;

            if (!string.IsNullOrEmpty(data.assemblyPath))
            {
                var assemblyPath = $"{path}/{data.assemblyPath}";
                if (!File.Exists(assemblyPath)) return; 
                assemblies.Add(Assembly.LoadFile(Path.GetFullPath(assemblyPath)));
            }

            if (data.assemblyPaths != null)
            {
                foreach (var assemblyPath in data.assemblyPaths)
                {
                    if (string.IsNullOrEmpty(data.assemblyPath)) continue;
                    var fullPath = $"{path}/{assemblyPath}";
                    if (!File.Exists(assemblyPath)) return;
                    assemblies.Add(Assembly.LoadFile(fullPath));
                }
            }


            if (!string.IsNullOrEmpty(data.assetPath))
            {
                var assetPath = $"{path}/{data.assetPath}";
                if (!File.Exists(assetPath)) return;
                var bundle = AssetBundle.LoadFromFile(assetPath);
                assetBundles.Add(bundle);

                foreach (var obj in bundle.LoadAllAssets<GameObject>())
                {
                    if (obj.TryGetComponent<CustomItems.CustomItem>(out var item))
                    {
                        var customItem = new CustomItemRef(this, item);
                        items.Add(customItem.id, customItem);
                    }
                }
                foreach (var item in bundle.LoadAllAssets<CustomItems.Unity.CustomItem>())
                {
                    var customItem = new CustomItemRef(this, item);
                    items.Add(customItem.id, customItem);
                }
            }

            if (data.assetPaths != null)
            {
                foreach (var assetPath in data.assetPaths)
                {
                    if (string.IsNullOrEmpty(assetPath)) continue;
                    var fullPath = $"{path}/{assetPath}";
                    var bundle = AssetBundle.LoadFromFile(fullPath);
                    assetBundles.Add(bundle);

                    foreach (var obj in bundle.LoadAllAssets<GameObject>())
                    {
                        if (obj.TryGetComponent<CustomItems.CustomItem>(out var item))
                        {
                            var customItem = new CustomItemRef(this, item);
                            items.Add(customItem.id, customItem);
                        }
                    }
                    foreach (var item in bundle.LoadAllAssets<CustomItems.Unity.CustomItem>())
                    {
                        var customItem = new CustomItemRef(this, item);
                        items.Add(customItem.id, customItem);
                    }
                }
            }


            foreach (var item in items)
            {
                HawkNetworkManager.DefaultInstance.RegisterPrefab(item.Value.prefab.GetComponent<HawkNetworkBehaviour>());
            }
        }
    }
}
