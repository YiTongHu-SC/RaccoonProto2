using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Raccoon.Core
{
    [ExecuteAlways]
    public class MaterialAutoSetUp : MonoBehaviour, ISetMaterial
    {
        [SerializeField] private bool IsUpdate;
        public float AlphaVal { get; private set; }
        private SpriteRenderer _spriteRenderer;
        private Image _image;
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
        private bool IsUseUI { get; set; }

        private void Start()
        {
            SetUpUVScale();
        }

        private void Init()
        {
            IsUseUI = false;
            var getSp = TryGetComponent(out _spriteRenderer);
            if (!getSp)
            {
                IsUseUI = TryGetComponent(out _image);
            }

            if (Application.isPlaying)
            {
                if (IsUseUI)
                {
                    _material = Instantiate(_image.material);
                    _image.material = _material;
                }
                else
                {
                    _material = _spriteRenderer.material;
                }
            }
            else if (Application.isEditor && !Application.isPlaying)
            {
                _material = IsUseUI ? _image.material : _spriteRenderer.sharedMaterial;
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
            if (!_material || (!_spriteRenderer && !IsUseUI) || (!_image && IsUseUI))
            {
                Init();
            }

            if (IsUseUI)
            {
                _rectMin = _image.sprite.rect.min;
                _rectMax = _image.sprite.rect.max;
                _texSize.x = _image.sprite.texture.width;
                _texSize.y = _image.sprite.texture.height;
            }
            else
            {
                _rectMin = _spriteRenderer.sprite.rect.min;
                _rectMax = _spriteRenderer.sprite.rect.max;
                _texSize.x = _spriteRenderer.sprite.texture.width;
                _texSize.y = _spriteRenderer.sprite.texture.height;
            }

            _material.SetVector(RectMin, _rectMin);
            _material.SetVector(RectMax, _rectMax);
            _material.SetVector(TexSize, _texSize);
            // _material.SetVector(TexScale, (_rectMax - _rectMin) / _texSize);
        }

        private void Reset()
        {
            IsUpdate = false;
            SetUpUVScale();
        }

        public void SetVisible(bool enable)
        {
            SetUpUVScale();
            AlphaVal = enable ? 1 : 0;
            _material.SetFloat(Alpha, AlphaVal);
        }

        public void SetAlpha(float alpha)
        {
            SetUpUVScale();
            AlphaVal = alpha;
            _material.SetFloat(Alpha, AlphaVal);
        }

        public void SetOutline(bool enable)
        {
            SetUpUVScale();
            _material.SetFloat(OutlineThickness, enable ? 1 : 0);
        }
    }
}