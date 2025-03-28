using UnityEngine;
using UnityEngine.UI;

public class LoadingEffectUI : MonoBehaviour
{
    public GameObject radish;
    public GameObject[] arrows;
    public float rotationSpeed = 90.0f; // Ã¿ÃëÐý×ª90¶È
    public float changeTime = 1f; //

    private RectTransform radishRect;
    private RectTransform[] arrowsRects = new RectTransform[5];
    private Image[] arrowsImages = new Image[5];
    private int index = 0;
    private float timeSum = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        radishRect = radish.GetComponent<RectTransform>();
        for (int i = 0; i < arrows.Length; i++)
        {
            arrowsRects[i] = arrows[i].GetComponent<RectTransform>();
            arrowsImages[i] = arrows[i].GetComponent<Image>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        var dt = Time.deltaTime;

        timeSum += dt;
        radishRect.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        if (timeSum > changeTime)
        {
            timeSum = 0;
            ++index;

            if (index == arrows.Length)
                index = 0;

            for (int i = 0; i < arrows.Length; i++)
            {
                arrowsImages[i].color = i == index
                    ? Color.white
                    : Color.red;
            }
        }
    }
}
