using PFGame.AI;
using PFGame.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Player
{ 
    public class PlayerWaitForActionState : PlayerState
    {
        PFTaskComponent _taskComponent;

        public PlayerWaitForActionState(PFCharacter targetChar)
        {
            _taskComponent = targetChar.GetComponent<PFTaskComponent>();
            Unity.Assertions.Assert.IsNotNull(_taskComponent);
        }

        public override void Process()
        {
            base.Process();

            bool performingAction = false;

            List<BaseTask> currentTasks = _taskComponent.GetTasks();
            foreach(BaseTask task in currentTasks)
            {
                if(task.GetTaskType() == PFTaskType.PerformAction || task.GetTaskType() == PFTaskType.PerformMultiAction)
                {
                    performingAction = true;
                    break;
                }
            }

            if (!performingAction)
            {
                ReturnToDefaultState();
                return;
            }
        }

        public override PlayerStateType GetStateType()
        {
            return PlayerStateType.WaitForAction;
        }

        public override PlayerUIModel GetUIModel()
        {
            return new PlayerUIModel
            {
                HideCharacterHUD = true,
            };
        }
    }
}
