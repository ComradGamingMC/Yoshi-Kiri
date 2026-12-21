using UnityEngine;
using UnityEditor;
using VRC.SDK3.Avatars.Components;
using Hirabiki.AV3.Works.VRCLens;

namespace Hirabiki.AV3.Works.ExposurePlus
{
    public class VRCLMenuEntry : ScriptableObject
    {
        static string RootPath { get; set; }
        static string PrefabPath => $"{RootPath}/Prefabs";

        [MenuItem("Hirabiki/VRCLens/Add To Scene")]
        static void UseModularAvatar()
        {
            var instance = CreateInstance<VRCLMenuEntry>(); // There's got to be a better way... vvv
            instance.InstantiateVRCLens();
        }

        void InstantiateVRCLens()
        {
            RootPath = GetParentDirectory(AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(this)), 1); // Can't be static... ^^^

            var vrclInstance = FindObjectsByType<VRCLensSetup>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if(vrclInstance.Length > 0) return;

            var inst = Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/VRCLens.prefab"));
            inst.name = inst.name.Substring(0, inst.name.Length - 7); // Remove (clone) string (HACKY...)
            Selection.activeObject = inst;
        }

        private static string GetParentDirectory(string path, int levels = 1)
        {
            string[] file = path.Split('/');
            int last = file.Length - 1;

            int sumLength = 0;
            for(int i = last; i > last - levels - 1; i--)
            {
                sumLength += file[i].Length + 1;
            }

            return path.Substring(0, path.Length - sumLength);
        }
    }
}