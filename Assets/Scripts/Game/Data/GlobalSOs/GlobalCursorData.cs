using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PFGame.Data
{
    public struct CursorInfo
    {
        public Texture2D CursorSprite;
        public Vector2 CursorHotspot;
    }

    [CreateAssetMenu(fileName = "GlobalCursorData", menuName = "Scriptable Objects/GlobalSO/GlobalCursorData")]
    public class GlobalCursorData : GlobalScriptableObject
    {
        public CursorInfo DefaultCursor;
        public CursorInfo SelectTargetCursor;
        public CursorInfo InvalidTargetCursor;
        public CursorInfo AttackTargetCursor;
    }
}
