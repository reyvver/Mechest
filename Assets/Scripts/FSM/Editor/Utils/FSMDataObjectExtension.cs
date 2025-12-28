using System;
using System.Collections.Generic;
using System.Linq;
using FSM.Runtime.Data;
using UnityEditor;
using UnityEditor.Callbacks;

namespace FSM.Editor.Utils
{
    public static class FSMDataObjectExtension
    {
        [OnOpenAsset]
        public static bool OpenWindow(int instanceID)
        {
            if (EditorUtility.InstanceIDToObject(instanceID) is not FSMDataObject dataObject) return false;
            FSMTreeWindow.Open(dataObject);
            return true;
        }
        
        public static List<UnityEngine.Object> FindAssetsOfType(Type type) =>
            AssetDatabase
                .FindAssets($"t:{type}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(assetPath => AssetDatabase.LoadAssetAtPath(assetPath, type))
                .Where(asset => asset is not null && !AssetDatabase.IsSubAsset(asset))
                .ToList();

    }
}