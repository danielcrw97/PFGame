using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using UnityEngine;

public class BaseGameManager
{
    public virtual void Init() { }

    public virtual void PostInit() { }

    public virtual void Process() { }

    public async virtual UniTask OnLoadLevel(LevelData levelData) 
    { 
        await UniTask.CompletedTask; 
    }

    public virtual void PostLoad()
    {

    }

    public virtual void OnUnloadLevel() 
    {
    }
}
