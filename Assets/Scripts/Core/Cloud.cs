using System;
using UnityEngine;

namespace Raccoon.Core
{
    public class Cloud : MonoBehaviour
    {
        private MaterialAutoSetUp _materialAutoSetUp;

        private void Awake()
        {
            _materialAutoSetUp = GetComponent<MaterialAutoSetUp>();
        }

        private void Start()
        {
            _materialAutoSetUp.SetAlpha(0.2f);
        }
    }
}