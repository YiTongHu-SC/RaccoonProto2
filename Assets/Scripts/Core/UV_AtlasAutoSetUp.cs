using System;
using UnityEngine;

namespace Raccoon.Core
{
    [ExecuteAlways]
    public class UV_AtlasAutoSetUp : MonoBehaviour
    {
        [SerializeField] private bool IsUpdate;
        private SpriteRenderer _spriteRenderer;
        private Material _material;
        private Vector2 _atlasScale;
        private Vector2 _rectMin;
        private Vector2 _rectMax;
        private Vector2 _texSize;
        private static readonly int RectMin = Shader.PropertyToID("_RectMin");
        private static readonly int RectMax = Shader.PropertyToID("_RectMax");
        private static readonly int TexSize = Shader.PropertyToID("_TexSize");
        private static readonly int TexScale = Shader.PropertyToID("_TexScale");

        private void OnEnable()
        {
            Init();
            SetUpUVScale();
        }

        private void Init()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (Application.isEditor)
            {
                _material = _spriteRenderer.sharedMaterial;
            }
            else if (Application.isPlaying)
            {
                _material = _spriteRenderer.material;
            }
        }

        private void Update()
        {
            if ((IsUpdate && Application.isPlaying) || (IsUpdate && Application.isEditor))
            {
                if (!_spriteRenderer || !_material)
                {
                    Init();
                }

                SetUpUVScale();
            }
        }

        private void SetUpUVScale()
        {
            _rectMin = _spriteRenderer.sprite.rect.min;
            _rectMax = _spriteRenderer.sprite.rect.max;
            _texSize.x = _spriteRenderer.sprite.texture.width;
            _texSize.y = _spriteRenderer.sprite.texture.height;
            _material.SetVector(RectMin, _rectMin);
            _material.SetVector(RectMax, _rectMax);
            _material.SetVector(TexSize, _texSize);
            _material.SetVector(TexScale, (_rectMax - _rectMin) / _texSize);
            var pawn = GetComponentInParent<Pawn>();
            if (pawn)
            {
                Debug.Log($"{pawn.gameObject.name} Scale:{(_rectMax.x - _rectMin.x) / _texSize.x}");
            }
        }

        private void Reset()
        {
            IsUpdate = false;
            Init();
            SetUpUVScale();
        }
    }
}