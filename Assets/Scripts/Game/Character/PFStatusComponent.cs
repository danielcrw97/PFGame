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
    [Flags]
    public enum StatusInstanceFlags : byte
    {
        None = 0,
        Forced = 1 << 0,
    }

    public struct Status
    {
        public Guid StatusGuid;
        public ulong StatusInstanceID;
        public StatusInstanceFlags InstanceFlags;
        public PFDuration Duration;
        public PFCharacter Source;
        public byte StatusRank;
    }

    public class PFStatusComponent : MonoBehaviour
    {
        List<Status> _statuses = new List<Status>(8);

        Dictionary<Guid, byte> _statusCount = new Dictionary<Guid, byte>(8);

        PFCharacter _character;
        PFCombatComponent _combatComponent;

        static List<Guid> _statusesToRemove = new List<Guid>();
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
            if (!_statusCount.ContainsKey(statusGuid))
                return;

            for(int i = 0; i < _statuses.Count; ++i)
            {
                Status status = _statuses[i];

                // Ignore forced statuses - they must be removed by whatever system manages them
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

        public ulong AddStatus(Guid statusGuid, PFCharacter source, PFDuration duration, byte rank = 1)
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

            _statuses.Add(new Status
            {
                StatusGuid = statusGuid,
                StatusInstanceID = statusInstanceID,
                Duration = duration,
                Source = source,
                StatusRank = rank
            });

            if(_statusCount.ContainsKey(statusGuid))
            {
                _statusCount[statusGuid] = (byte)(_statusCount[statusGuid] + 1);
            }
            else
            {
                _statusCount.Add(statusGuid, 1);
            }

            TrySpawnStatusText(in statusData, rank);
            return statusInstanceID;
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

            if(_statusCount.ContainsKey(statusGuid))
            {
                byte currentCount = _statusCount[statusGuid];
                if(currentCount == 1)
                {
                    _statusCount.Remove(statusGuid);
                }
                else
                {
                    _statusCount[statusGuid] = (byte)(currentCount - 1);
                }
            }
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
