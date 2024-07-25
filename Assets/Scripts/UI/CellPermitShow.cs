using System;
using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public enum PermitStatus
    {
        Permitted,
        NotPermitted
    }

    public class CellPermitShow : MonoBehaviour, IPoolable
    {
        [SerializeField] private SpriteRenderer MainSprite;
        [SerializeField] private Color PermitColor;
        [SerializeField] private Color NotPermitColor;
        public bool IsAlive { get; set; }

        private void SetPos(Vector3 pos)
        {
            transform.position = pos;
        }

        public void OnSpawn()
        {
            IsAlive = true;
        }

        public void OnDespawn()
        {
            IsAlive = false;
        }

        private void Update()
        {
            switch (GameData.Instance.CurrentPlace)
            {
                case ItemType.Land:
                case ItemType.Building:
                    UpdatePos();
                    break;
                default:
                    if (!GameData.Instance.GameManager.GamePaused)
                    {
                        UpdatePos();
                    }

                    break;
            }
        }

        public void KillSelf()
        {
            LeanPool.Despawn(this);
        }

        public void SetStatus(PermitStatus status)
        {
            switch (status)
            {
                case PermitStatus.Permitted:
                    MainSprite.color = PermitColor;
                    break;
                case PermitStatus.NotPermitted:
                    MainSprite.color = NotPermitColor;
                    break;
            }
        }

        public void UpdatePos()
        {
            SetPos(GameData.Instance.GamePlayerInput.CurrentCoord.Position);
        }
    }
}