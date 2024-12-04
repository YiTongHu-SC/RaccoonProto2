using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public class RandomLandShow : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        private float _seedVal;
        private float _weight;

        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        public void SetLand(HexCellState cellState)
        {
            switch (cellState)
            {
                case HexCellState.Locked:
                    _seedVal = Random.value * GameConfig.Instance.MapSpriteData.TotalWeightLocked;
                    _weight = 0f;
                    foreach (var landRndData in GameConfig.Instance.MapSpriteData.SeaLandLocked)
                    {
                        _weight += landRndData.Weight;
                        if (_seedVal < _weight)
                        {
                            _spriteRenderer.sprite = landRndData.Image;
                            return;
                        }
                    }

                    _spriteRenderer.sprite = GameConfig.Instance.MapSpriteData.SeaLandLocked[0].Image;
                    break;
                case HexCellState.Static:
                    _seedVal = Random.value * GameConfig.Instance.MapSpriteData.TotalWeightStatic;
                    _weight = 0f;
                    foreach (var landRndData in GameConfig.Instance.MapSpriteData.SeaLandStatic)
                    {
                        _weight += landRndData.Weight;
                        if (_seedVal < _weight)
                        {
                            _spriteRenderer.sprite = landRndData.Image;
                            return;
                        }
                    }

                    _spriteRenderer.sprite = GameConfig.Instance.MapSpriteData.SeaLandStatic[0].Image;
                    break;
                case HexCellState.DeActive:
                case HexCellState.UnLocked:
                    _seedVal = Random.value * GameConfig.Instance.MapSpriteData.TotalWeightGrass;
                    _weight = 0f;
                    foreach (var landRndData in GameConfig.Instance.MapSpriteData.GrassLand)
                    {
                        _weight += landRndData.Weight;
                        if (_seedVal < _weight)
                        {
                            _spriteRenderer.sprite = landRndData.Image;
                            return;
                        }
                    }

                    _spriteRenderer.sprite = GameConfig.Instance.MapSpriteData.GrassLand[0].Image;
                    break;
                case HexCellState.UnLockAble:
                    _seedVal = Random.value * GameConfig.Instance.MapSpriteData.TotalWeightUnlockAble;
                    _weight = 0f;
                    foreach (var landRndData in GameConfig.Instance.MapSpriteData.SeaLandUnlockAble)
                    {
                        _weight += landRndData.Weight;
                        if (_seedVal < _weight)
                        {
                            _spriteRenderer.sprite = landRndData.Image;
                            return;
                        }
                    }

                    _spriteRenderer.sprite = GameConfig.Instance.MapSpriteData.SeaLandUnlockAble[0].Image;
                    break;
            }
        }

        public void SetShow(bool enable)
        {
            _spriteRenderer.enabled = enable;
        }
    }
}