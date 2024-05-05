using UnityEngine;

namespace Core
{
    public class FarmLandWork : WorkAbleObject
    {
        private SpriteRenderer _spriteRenderer;

        public override void Awake()
        {
            base.Awake();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public override void Perform()
        {
            base.Perform();
            Debug.Log("FarmLandWork Perform");
            _spriteRenderer.color = Color.green;
            IsWorkAble = false;
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            _spriteRenderer.color = Color.magenta;
        }
    }
}