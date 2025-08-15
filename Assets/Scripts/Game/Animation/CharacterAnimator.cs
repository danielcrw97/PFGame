using Pathfinding;
using PFGame.Character;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;

[RequireComponent(typeof(Animator), typeof(NavigationComponent))]
public class CharacterAnimator : MonoBehaviour, ICharacterComponent
{
    Animator _animator;
    NavigationComponent _navComponent;

    static readonly int _speedHash = Animator.StringToHash("Speed");

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _navComponent = GetComponent<NavigationComponent>();
    }

    public void Process()
    {
        float currentSpeed = _navComponent.GetCurrentSpeed();
        _animator.SetFloat(_speedHash, currentSpeed);
    }
}
