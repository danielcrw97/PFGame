using NUnit.Framework;
using PFGame.Data;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalDefaultActions", menuName = "Scriptable Objects/GlobalSO/GlobalDefaultActions")]
public class GlobalDefaultActions : GlobalScriptableObject
{
    public List<GuidObjectRef<ActionSO>> DefaultActions;
}
