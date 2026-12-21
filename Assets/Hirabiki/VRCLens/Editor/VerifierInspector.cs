using UnityEngine;
using UnityEditor;

namespace Hirabiki.AV3.Works.VRCLens
{
    [CustomEditor(typeof(VRCLensVerifier))]
    public class VerifierInspector : Editor
    {
        public enum ErrorType { LegacySDK, CreatorCompanion, WrongSDK, OlderUnity, TooNewUnity };

        private readonly string UNITY_VERSION_LEGACY = "2019.4.31f1";
        private readonly string UNITY_VERSION = "2022.3.22f1";

        public override void OnInspectorGUI()
        {
            ErrorType errorType = ErrorType.LegacySDK;
            if(!IsVRCSDK3())
            {
                EditorGUILayout.HelpBox("Unable to verify the installation of VRChat SDK.", MessageType.Error);
                errorType = ErrorType.WrongSDK;
            } else if(IsLegacyUnity())
            {
                EditorGUILayout.HelpBox($"This version was made for Unity {UNITY_VERSION}\nBut should work for {UNITY_VERSION_LEGACY}.", MessageType.Info);
                errorType = ErrorType.OlderUnity;
            } else if(CompareUnity() < 0)
            {
                EditorGUILayout.HelpBox($"This version was made for Unity {UNITY_VERSION}\nIf there are issues, first update to that version.", MessageType.Info);
                errorType = ErrorType.OlderUnity;
            } else if(CompareUnity() > 0)
            {
                EditorGUILayout.HelpBox("You are not on the correct Unity version for VRChat SDK3\n", MessageType.Warning);
                errorType = ErrorType.TooNewUnity;
            } else if(IsVRCCC())
            {
                EditorGUILayout.HelpBox("No installation issues detected.", MessageType.None);
                errorType = ErrorType.CreatorCompanion;
            }

            switch(errorType)
            {
                case ErrorType.LegacySDK:
                    EditorGUILayout.HelpBox("This is not a VRChat Creator Companion project.\nWhile supported by VRCLens, consider migration for CC", MessageType.Warning);
                    break;
                case ErrorType.WrongSDK:
                    if(GUILayout.Button("Download SDK3 - Avatars"))
                    {
                        Application.OpenURL("https://vrchat.com/home/download");
                    }
                    break;
            }

            EditorGUILayout.LabelField($"VRCLens v{VRCLensVerifier.VRCLENS_VERSION} - by hirabiki", EditorStyles.boldLabel);
        }

        private bool IsLegacyUnity()
        {
            return string.CompareOrdinal(Application.unityVersion, UNITY_VERSION_LEGACY) == 0;
        }
        private int CompareUnity()
        {
            // > is newer than the authored, < is older than the authered
            return string.CompareOrdinal(Application.unityVersion, UNITY_VERSION);
        }
        private bool IsVRCSDK3()
        {
            return IsVRCCC() || AssetDatabase.IsValidFolder("Assets/VRCSDK/Examples3");
        }
        private bool IsVRCCC()
        {
            return AssetDatabase.IsValidFolder("Packages/com.vrchat.avatars");
        }
    }

}