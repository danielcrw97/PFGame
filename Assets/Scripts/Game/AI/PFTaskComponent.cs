using Library.FSM;
using NUnit.Framework;
using PFGame.AI;
using PFGame.Character;
using PFGame.Party;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[RequireComponent(typeof(PFCharacter))]
public class PFTaskComponent : MonoBehaviour, ICharacterComponent
{
    PFCharacter _characterComp;
    FiniteStateMachine<BaseTask> _taskFSM = new FiniteStateMachine<BaseTask>();

    void Awake()
    {
        _characterComp = GetComponent<PFCharacter>();
        SetupDefaultState();
    }

    public void Process()
    {
        // We should never have a null task - default out to one if we do
        if(_taskFSM.GetTopState() == null)
        {
            SetupDefaultState();
        }

        _taskFSM.UpdateStates();
    }

    public BaseTask GetCurrentTask()
    {
        return _taskFSM.GetTopState();
    }

    public List<BaseTask> GetTasks()
    {
        return _taskFSM.GetAllStates();
    }

    public void SetNewTask(BaseTask newTask)
    {
        _taskFSM.Cleanup();
        _taskFSM.PushState(newTask);
    }

    void SetupDefaultState()
    {
        _taskFSM.PushState(new IdleTask(_characterComp));
    }

    void OnDestroy()
    {
        _taskFSM.Cleanup();
    }
}
