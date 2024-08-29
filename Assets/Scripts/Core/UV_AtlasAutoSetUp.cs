using System;
using UnityEngine;

namespace Raccoon.Core
{
    public class UV_AtlasAutoSetUp : MonoBehaviour
    {
        [SerializeField] private bool IsUpdate;
        private SpriteRenderer _spriteRenderer;
        private Material _material;
        private static readonly int AtlasScale = Shader.PropertyToID("_AtlasScale");
        private Vector2 _atlasScale;
        private Vector2 _rectMin;
        private Vector2 _rectMax;
        private Vector2 _texSize;
        private static readonly int RectMin = Shader.PropertyToID("_RectMin");
        private static readonly int RectMax = Shader.PropertyToID("_RectMax");
        private static readonly int TexSize = Shader.PropertyToID("_TexSize");

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _material = _spriteRenderer.material;
        }

        private void Start()
        {
            SetUpUVScale();
        }

        private void Update()
        {
            if (IsUpdate)
            {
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
        }

        [ContextMenu("UVScalePreview")]
        void UVScalePreview()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _material = _spriteRenderer.sharedMaterial;
            SetUpUVScale();
        }
    }
}