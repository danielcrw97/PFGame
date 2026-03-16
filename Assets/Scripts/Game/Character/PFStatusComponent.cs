using Data;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Debug;
using Sirenix.OdinInspector.Editor;
using PFGame.Passive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

namespace PFGame.Status
{
    public interface IStatusSource
    {
        
    }
    [Flags]
    public enum StatusInstanceFlags : byte
    {
        None = 0,
        Forced
    }

    public struct Status : IStatusSource
    {

        public Guid StatusGuid;
        public ulong StatusInstanceID;
        public StatusInstanceFlags InstanceFlags;
        public PFDuration Duration;
        public IStatusSource Source;
        public byte StatusRank;
    }

    public class PFStatusComponent : MonoBehaviour
    {
        List<Status> _statuses = new List<Status>(8);

        Dictionary<Guid, byte> _statusCount = new Dictionary<Guid, byte>(8);

        PFCharacter _character;
        PFCombatComponent _combatComponent;

        static ulong STATUS_ID_COUNTER = 0;

        void Awake()
        {
            _character = GetComponent<PFCharacter>();
            _combatComponent = _character.CombatComponent;

            _combatComponent.TurnEndEvent += OnTurnEnded;
        }

        void OnDestroy()
        {
            if(_combatComponent)
            {
                _combatComponent.TurnEndEvent -= OnTurnEnded;
            }
        }

        public bool IsImmuneToActionFromSource(Guid action, IStatusSource source)
        {
            foreach(Status status in _statuses)
            {
                ref readonly StatusData statusData = ref GuidManagerMap.StatusManager.GetGuidObject(status.StatusGuid);
                if(statusData.ActionImmunity.GetGuid() == action)
                {
                    if(!statusData.Flags.HasFlag(StatusFlags.ImmunityToActionsFromSource) || status.Source == source)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        public ulong AddStatus(Guid statusGuid, IStatusSource source, PFDuration duration, byte rank = 1)
        {
            ref readonly StatusData statusData = ref GuidManagerMap.StatusManager.TryGetGuidObject(statusGuid, out bool success);
            if (!success)
            {
                GameLogger.LogWarning(string.Format("Found no status with GUID {0}", statusGuid.ToString()));
                return 0;
            }

            // TODO dcrowe - Sometimes we might want to not add a second version of the status
            // Need to figure out occassions when we don't if we ever do - as we might need to keep track of seperate durations/forced statuses

            STATUS_ID_COUNTER = (STATUS_ID_COUNTER + 1) == 0 ? 1 : STATUS_ID_COUNTER + 1;
            ulong statusInstanceID = STATUS_ID_COUNTER;
            
            var newStatus = new Status
            {
                StatusGuid = statusGuid,
                StatusInstanceID = statusInstanceID,
                Duration = duration,
                Source = source,
                StatusRank = rank
            };
            
            _statuses.Add(newStatus);

            if (_statusCount.ContainsKey(statusGuid))
            {
                _statusCount[statusGuid] = (byte)(_statusCount[statusGuid] + 1);
            }
            else
            {
                // Add passives
                if (statusData.PassiveEffects != null)
                {
                    foreach (PFPassive passive in statusData.PassiveEffects)
                    {
                        _character.PassiveComponent.AddPassive(passive, statusData.Name);
                    }
                }

                _statusCount.Add(statusGuid, 1);
            }

            TrySpawnStatusAddedText(in statusData, rank);
            // add children

            if (statusData._appliesConditions != null)
            {
                foreach (AppliesConditionData childCondition in statusData._appliesConditions)
                {
                    AddStatus(childCondition.ConditionRef.Guid.SysGuid, newStatus, new PFDuration(), (byte)childCondition.Rank);
                }
            }
            return statusInstanceID;
        }
        
        public void ModifyStatusRank(Guid statusGuid, int increaseAmount)
        {   
            // if it doesn't exist do nothing
            if (!_statusCount.ContainsKey(statusGuid) || _statusCount[statusGuid] == 0) return;
            ref readonly StatusData statusData = ref GuidManagerMap.StatusManager.TryGetGuidObject(statusGuid, out bool success);
            for (int i = 0; i < _statuses.Count; ++i)
            {
                Status status = _statuses[i];
                if (status.StatusGuid == statusGuid)
                {
                    
                    status.StatusRank = (byte)Math.Clamp(increaseAmount + status.StatusRank, 0, statusData.MaxRank)  ;
                    _statuses[i] = status;
                    if (status.StatusRank == 0)
                    {
                        RemoveStatus(statusGuid);
                    }
                    
                    break;
                }
            }
        }

        public void RemoveStatus(Guid statusGuid)
        {
            if (!_statusCount.ContainsKey(statusGuid))
                return;

            for(int i = 0; i < _statuses.Count; ++i)
            {
                Status status = _statuses[i];

                // Ignore forced statuses - they must be removed by whatever system manages them (e.g. passives)
                if(status.StatusGuid == statusGuid && !status.InstanceFlags.HasFlag(StatusInstanceFlags.Forced))
                {
                    
                    RemoveStatusAtIndex(i, statusGuid);
                    --i;
                }
            }
        }

        public void RemoveStatusByInstanceID(ulong instanceID)
        {
            for(int i = 0; i < _statuses.Count; ++i)
            {
                Status status = _statuses[i];

                if(status.StatusInstanceID == instanceID)
                {
                    RemoveStatusAtIndex(i, status.StatusGuid);
                }
            }
        }

        public bool HasStatus(Guid statusID)
        {
            return _statusCount.ContainsKey(statusID);
        }

        public void ApplyChildrenStatus(IStatusSource statusAsSource)
        {
            // what happens if the child status already exists on the character?
            // keep both and only have 1 be effective?
    

        }

        void OnTurnEnded()
        {
            for(int i = 0; i < _statuses.Count; ++i)
            {
                Status status = _statuses[i];

                ref readonly StatusData statusData = ref GuidManagerMap.StatusManager.TryGetGuidObject(status.StatusGuid, out bool success);
                if (!success)
                    continue;

                if (!statusData.Flags.HasFlag(StatusFlags.IsRanked))
                    continue;

                if (!statusData.Flags.HasFlag(StatusFlags.ReduceRankOnEndOfTurn))
                    continue;

                Status newStatus = status;
                newStatus.StatusRank -= 1;
                _statuses[i] = newStatus;
                if(newStatus.StatusRank == 0)
                {
                    RemoveStatus(newStatus.StatusGuid);
                }

                
            }
        }

        string CalculateStatusString(in StatusData statusData, byte rank)
        {
            if(statusData.Flags.HasFlag(StatusFlags.IsRanked))
            {
                StringBuilder builder = new StringBuilder();
                builder.Append(statusData.Name.GetLocalizedString());
                builder.Append(" ");
                builder.Append(rank.ToString());
                return builder.ToString();
            }

            return statusData.Name.GetLocalizedString();
        }

        void RemoveStatusAtIndex(int removeIndex, Guid statusGuid)
        {
            var statusToRemove = _statuses[removeIndex];
             ref readonly StatusData statusData = ref GuidManagerMap.StatusManager.TryGetGuidObject(statusGuid, out bool success);
            TrySpawnStatusRemovedText(statusData, statusToRemove.StatusRank );
            _statuses.RemoveAt(removeIndex);

            if(_statusCount.ContainsKey(statusGuid))
            {
                byte currentCount = _statusCount[statusGuid];
                if(currentCount == 1)
                {
                    _statusCount.Remove(statusGuid);

                    // Now the status is gone, remove all passives it added
                    if(statusData.PassiveEffects != null)
                    {
                        foreach(PFPassive passive in statusData.PassiveEffects)
                        {
                            _character.PassiveComponent.RemovePassive(passive);
                        }
                    }
                    // and all children statuses as well
                    if (statusData._appliesConditions != null)
                    {
                        foreach (AppliesConditionData childCondition in statusData._appliesConditions)
                        {
                            RemoveStatus(childCondition.ConditionRef.Guid.SysGuid);
                        }
                    }
                }
                else
                {
                    _statusCount[statusGuid] = (byte)(currentCount - 1);
                }
            }
        }

        void TrySpawnStatusAddedText(in StatusData statusData, byte rank)
        {
            if (statusData.Name == null)
                return;

            if (statusData.Flags.HasFlag(StatusFlags.Invisible))
                return;

            GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
            globalPopups.InfoText.Spawn(_character.GetPosAtTopOfCharacter(), CalculateStatusString(statusData, rank), transform);
        }

        void TrySpawnStatusRemovedText(in StatusData statusData, byte rank)
        {
            if (statusData.Name == null)
                return;

            if (statusData.Flags.HasFlag(StatusFlags.Invisible))
                return;

            GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
            globalPopups.InfoText.Spawn(_character.GetPosAtTopOfCharacter(), CalculateStatusString(statusData, rank), transform);
        }

        public int GetRankForStatus(Guid statusGuid)
        {
            int rank = 0;
            foreach(Status status in _statuses)
            {
                if(status.StatusGuid == statusGuid)
                {
                    rank = status.StatusRank;
                    break;
                }
            }

            return rank;
        }
    }
}
