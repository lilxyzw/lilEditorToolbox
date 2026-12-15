#if LIL_VRCSDK
using System.Collections.Generic;
using HarmonyLib;
using UnityEditor;
using UnityEngine;
using VRC.Core;
using VRC.Dynamics;
using VRC.SDK3.Dynamics.Contact.Components;
using VRC.SDKBase;

namespace jp.lilxyzw.editortoolbox.vrchat
{
    [HarmonyPatch]
    internal class ComponentIconManager
    {
        [InitializeOnLoadMethod]
        private static void DoPatching()
        {
            new Harmony("jp.lilxyzw.editortoolbox.vrchat").PatchAll();
        }

        // LayerのWeight
        [HarmonyPatch(typeof(AssetPreview), "GetMiniThumbnail", new[] { typeof(Object) }), HarmonyPostfix]
        private static void PrefixGetMiniThumbnail(ref Texture2D __result, Object obj)
        {
            if (new System.Diagnostics.StackFrame(2, false).GetMethod().ReflectedType.FullName != "jp.lilxyzw.editortoolbox.ComponentsDrawer") return;
            __result = obj switch
            {
                VRC_AvatarDescriptor => Load<Texture2D>("41a658776682d6a459a87323b8386d6e"),
                VRCConstraintBase => Load<Texture2D>("aedf90bad253b0544810f3ad3d75e523"),
                VRCContactReceiver => Load<Texture2D>("6ba40d63a2109ff4cbeea01ccfb43c5e"),
                VRCContactSender => Load<Texture2D>("2727efc016ad09c4283e1b5da177480e"),
                VRCPhysBoneBase => Load<Texture2D>("2df5c724de468904db0835f65b9050cf"),
                VRCPhysBoneColliderBase => Load<Texture2D>("be44d19d9b0cbcc429c5907fad1872af"),
                PipelineManager => Load<Texture2D>("d044491e762d6d44599c5fdfdf7e76c2"),
                VRCStation => Load<Texture2D>("e6a2569eb245e7b47b4686dc916b63ac"),
                #if LIL_VRCSDKA
                VRC.SDK3.Avatars.Components.VRCHeadChop => Load<Texture2D>("94fa41097d1e2484da440f86bcb42df6"),
                VRC.SDK3.Avatars.Components.VRCRaycast => Load<Texture2D>("1c0d16a7809a1144599c98aef6b285ed"),
                VRC.SDK3.Avatars.Components.VRCSpatialAudioSource => Load<Texture2D>("669d3ca7e24870747a668d97a7be26b5"),
                #endif
                _ => __result,
            };
        }

        private static readonly Dictionary<string, Object> assetCache = new();
        private static T Load<T>(string guid) where T : Object
        {
            if (!assetCache.TryGetValue(guid, out var o))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                o = null;
                if (!string.IsNullOrEmpty(path)) o = AssetDatabase.LoadAssetAtPath<T>(path);
                assetCache[guid] = o;
            }
            return o as T;
        }
    }
}
#endif
