using System;

using TMPro;
using UnityEngine;

using Raccoon.Core;
using Raccoon.Singletons;

public class ChangeQualityUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown DropdownUI;
    private int _graphicQuality;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Init();
    }

    private void Init()
    {
        _graphicQuality = GameData.Instance.SaveManager.Load<int>(RaccoonSaveData.GraphicsQuality, 0);
        Debug.Log($"Load _GraphicsQuality : {_graphicQuality}");

        DropdownUI.SetValueWithoutNotify(_graphicQuality);
    }

    public void SetQuality()
    { 
        _graphicQuality = DropdownUI.value;

        Debug.Log($"Set GraphicQuality {_graphicQuality} ");
        PerformSetGraphicQuality();
    }

    private void PerformSetGraphicQuality()
    {
        var gameData = GameData.Instance;
        gameData.SaveManager.Save(RaccoonSaveData.GraphicsQuality, _graphicQuality);
        gameData.GameManager.GraphicQualityManager.SetQualityLevel((GraphicQuality)_graphicQuality);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
