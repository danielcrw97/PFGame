using Cysharp.Threading.Tasks;
using PFGame.PFCamera;
using PFGame.Character;
using PFGame.Party;
using System;
using System.Collections.Generic;
using UnityEngine;
using PFGame.Player;
using PFGame.Serialization;
using PFGame;
using PFGame.Combat;
using PFGame.Dice;
using PFGame.Debug;
using PFGame.UI;
using PFGame.VFX;

public static class GameManagerMap
{
    static Dictionary<Type, BaseGameManager> _gameManagers = new Dictionary<Type, BaseGameManager>();

    public static T GetManager<T>() where T : BaseGameManager
    {
        if(_gameManagers.TryGetValue(typeof(T), out BaseGameManager manager))
        {
            return (T)manager;
        }

        GameLogger.LogWarning(string.Format("Game Manager of type {0} not initialised", typeof(T).Name));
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

        foreach (BaseGameManager manager in _gameManagers.Values)
        {
            manager.PostLoad();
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
        _gameManagers[typeof(GameLerpManager)] = new GameLerpManager();
        _gameManagers[typeof(GameDiceManager)] = new GameDiceManager();
        _gameManagers[typeof(GameCameraManager)] = new GameCameraManager();
        _gameManagers[typeof(GameNavigationManager)] = new GameNavigationManager();
        _gameManagers[typeof(GamePartyManager)] = new GamePartyManager();
        _gameManagers[typeof(GameCharacterManager)] = new GameCharacterManager();
        _gameManagers[typeof(GameSelectionManager)] = new GameSelectionManager();
        _gameManagers[typeof(GamePlayerManager)] = new GamePlayerManager();
        _gameManagers[typeof(GameInteractablesManager)] = new GameInteractablesManager();
        _gameManagers[typeof(GameEncounterManager)] = new GameEncounterManager();
        _gameManagers[typeof(GameGridVisualsManager)] = new GameGridVisualsManager();
        _gameManagers[typeof(GameVFXManager)] = new GameVFXManager();
        _gameManagers[typeof(GameUIManager)] = new GameUIManager();
    }
}