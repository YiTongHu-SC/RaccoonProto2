using System;
using UnityEngine;

namespace Core
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class MaterialAutoChange : MonoBehaviour, ISetMaterial
    {
        public Material DefaultMaterial;
        public Material OutlineMaterial;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _spriteRenderer.material = DefaultMaterial;
        }

        public void SetVisible(bool enable)
        {
        }

        public void SetOutline(bool enable)
        {
            _spriteRenderer.material = enable ? OutlineMaterial : DefaultMaterial;
        }

        public void SetAlpha(float alpha)
        {
        }
    }
}