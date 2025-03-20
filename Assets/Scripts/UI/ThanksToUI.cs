using System;
using Lean.Pool;
using Raccoon;
using UnityEngine;

namespace UI
{
    public class ThanksToUI : MonoBehaviour
    {
        [SerializeField] private ThanksToData ThanksToData;
        [SerializeField] ThanksContent ThanksContentPrefab;
        [SerializeField] private Transform Socket;
        public Transform ContentSocket;
        public float ChildHeight = 60;
        public float ChildSpace = 20;

        private void Start()
        {
            Init();
        }

        private void Init()
        {
            foreach (var content in ThanksToData.Contents)
            {
                var thanksContent = LeanPool.Spawn(ThanksContentPrefab, Socket);
                thanksContent.SetContent(content);
            }

            // TODO: 计算所需高度，设置Content尺寸
            // 设置ContentSocket的rect transform 的Height = n*(ChildHeight + ChildSpace)
            var totalHeight = Socket.childCount * (ChildHeight + ChildSpace);
            var rect = ContentSocket.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, totalHeight);
        }
    }
}