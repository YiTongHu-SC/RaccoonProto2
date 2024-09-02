using System;
using UnityEngine;

namespace Raccoon.Core
{
    [ExecuteAlways]
    public class MaterialAutoSetUp : MonoBehaviour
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
        private static readonly int Alpha = Shader.PropertyToID("_Alpha");
        private static readonly int OutlineThickness = Shader.PropertyToID("_OutlineThickness");

        private void Start()
        {
            SetUpUVScale();
        }

        private void Init()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (Application.isPlaying)
            {
                // _spriteRenderer.material = Instantiate(_spriteRenderer.sharedMaterial);
                _material = _spriteRenderer.material;
            }
            else if (Application.isEditor && !Application.isPlaying)
            {
                _material = _spriteRenderer.sharedMaterial;
            }
        }

        private void Update()
        {
            if ((IsUpdate && Application.isPlaying) || (IsUpdate && Application.isEditor && !Application.isPlaying))
            {
                SetUpUVScale();
            }
        }

        private void SetUpUVScale()
        {
            if (!_spriteRenderer || !_material)
            {
                Init();
            }

            _rectMin = _spriteRenderer.sprite.rect.min;
            _rectMax = _spriteRenderer.sprite.rect.max;
            _texSize.x = _spriteRenderer.sprite.texture.width;
            _texSize.y = _spriteRenderer.sprite.texture.height;
            _material.SetVector(RectMin, _rectMin);
            _material.SetVector(RectMax, _rectMax);
            _material.SetVector(TexSize, _texSize);
            _material.SetVector(TexScale, (_rectMax - _rectMin) / _texSize);
        }

        private void Reset()
        {
            IsUpdate = false;
            SetUpUVScale();
        }

        public void SetVisible(bool enable)
        {
            SetUpUVScale();
            _material.SetFloat(Alpha, enable ? 1 : 0);
        }

        public void SetAlpha(float alpha)
        {
            SetUpUVScale();
            _material.SetFloat(Alpha, alpha);
        }

        public void SetOutline(bool enable)
        {
            SetUpUVScale();
            _material.SetFloat(OutlineThickness, enable ? 1 : 0);
        }
    }
}