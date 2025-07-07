using Pathfinding;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;

[RequireComponent(typeof(Animator), typeof(FollowerEntity))]
public class CharacterAnimator : MonoBehaviour, ICharacterComponent
{
    Animator _animator;
    FollowerEntity _followerEntity;

    static readonly int _speedHash = Animator.StringToHash("Speed");

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _followerEntity = GetComponent<FollowerEntity>();
    }

    public void Process()
    {
        float currentSpeed = _followerEntity.velocity.magnitude;
        _animator.SetFloat(_speedHash, currentSpeed);
    }
}
