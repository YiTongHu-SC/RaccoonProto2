using UI;
using UnityEngine;

public class AdjustAspectRatio : MonoBehaviour
{
    public GameObject mainButtons;
    public GameObject stamina;
    public GameObject taskCollectCoins;
    public GameObject taskCollectItems;
    public GameObject removeButton;
    public GameObject dateDisplay;
    public GameObject cancleOpenButton;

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

        SetRectTransform(mainButtons, AdjustForward.LEFT);
        SetRectTransform(stamina, AdjustForward.RIGHT);
        SetRectTransform(taskCollectCoins, AdjustForward.RIGHT);
        SetRectTransform(taskCollectItems, AdjustForward.RIGHT);
        SetRectTransform(removeButton, AdjustForward.LEFT);
        SetRectTransform(dateDisplay, AdjustForward.RIGHT);
        SetRectTransform(cancleOpenButton, AdjustForward.LEFT);
    }

    private void SetRectTransform(GameObject gameObj, AdjustForward forward)
    {
        var offset = forward == AdjustForward.LEFT
            ? xOffset * -1
            : xOffset;

        if (scale < 1.3334)
            offset = 0;
        else if (scale < 1.7778)
            offset *= 0.2f;
        else if (scale < 1.95)
            offset *= 0.85f;
        else if (scale > 2.1)
            offset *= 1.2f;

        var rect = gameObj.GetComponent<RectTransform>();
        var currPos = rect.anchoredPosition;

        rect.anchoredPosition = new Vector2(currPos.x + offset, currPos.y);
    }

    private enum AdjustForward
    {
        LEFT,
        RIGHT
    }
}
