using PFGame.Debug;
using System;
using System.Collections.Generic;
using System.Text;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

namespace PFGame
{
    public struct FloatLerpContainer
    {
        public bool IsActive;
        public bool UpdatedThisFrame;
        public float CurrentValue;
        public readonly float StartValue;
        public readonly float EndValue;
        public readonly float LerpTime;
        public float CurrentTime;
        public Action<float> OnUpdate;
        public Action<float> OnFinish;

        public FloatLerpContainer(float startValue, float endValue, float time, Action<float> updateAction, Action<float> finishAction)
        {
            IsActive = true;
            UpdatedThisFrame = false;
            CurrentValue = startValue;
            StartValue = startValue;
            EndValue = endValue;
            LerpTime = time;
            CurrentTime = 0.0f;
            OnUpdate = updateAction;
            OnFinish = finishAction;
        }

        public void Process()
        {
            UpdatedThisFrame = true;

            CurrentTime = Mathf.Min(CurrentTime + Time.deltaTime, LerpTime);
            float tValue = Mathf.Clamp(CurrentTime / LerpTime, 0.0f, 1.0f);

            GameLogger.Log(string.Format("Lerp TValue: {0}", tValue));

            CurrentValue = StartValue + ((EndValue - StartValue) * tValue);

            if(OnUpdate != null)
            {
                OnUpdate(CurrentValue);
            }

            if(tValue >= 1.0f)
            {
                FinishLerp();
            }
        }

        void FinishLerp()
        {
            if(OnFinish != null)
            {
                OnFinish(CurrentValue);
            }

            IsActive = false;
        }
    }

    public class GameLerpManager : BaseGameManager
    {
        const int LERP_POOL_SIZE = 128;
        FloatLerpContainer[] _lerpPool = new FloatLerpContainer[LERP_POOL_SIZE];

        public int _tailIndex = 0;
        public int _headIndex = 0;

        public int StartLerp(float startValue, float endValue, float time, Action<float> updateAction = null, Action<float> finishAction = null)
        {
            int nextIndex = (_headIndex + 1) % LERP_POOL_SIZE;
            if (nextIndex == _tailIndex)
            {
                GameLogger.LogWarning("GameLerpPoolFull - Cannot begin");
                return -1;
            }

            _lerpPool[_headIndex] = new FloatLerpContainer(startValue, endValue, time, updateAction, finishAction);

            int headIndex = _headIndex;
            _headIndex = nextIndex;

            return headIndex;
        }

        public void CancelLerp(int lerpIndex)
        {
            if(lerpIndex < 0 || lerpIndex >= _lerpPool.Length)
            {
                if(lerpIndex == _tailIndex)
                {
                    _lerpPool[_tailIndex] = default;
                }
                else
                {
                    FloatLerpContainer copyOfTail = _lerpPool[_tailIndex];
                    _lerpPool[lerpIndex] = copyOfTail;
                    _lerpPool[_tailIndex] = default;
                }
            }
        }

        public override void Process()
        {
            base.Process();

            for (int i = _tailIndex; i < _headIndex; ++i)
            {
                ref FloatLerpContainer lerpContainer = ref _lerpPool[i];

                if (lerpContainer.UpdatedThisFrame)
                    continue;

                if (lerpContainer.IsActive)
                {
                    lerpContainer.Process();
                }

                if (!lerpContainer.IsActive)
                {
                    if (i == _tailIndex)
                    {
                        _lerpPool[_tailIndex] = default;
                    }
                    else
                    {
                        FloatLerpContainer copyOfTail = _lerpPool[_tailIndex];
                        _lerpPool[i] = copyOfTail;
                        _lerpPool[_tailIndex] = default;
                    }

                    _tailIndex = (_tailIndex + 1) % LERP_POOL_SIZE;
                }
            }

            for (int i = _tailIndex; i < _headIndex; ++i)
            {
                ref FloatLerpContainer lerpContainer = ref _lerpPool[i];
                lerpContainer.UpdatedThisFrame = false;
            }
        }
    }
}
