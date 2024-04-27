using System;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HealthBarComponent : MonoBehaviour, IPoolable
    {
        [SerializeField] private Image BgImage;
        [SerializeField] private Image ShowImage;
        public float ShowDuration = 3;
        private RectTransform _rectTransform;

        public delegate void Delegate();

        private Delegate _despawnCallback;
        private float _showTimer;
        private Transform _follow;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Init(Transform follow)
        {
            _follow = follow;
        }

        public void OnSpawn()
        {
            _showTimer = 0;
        }

        public void OnDespawn()
        {
        }

        public void OnUpdateHealth(float val)
        {
            ShowImage.fillAmount = val;
        }

        private void Update()
        {
            _showTimer += Time.deltaTime;
            if (_showTimer > ShowDuration)
            {
                Disappear();
            }

            var followScreen = GameData.Instance.Camera.WorldToScreenPoint(_follow.position);
            RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform, followScreen,
                GameData.Instance.Camera,
                out Vector3 pos);
            _rectTransform.position = pos;
        }

        public void DoSomeOnDisappear(Delegate callback)
        {
            _despawnCallback += callback;
        }

        public void Disappear()
        {
            _despawnCallback.Invoke();
            LeanPool.Despawn(this);
        }

        public void Trigger()
        {
            _showTimer = 0;
        }
    }
}