using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Tent : Building
    {
        [SerializeField] private Character HeroPrefab;
        [Tooltip("每秒回复体力")] public int StaminaRecoverSpeed = 30;
        private LoopVFX _loopVFX;
        private Character _character;
        public Character Hero => _character;
        private BuildingParameter _buildingParameter;
        public BuildingParameter BuildingParameter => _buildingParameter;
        private int _savedStamina;

        protected override void Awake()
        {
            base.Awake();
            _loopVFX = GetComponentInChildren<LoopVFX>();
        }

        public override void SetItemData(int itemId)
        {
            base.SetItemData(itemId);
            _buildingParameter = GameData.Instance.ItemDataManager.GetBuildingParameter(itemId);
        }

        public override void OnPlacePawn()
        {
            _character = GameData.Instance.SpawnCharacter(HeroPrefab, this.transform);
            _character.SetVisibility(false);
            _character.SetHome(this);
            _character.SetStamina(_savedStamina);
            base.OnPlacePawn();
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            if (!_character.IsOutHome && _character.IsOnRest)
            {
                _character.AddStamina((int)(RaccoonMath.IntRate * StaminaRecoverSpeed * deltaTime));
            }
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            _savedStamina = 0;
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            _character.KillSelfDelay(0);
        }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            if (_character.IsOnRest)
            {
                PlaySmoke();
            }
            else
            {
                StopSmoke();
            }
        }

        private void PlaySmoke()
        {
            _loopVFX.Play();
        }

        private void StopSmoke()
        {
            _loopVFX.Stop();
        }

        public override void GetSavingData(out List<string> output)
        {
            base.GetSavingData(out output);
            output.Add(_character.CurrentStamina.ToString());
        }

        public override void CopyFromSavingData(List<string> output)
        {
            base.CopyFromSavingData(output);
            if (output.Count > 0)
            {
                _savedStamina = Convert.ToInt32(output[0]);
            }
        }
    }
}