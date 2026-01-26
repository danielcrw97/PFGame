using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace Library.FSM
{
    public class FiniteStateMachine<T> where T : FSMState
    {
        readonly List<T> _stateArray = new List<T>(4);

        int _currentStateUpdateIndex = -1;

        public void PushState(T newState)
        {
            newState.SwitchToStateEvent += OnSwitchState;
            newState.CreatedStateEvent += OnCreatedChild;
            newState.QuitStateEvent += OnQuitState;

            _stateArray.Add(newState);
            newState.OnEnter();
        }

        public void PopState()
        {
            if(_stateArray.Count > 0)
            {
                T latestState = _stateArray[_stateArray.Count - 1];
                latestState.OnExit();

                latestState.SwitchToStateEvent -= OnSwitchState;
                latestState.CreatedStateEvent -= OnCreatedChild;
                latestState.QuitStateEvent -= OnQuitState;

                _stateArray.RemoveAt(_stateArray.Count - 1);

                T newBottom = GetBottomState();
                if(newBottom != null)
                {
                    newBottom.OnChildRemoved();
                }
            }
        }

        public void Cleanup()
        {
            while(_stateArray.Count > 0)
            {
                PopState();
            }
        }

        public T GetTopState()
        {
            return _stateArray.Count > 0 ? _stateArray[0] : null;
        }

        public T GetBottomState()
        {
            return _stateArray.Count > 0 ? _stateArray[_stateArray.Count - 1] : null;
        }

        public List<T> GetAllStates()
        {
            return _stateArray;
        }

        public bool HasStates()
        {
            return _stateArray.Count > 0;
        }

        public void UpdateStates()
        {
            _currentStateUpdateIndex = 0;
            for (; _currentStateUpdateIndex >= 0 && _currentStateUpdateIndex < _stateArray.Count; ++_currentStateUpdateIndex)
            {
                T state = _stateArray[_currentStateUpdateIndex];
                state.Process();
            }
        }

        public void LateUpdateStates()
        {
            _currentStateUpdateIndex = 0;
            for(;_currentStateUpdateIndex >= 0 && _currentStateUpdateIndex < _stateArray.Count; ++_currentStateUpdateIndex)
            {
                T state = _stateArray[_currentStateUpdateIndex];
                state.LateProcess();
            }
        }

        public void Dispose()
        {
            Cleanup();
        }

        void OnSwitchState(FSMState oldState, FSMState newState)
        {
            OnQuitState(oldState);

            Unity.Assertions.Assert.IsTrue(newState.GetType().IsSubclassOf(typeof(T)), string.Format("FinieStateMachine::OnSwitchState - Adding state of type {0} to machine with types {1}", newState.GetType().Name, typeof(T).Name));
            PushState((T)newState);
        }

        void OnCreatedChild(FSMState newState)
        {
            Unity.Assertions.Assert.IsTrue(newState.GetType().IsSubclassOf(typeof(T)), string.Format("FinieStateMachine::OnCreatedChild - Adding state of type {0} to machine with types {1}", newState.GetType().Name, typeof(T).Name));
            PushState((T)newState);
        }

        void OnQuitState(FSMState state)
        {
            // Remove all children below this state
            while(GetBottomState() != state)
            {
                PopState();
            }

#if UNITY_EDITOR
            if(_stateArray.Count == 0)
            {
                Debug.LogError(string.Format("FiniteStateMachine::OnQuitState - Quitting a state of type {0} that does not exist in our current machine?", typeof(T).Name));
            }
#endif

            // Remove the final state
            PopState();
        }
    }

    public class FSMState
    {
        public event Action<FSMState, FSMState> SwitchToStateEvent = default;
        public event Action<FSMState> CreatedStateEvent = default;
        public event Action<FSMState> QuitStateEvent = default;

        protected FSMState _childState;
        bool _paused;
        bool _exiting;

        protected bool IsExiting => _exiting;

        public virtual void OnEnter()
        {

        }

        public virtual void OnExit()
        {
            _exiting = true;
        }

        public virtual void Process()
        {

        }

        public virtual void LateProcess()
        {

        }
        
        public void OnChildRemoved()
        {
            _childState = null;
        }

        protected virtual void OnSwitchToState()
        {

        }

        protected void SwitchToState(FSMState newState)
        {
            SwitchToStateEvent.Invoke(this, newState);
        }

        protected void SetChildState(FSMState newState)
        {
            if(_childState != null)
            {
                _childState.QuitState();
            }

            _childState = newState;
            CreatedStateEvent.Invoke(_childState);
        }

        protected void QuitState()
        {
            QuitStateEvent.Invoke(this);
        }

        protected void SetPaused(bool paused)
        {
            _paused = paused;
        }

        protected bool IsPaused()
        {
            return _paused;
        } 
    }

    public class FSMTimedState : FSMState
    {
        protected float _timeInState;

        public override void Process()
        {
            base.Process();

            _timeInState += Time.deltaTime;
        }
    }
}
