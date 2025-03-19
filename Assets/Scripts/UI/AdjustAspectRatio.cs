using System.Collections.Generic;

using UnityEngine;

public class AdjustAspectRatio : MonoBehaviour
{
    /// <summary>
    /// 待适配的元素
    /// </summary>
    public List<GameObject> gameObjects;
    /// <summary>
    /// 标准偏移值
    /// </summary>
    public float xOffset;

    private int scale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HandleAspectRatioAdaptation();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void HandleAspectRatioAdaptation()
    {
        scale = Screen.width / Screen.height;

        gameObjects.ForEach(obj => 
        { 
            Adapt(obj);
        });
    }

    private void Adapt(GameObject gameObj)
    {
        var rect = gameObj.GetComponent<RectTransform>();
        var currPos = rect.anchoredPosition;
        var offset = rect.pivot.x == 0
            ? xOffset
            : xOffset * -1;

        if (scale < 1.3334)
            offset = 0;
        else if (scale < 1.7778)
            offset *= 0.2f;
        else if (scale < 1.95)
            offset *= 0.85f;
        else if (scale > 2.1)
            offset *= 1.2f;

        rect.anchoredPosition = new Vector2(currPos.x + offset, currPos.y);
    }
}
