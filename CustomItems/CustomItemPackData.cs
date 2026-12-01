using System;

namespace CustomItems
{
    [Serializable]
    public struct CustomItemPackData
    {
        public string name;
        public string author;
        public string assetPath;
        public string[] assetPaths;
        public string assemblyPath;
        public string[] assemblyPaths;
    }
}
