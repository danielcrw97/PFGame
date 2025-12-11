using Pathfinding;
using PFGame.Character;
using PFGame.Combat;
using PFGame.Health;
using PFGame.PFCamera;
using System.Collections.Generic;
using UnityEngine;

public class HealthBarController
{
    HealthBarGroupView _groupView;

    static readonly float s_healthBarYOffset = 0.15f;

    public HealthBarController(HealthBarGroupView healthBarGroup)
    {
        _groupView = healthBarGroup;
    }

    public void UpdateHealthBars()
    {
        // TODO dcrowe disabled health bars for now
        // Need a think about whether we end up going this route or not or only show health bars on highlight
        /*
        GameEncounterManager encounterManager = GameManagerMap.GetManager<GameEncounterManager>();
        List<EncounterParticipant> encounterParticipants = encounterManager.GetParticipants();

        List<HealthBarView> healthBars = _groupView.GetHealthBarPool();
        int numHealthBarsNeeded = Mathf.Min(encounterParticipants.Count, healthBars.Count);
        for(int i = 0; i < numHealthBarsNeeded; ++i)
        {
            HealthBarView healthBar = healthBars[i];
            PFCharacter encounterCharacter = encounterParticipants[i].Character;

            if(encounterCharacter.TryGetComponent<HealthComponent>(out HealthComponent healthComp))
            {
                healthBar.SetVisible(true);
                healthBar.SetNormalizedHealth(healthComp.GetNormalizedHealth());

                FollowerEntity followerEntity = encounterCharacter.GetComponent<FollowerEntity>();
                float characterHeight = followerEntity ? followerEntity.height : 2.0f;
                Vector3 testPos = encounterCharacter.transform.position + (Vector3.up * (characterHeight + s_healthBarYOffset));

                GameCameraManager cameraManager = GameManagerMap.GetManager<GameCameraManager>();
                Camera mainCamera = cameraManager.GetMainCameraBrain().GetComponent<Camera>();
                Vector3 viewportPos = mainCamera.WorldToViewportPoint(testPos);

                healthBar.SetRectPosition(new Vector2(viewportPos.x * 1920.0f, (viewportPos.y * 1080.0f)));
            }
        }

        // Make sure remaining health bars are invisible
        for(int i = numHealthBarsNeeded; i < healthBars.Count; ++i)
        {
            HealthBarView healthBar = healthBars[i];
            healthBar.SetVisible(false);
        }
        */
    }

    public void ClearHealthBars()
    {
        foreach(HealthBarView healthBar in _groupView.GetHealthBarPool())
        {
            healthBar.SetVisible(false);
        }
    }
}
