using Library.FSM;
using PFGame.AI;
using PFGame.Party;
using UnityEngine;
using UnityEngine.Networking;

public class PFTaskComponent : MonoBehaviour, ICharacterComponent
{
    FiniteStateMachine<BaseTask> _taskFSM = new FiniteStateMachine<BaseTask>();

    void Awake()
    {
        SetupDefaultState();
    }

    public void Process()
    {
        // We should never have a null task - default out to one if we do
        if(_taskFSM.GetTopState() == null)
        {
            SetupDefaultState();
        }
    }

    public void SetNewTask(BaseTask newTask)
    {
        _taskFSM.Cleanup();
    }

    void SetupDefaultState()
    {
        _taskFSM.PushState(new IdleTask());
    }

    void OnDestroy()
    {
        _taskFSM.Cleanup();
    }
}
