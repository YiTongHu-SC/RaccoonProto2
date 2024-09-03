using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class MainUICloudMove : MonoBehaviour
    {
        [SerializeField] private float MoveSpeed = 1;
        [SerializeField] private float RightPosX;
        [SerializeField] private float LeftPosX;
        [SerializeField] private List<RectTransform> Clouds;

        private void Update()
        {
            foreach (var cloud in Clouds)
            {
                cloud.anchoredPosition += MoveSpeed * Time.deltaTime * Vector2.right;
                if (cloud.anchoredPosition.x > RightPosX)
                {
                    cloud.anchoredPosition = new Vector2(LeftPosX, cloud.anchoredPosition.y);
                }
            }
        }
    }
}