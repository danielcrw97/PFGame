using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PFGame.Status
{
    public struct Status
    {
        public Guid StatusGuid;
        public StatusData StatusData;
        public PFDuration Duration;
        public PFCharacter Source;
        public byte StatusRank;
    }

    public class PFStatusComponent : MonoBehaviour
    {
        List<Status> _statuses = new List<Status>();
        HashSet<Guid> _existingStatuses = new HashSet<Guid>();

        PFCombatComponent _combatComponent;

        void Awake()
        {
            _combatComponent = GetComponent<PFCombatComponent>();

            _combatComponent.TurnEndEvent += OnTurnEnded;
        }

        void OnDestroy()
        {
            if(_combatComponent)
            {
                _combatComponent.TurnEndEvent -= OnTurnEnded;
            }
        }

        public void RemoveStatus(Guid statusGuid)
        {
            if (!_existingStatuses.Contains(statusGuid))
                return;

            int removeIndex = -1;
            int currentIndex = 0;
            foreach(Status status in _statuses)
            {              
                if(status.StatusGuid == statusGuid)
                {
                    removeIndex = currentIndex;
                }

                currentIndex++;
            }

            if(removeIndex >= 0)
            {
                _statuses.RemoveAt(removeIndex);
            }
        }

        public void AddStatus(Guid statusGuid, PFCharacter source, PFDuration duration, byte rank = 1)
        {
            if(!GuidManagerMap.StatusManager.TryGetGuidObject(statusGuid, out StatusData statusData))
            {
                Debug.LogWarning(string.Format("Found no status with GUID {0}", statusGuid.ToString()));
                return;
            }

            int existingStatusIndex = -1;
            if(_existingStatuses.Contains(statusGuid))
            {
                for (int i = 0; i < _statuses.Count; ++i)
                {
                    Status status = _statuses[i];
                    if (status.StatusGuid == statusGuid)
                    {
                        existingStatusIndex = i;
                    }
                }
            }

            if(existingStatusIndex != -1)
            {
                // TODO right now just up the rank of the status if needed
                Status existingStatus = _statuses[existingStatusIndex];
                existingStatus.StatusRank = (byte)Mathf.Max(existingStatus.StatusRank, rank);
                

                // TODO Compare duration - might need to think about the logic here 
                if((duration.DurationType > existingStatus.Duration.DurationType) || 
                    (duration.DurationType == existingStatus.Duration.DurationType && duration.NumOfType > existingStatus.Duration.NumOfType))
                {
                    existingStatus.Duration = duration;
                }

                _statuses[existingStatusIndex] = existingStatus;
            }
            else
            {
                _statuses.Add(new Status
                {
                    StatusGuid = statusGuid,
                    StatusData = statusData,
                    Duration = duration,
                    Source = source,
                    StatusRank = rank
                });

                _existingStatuses.Add(statusGuid);
            }
        }

        void OnTurnEnded()
        {
            for(int i = 0; i < _statuses.Count; ++i)
            {
                Status status = _statuses[i];

                if (!status.StatusData.Flags.HasFlag(StatusFlags.IsRanked))
                    continue;

                if (!status.StatusData.Flags.HasFlag(StatusFlags.ReduceRankOnEndOfTurn))
                    continue;

                Status newStatus = status;
                newStatus.StatusRank -= 1;

                if(newStatus.StatusRank == 0)
                {
                    RemoveStatus(newStatus.StatusGuid);
                }
                else
                {
                    _statuses[i] = newStatus;
                }
                
            }
        }
    }
}
