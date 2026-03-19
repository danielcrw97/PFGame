using Library;
using Sirenix.OdinInspector;
using System;
using UnityEngine;

namespace PFGame.Data
{
    public struct GuidObjectRef<T> where T : GuidObjectSO
    {
        [SerializeField, HideInInspector]
        private SGuid SysGuid;

        public GuidObjectRef(Guid guid)
        {
            SysGuid = new SGuid(guid);
        }

        public SGuid GetSGuid()
        {
            return SysGuid;
        }

        public Guid GetGuid()
        {
            return SysGuid.SysGuid;
        }

        // Not serialized, just for display
        [ShowInInspector]
        [InlineEditor(InlineEditorObjectFieldModes.Foldout)]
        [OnValueChanged("SetIDFromObject")]
        [HideLabel]
        private T Reference
        {
            get => GetObjectByID();
            set => SetIDFromObject(value);
        }

        void SetIDFromObject(T obj)
        {
            GuidObjectSO guidObject = (GuidObjectSO)obj;
            SysGuid = guidObject ? guidObject.Guid : SGuid.NullGuid;
        }

        T GetObjectByID()
        {
#if UNITY_EDITOR
            if (SysGuid == SGuid.NullGuid)
                return null;

            string[] guids = UnityEditor.AssetDatabase.FindAssets($"t:{typeof(T).Name}");
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                GuidObjectSO asset = (GuidObjectSO)UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
                if (asset != null && asset.Guid == SysGuid)
                    return (T)asset;
            }
#endif
            return null;
        }
    }
}
