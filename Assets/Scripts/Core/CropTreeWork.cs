using Lean.Pool;
using UnityEngine;

namespace Core
{
    public class CropTreeWork : WorkAbleObject
    {
        [SerializeField] private int RipeTimes = 3;
        [SerializeField] private float RipeDuration = 8;
        private SpriteRenderer _spriteRenderer;
        private float _timer;
        private int _times;

        public override void Awake()
        {
            base.Awake();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public override void Perform()
        {
            base.Perform();
            Debug.Log("FarmLandWork Perform");
            IsWorkAble = false;
            _spriteRenderer.color = Color.yellow;
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            _spriteRenderer.color = Color.magenta;
            _timer = 0;
            _times = 0;
        }

        public override void FixedUpdate()
        {
            if (!IsActive || IsWorkAble)
            {
                return;
            }

            base.FixedUpdate();
            _timer += Time.fixedDeltaTime;
            if (_timer > RipeDuration)
            {
                _times += 1;
                _timer = 0;
                if (_times == RipeTimes)
                {
                    DespawnSelf();
                }
                else
                {
                    IsWorkAble = true;
                    _spriteRenderer.color = Color.magenta;
                }
            }
        }
    }
}