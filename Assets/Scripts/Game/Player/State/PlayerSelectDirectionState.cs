using PFGame.AI;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.VFX;
using System.Collections.Generic;
using UnityEngine;

namespace PFGame.Player
{
    public struct SelectDirectionParams
    {
        public SelectionType SelectionType;
    }

    public class PlayerSelectDirectionState : PlayerTargetSelectionState
    {
        SelectDirectionParams _params;

        PFIndicator _indicator;

        List<PFTarget> _currentFrameTargets;
        List<PFCharacter> _targetBuffer;

        const float _indicatorYOffset = 0.1f;

        public PlayerSelectDirectionState(PFCharacter source, CharacterAction characterAction, SelectDirectionParams selectDirParams) : base(source, characterAction)
        {
            _params = selectDirParams;

            _currentFrameTargets = new List<PFTarget>();
            _targetBuffer = new List<PFCharacter>();
        }

        public override PlayerStateType GetStateType()
        {
            return PlayerStateType.SelectDirection;
        }

        public override void OnEnter()
        {
            base.OnEnter();

            GameVFXManager vfxManager = GameManagerMap.GetManager<GameVFXManager>();
            if(_params.SelectionType == SelectionType.Cone)
            {
                _indicator = vfxManager.ConeIndicator;
                _indicator.gameObject.SetActive(true);
            }

            _indicator.transform.position = _source.transform.position + (Vector3.up * _indicatorYOffset);
        }

        public override void Process()
        {
            base.Process();

            if(_hasInvalidTarget)
            {
                _currentFrameTargets.Clear();
                return;
            }

            Vector3 dirToTarget = (_currentTarget.Position - _source.transform.position).normalized;

            GameCharacterManager characterManager = GameManagerMap.GetManager<GameCharacterManager>();

            ref readonly ActionData actionData = ref GetActionData();

            if (_params.SelectionType == SelectionType.Cone)
            {
                characterManager.GetCharactersWithinCone(_source.transform.position, dirToTarget, ActionHelpers.GetRangeForAction(_source, in actionData), Mathf.PI / 4.0f, _targetBuffer);
            }

            // TODO flip on/off hover highlights as required

            _currentFrameTargets.Clear();

            _currentFrameTargets.Add(_currentTarget);
            foreach (PFCharacter character in _targetBuffer)
            {
                _currentFrameTargets.Add(new PFTarget(character));
            }

            _targetBuffer.Clear();

            VisualiseSelectionVFX();
        }

        public override void OnExit()
        {
            base.OnExit();

            if(_indicator)
            {
                _indicator.gameObject.SetActive(false);
            }
        }

        void VisualiseSelectionVFX()
        {
            // TODO show indicators
            if(_currentTarget.IsValid)
            {
                if (!_indicator.gameObject.activeSelf)
                    _indicator.gameObject.SetActive(true);

                Vector3 dirToTarget = (_currentTarget.Position - _source.transform.position).normalized;
                _indicator.transform.rotation = Quaternion.LookRotation(dirToTarget, Vector3.up);
            }
            else if(_indicator.gameObject.activeSelf)
            {
                _indicator.gameObject.SetActive(false);
            }
        }

        protected override void OnSelectValidTarget(PFTarget target)
        {
            ActionTaskParams taskParams = new ActionTaskParams
            {
                CharacterAction = _action,
                ActionContext = new PFActionContext
                {
                    Source = _source,
                    MainTarget = target,
                    AllTargets = _currentFrameTargets
                },
            };

            _taskComp.SetNewTask(new PerformActionTask(_source, taskParams));

            SwitchToState(new PlayerWaitForActionState(_source));
            return;
        }
    }
}
