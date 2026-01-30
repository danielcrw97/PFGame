using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Character
{
    public enum BoneType
    {
        None,
        Root,
        Head,
        LeftHand,
        RightHand,

        COUNT
    }

    public class BoneHierarchy : MonoBehaviour
    {
        [ListDrawerSettings(IsReadOnly = true, OnBeginListElementGUI = "BeginDrawListElement", OnEndListElementGUI = "EndDrawListElement")]
        [RequiredListLength((int)BoneType.COUNT)]
        public Transform[] BoneTransforms = new Transform[(int)BoneType.COUNT];

        public Transform GetBoneTransform(BoneType boneType)
        {
            int boneTypeInt = (int)boneType;
            if (boneTypeInt < 0 || boneType >= BoneType.COUNT)
                return null;

            return BoneTransforms[(int)boneType];
        }

        void BeginDrawListElement(int index)
        {
#if UNITY_EDITOR
            if (index >= 0 && index < (int)BoneType.COUNT)
            {
                BoneType boneType = (BoneType)index;
                Sirenix.Utilities.Editor.SirenixEditorGUI.Title(boneType.ToString(), "", TextAlignment.Left, false);
            }
#endif
        }

        void EndDrawListElement(int index)
        {
        }
    }
}
