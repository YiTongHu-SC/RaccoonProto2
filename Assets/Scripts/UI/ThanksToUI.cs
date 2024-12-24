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
        }
    }
}