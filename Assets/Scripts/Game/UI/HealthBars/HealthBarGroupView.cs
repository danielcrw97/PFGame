using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class HealthBarGroupView : MonoBehaviour
{
    public HealthBarView HealthBarPrefab;

    Canvas _canvas;
    List<HealthBarView> _healthBars = new List<HealthBarView>();

    static readonly int s_healthBarPoolSize = 16;

    void Awake()
    {
        _canvas = GetComponent<Canvas>();

        for(int i = 0; i < s_healthBarPoolSize; ++i)
        {
            HealthBarView newHealthBar = Instantiate(HealthBarPrefab, transform);
            newHealthBar.SetVisible(false);

            _healthBars.Add(newHealthBar);
        }
    }

    public List<HealthBarView> GetHealthBarPool()
    {
        return _healthBars;
    }

    public void SetEnabled(bool enable)
    {
        _canvas.enabled = enable;
    }
}
