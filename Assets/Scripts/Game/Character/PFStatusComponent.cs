using PFGame.Character;
using PFGame.Data;
using System;
using System.Collections.Generic;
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

        public void AddStatus(Guid statusGuid, PFCharacter source, PFDuration duration, byte rank = 1)
        {
            if(!GuidManagerMap.StatusManager.TryGetGuidObject(statusGuid, out StatusData statusData))
            {
                Debug.LogWarning(string.Format("Found no status with GUID {0}", statusGuid.ToString()));
                return;
            }

            int existingStatusIndex = -1;
            for(int i = 0; i < _statuses.Count; ++i)
            {
                Status status = _statuses[i];
                if(status.StatusGuid == statusGuid)
                {
                    existingStatusIndex = i;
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
            }
        }
    }
}
