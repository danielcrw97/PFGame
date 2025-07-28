using Cysharp.Threading.Tasks;
using PFGame.PFCamera;
using PFGame.Character;
using PFGame.Party;
using System;
using System.Collections.Generic;
using UnityEngine;
using PFGame.Player;

public static class GameManagerMap
{
    static Dictionary<Type, BaseGameManager> _gameManagers = new Dictionary<Type, BaseGameManager>();

    public static T GetManager<T>() where T : BaseGameManager
    {
        if(_gameManagers.TryGetValue(typeof(T), out BaseGameManager manager))
        {
            return (T)manager;
        }

        UnityEngine.Assertions.Assert.IsTrue(false, string.Format("Game Manager of type {0} not initialised", typeof(T).Name));
        return null;
    }

    public static void InitManagers()
    {
        InstantiateManagers();

        foreach (BaseGameManager manager in _gameManagers.Values)
        {
            manager.Init();
        }

        foreach (BaseGameManager manager in _gameManagers.Values)
        {
            manager.PostInit();
        }
    }

    public static async UniTask OnLoadLevel(LevelData levelData)
    {
        foreach (BaseGameManager manager in _gameManagers.Values)
        {
            await manager.OnLoadLevel(levelData);
        }
    }

    public static void UpdateManagers()
    {
        foreach(BaseGameManager manager in _gameManagers.Values)
        {
            manager.Process();
        }
    }

    static void InstantiateManagers()
    {
        // TODO Automate this!
        GameCameraManager cameraManager = new GameCameraManager();
        _gameManagers[typeof(GameCameraManager)] = cameraManager;

        GamePartyManager partyManager = new GamePartyManager();
        _gameManagers[typeof(GamePartyManager)] = partyManager;

        GameCharacterManager characterManager = new GameCharacterManager();
        _gameManagers[typeof(GameCharacterManager)] = characterManager;

        GameSelectionManager selectionManager = new GameSelectionManager();
        _gameManagers[typeof(GameSelectionManager)] = selectionManager;

        GamePlayerManager playerManager = new GamePlayerManager();
        _gameManagers[typeof(GamePlayerManager)] = playerManager;
    }
}