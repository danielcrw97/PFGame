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

        static List<Guid> _statusesToRemove = new List<Guid>();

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

        public bool IsImmuneToActionFromSource(Guid action, PFCharacter source)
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

        public void RemoveStatus(Guid statusGuid)
        {
            if (!_existingStatuses.Contains(statusGuid))
                return;

            int removeIndex = -1;
            for(int i = 0; i < _statuses.Count; ++i)
            {
                Status status = _statuses[i];

                if(status.StatusGuid == statusGuid)
                {
                    removeIndex = i;
                    break;
                }
            }

            if(removeIndex >= 0)
            {
                RemoveStatusAtIndex(removeIndex, statusGuid);
            }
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

                _statuses[existingStatusIndex] = existingStatus;
            }
            else
            {
                _statuses.Add(new Status
                {
                    StatusGuid = statusGuid,
                    Duration = duration,
                    Source = source,
                    StatusRank = rank
                });

                _existingStatuses.Add(statusGuid);
            }

            TrySpawnStatusText(in statusData, rank);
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
                    if(modifierBlock.TryAddModifierToBlock(modifier, statusData.Name, modifierValidityFLags))
                    {
                        if (statusData.Flags.HasFlag(StatusFlags.RemoveOnModifierApplied))
                            _statusesToRemove.Add(status.StatusGuid);
                    }
                }
            }

            RemoveMarkedStatuses();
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

        void RemoveStatusAtIndex(int removeIndex, Guid statusGuid)
        {
            _statuses.RemoveAt(removeIndex);
            _existingStatuses.Remove(statusGuid);
        }

        void RemoveMarkedStatuses()
        {
            // TODO dcrowe - Maybe need to remove the O^2 complexity here?
            // Though in practice we probably won't have more than one or two statues to remove at most
            foreach(Guid guid in _statusesToRemove)
            {
                RemoveStatus(guid);
            }

            _statusesToRemove.Clear();
        }

        void TrySpawnStatusText(in StatusData statusData, byte rank)
        {
            if (statusData.Name == null)
                return;

            if (statusData.Flags.HasFlag(StatusFlags.Invisible))
                return;

            GlobalPopups globalPopups = GlobalSOManager.GetGlobalSO<GlobalPopups>();
            globalPopups.InfoText.Spawn(_character.GetPosAtTopOfCharacter(), CalculateStatusString(statusData, rank), transform);
        }
    }
}
