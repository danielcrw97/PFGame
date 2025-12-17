using Data;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Data;
using PFGame.Debug;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace PFGame.Status
{
    public struct Status
    {
        public Guid StatusGuid;
        public PFDuration Duration;
        public PFCharacter Source;
        public byte StatusRank;
    }

    public class PFStatusComponent : MonoBehaviour
    {
        List<Status> _statuses = new List<Status>(8);
        HashSet<Guid> _existingStatuses = new HashSet<Guid>(8);

        PFCharacter _character;
        PFCombatComponent _combatComponent;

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
                    break;
                }

                currentIndex++;
            }

            if(removeIndex >= 0)
            {
                _statuses.RemoveAt(removeIndex);
            }
            _existingStatuses.Remove(statusGuid);
        }

        public void AddStatus(Guid statusGuid, PFCharacter source, PFDuration duration, byte rank = 1)
        {
            ref readonly StatusData statusData = ref GuidManagerMap.StatusManager.TryGetGuidObject(statusGuid, out bool success);
            if (!success)
            {
                GameLogger.LogWarning(string.Format("Found no status with GUID {0}", statusGuid.ToString()));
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

                GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
                globalPopups.InfoText.Spawn(_character.GetPosAtTopOfCharacter(), CalculateStatusString(statusData, existingStatus.StatusRank), transform);

                _statuses[existingStatusIndex] = existingStatus;
            }
            else
            {
                GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
                globalPopups.InfoText.Spawn(_character.GetPosAtTopOfCharacter(), CalculateStatusString(statusData, rank), transform);

                _statuses.Add(new Status
                {
                    StatusGuid = statusGuid,
                    Duration = duration,
                    Source = source,
                    StatusRank = rank
                });

                _existingStatuses.Add(statusGuid);
            }
        }

        public void AddStatusModifiers(ref ModifierBlock modifierBlock, ModifierValidityFlags modifierValidityFLags)
        {
            foreach (Status status in _statuses)
            {
                ref readonly StatusData statusData = ref GuidManagerMap.StatusManager.TryGetGuidObject(status.StatusGuid, out bool success);
                if (!success)
                    continue;

                if (statusData.Modifiers == null)
                    continue;

                foreach(PFModifier modifier in statusData.Modifiers)
                {
                    modifierBlock.TryAddModifierToBlock(modifier, statusData.Name, modifierValidityFLags);
                }
            }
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
    }
}
