using PFGame.Character;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Data
{
    [CreateAssetMenu(fileName = "GlobalSkillActions", menuName = "Scriptable Objects/GlobalSO/GlobalSkillActions")]
    public class GlobalSkillActions : GlobalScriptableObject
    {
        public Dictionary<PFProficiency, List<GuidObjectRef<ActionSO>>> SkillActions;
    }
}
