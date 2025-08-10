using UnityEngine;
using System.Collections;
using Pathfinding;

[RequireComponent(typeof(SingleNodeBlocker))]
public class BlockerTest : MonoBehaviour
{
    void Start()
    {
        var blocker = GetComponent<SingleNodeBlocker>();

        blocker.BlockAtCurrentPosition();
    }
}
