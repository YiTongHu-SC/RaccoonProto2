using System;
using System.Collections;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    /// <summary>
    /// 酿酒桶
    /// 自动收取附近作物，经过一段时间发酵后，价值提升
    /// </summary>
    public class Bucket : Building
    {
        [SerializeField] private long MaxFoodNum = 10;
        [SerializeField] private float CoolDown = 0.3f;
        [SerializeField] private float BaseValueMultiplier = 2;
        private Animator _animator;
        private static readonly int IsOnWork = Animator.StringToHash("IsOnWork");
        private LoopVFX _loopVFX;
        private float WorkTimer { get; set; }
        private bool IsWorking { get; set; }
        private long FoodValue { get; set; }
        private bool IsCoolDown { get; set; }
        private long CurrentFoodNum { get; set; }
        private float CoolDownTimer { get; set; }
        private float _workDuration;

        protected override void Awake()
        {
            base.Awake();
            _animator = GetComponentInChildren<Animator>();
            _loopVFX = GetComponentInChildren<LoopVFX>();
        }

        public override void OnPlacePawn()
        {
            base.OnPlacePawn();
            IsWorking = false;
            WorkTimer = 0;
            FoodValue = 0;
            IsCoolDown = false;
            CoolDownTimer = 0;
            _animator.SetBool(IsOnWork, false);
        }

        public void SetWorkDuration(float duration)
        {
            // 转化为分钟
            _workDuration = duration * 60f;
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            if (IsWorking)
            {
                WorkTimer += deltaTime;
                if (WorkTimer > _workDuration)
                {
                    WorkTimer = 0;
                    IsWorking = false;
                    _animator.SetBool(IsOnWork, false);
                    _loopVFX.Stop();
                    TriggerBounce();
                    GameData.Instance.AddCoins(FoodValue);
                    GameData.Instance.GameUI.ShowAddCoinsDelay(FoodValue, CurrentCell.Coord.Position);
                    FoodValue = 0;
                    CurrentFoodNum = 0;
                }
            }
            else
            {
                if (IsCoolDown)
                {
                    CoolDownTimer += deltaTime;
                    if (CoolDownTimer > CoolDown)
                    {
                        IsCoolDown = false;
                        CoolDownTimer = 0;
                    }
                }

                GetCrop();
            }
        }

        private void GetCrop()
        {
            if (IsCoolDown) return;
            foreach (var cell in Neighbours)
            {
                if (cell.CellHold.IsHolding && cell.CellHold.CurrentPlaceable is Crop
                    {
                        PlantState: PlantStatus.Harvest
                    } crop)
                {
                    if (IsCoolDown) return;
                    IsCoolDown = true;
                    TriggerBounce();
                    crop.TakeFoodOnly();
                    CurrentFoodNum += crop.FoodNum;
                    var value = BaseValueMultiplier * crop.GetFoodValue() *
                                CurrentCell.PlaceableData.TotalBuildingBuffMultiplier;
                    FoodValue += Convert.ToInt64(value);
                    if (CurrentFoodNum >= MaxFoodNum)
                    {
                        IsWorking = true;
                        _animator.SetBool(IsOnWork, true);
                        _loopVFX.Play();
                        return;
                    }
                }
            }
        }

        public override void GetSavingData(out List<string> output)
        {
            base.GetSavingData(out output);
            output.Add(IsWorking.ToString());
            output.Add(IsCoolDown.ToString());
            output.Add(FoodValue.ToString());
            output.Add(WorkTimer.ToString("E"));
            output.Add(CoolDownTimer.ToString("E"));
        }

        public override void CopyFromSavingData(List<string> output, WorkState workState, int progress)
        {
            base.CopyFromSavingData(output, workState, progress);
            IsWorking = Convert.ToBoolean(output[0]);
            IsCoolDown = Convert.ToBoolean(output[1]);
            FoodValue = Convert.ToInt64(output[2]);
            WorkTimer = Convert.ToSingle(output[3]);
            CoolDownTimer = Convert.ToSingle(output[4]);
            if (IsWorking)
            {
                _animator.SetBool(IsOnWork, true);
                StartCoroutine(PlayVfxDelay(0.5f));
            }
        }

        IEnumerator PlayVfxDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            _loopVFX.Play();
            Debug.Log("Loop VFX");
        }
    }
}