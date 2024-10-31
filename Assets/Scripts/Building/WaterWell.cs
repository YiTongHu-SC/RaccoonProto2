using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public class WaterWell : Building
    {
        [Tooltip("蓄满需要时间（秒）")] public float CoolDown = 10;
        [SerializeField] private float RefreshInterval = 1;
        private static readonly int IsFull = Animator.StringToHash("IsFull");
        private State _current;
        private float _timer;
        private float _coolDownTime;
        private float _refreshTimer;
        private float SpeedUpMultiplier { get; set; }
        private float RefuseRate { get; set; }
        private bool HasRefuse { get; set; }

        private enum State
        {
            Idle,
            Full
        }

        protected override void Start()
        {
            base.Start();
            _coolDownTime = CoolDown;
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            _refreshTimer = 0;
            SpeedUpMultiplier = 1;
            HasRefuse = false;
            RefuseRate = 0;
            SetState(State.Full);
            GameEvent.Instance.OnStaminaRunOut.EventRaised += OnStaminaRunOut;
        }

        private void OnStaminaRunOut()
        {
            if (!HasRefuse) return;
            if (_current == State.Idle) return;
            // 考虑多个水井同时起作用的情况,体力满的情况下不会消耗
            if (GameData.Instance.IsStaminaFull) return;
            GameData.Instance.SetStaminaFull();
            TriggerBounce();
            Debug.Log($"Refuse Water Well Under Rate : {RefuseRate}");
            if (Random.value > RefuseRate) // 有概率不消耗水井
            {
                SetState(State.Idle);
            }
            else
            {
                SetState(State.Full);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            GameEvent.Instance.OnStaminaRunOut.EventRaised -= OnStaminaRunOut;
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            switch (_current)
            {
                case State.Idle:
                    _timer += SpeedUpMultiplier * deltaTime;
                    if (_timer > _coolDownTime)
                    {
                        SetState(State.Full);
                    }

                    break;
            }
        }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            _refreshTimer += deltaTime;
            if (_refreshTimer > RefreshInterval)
            {
                _refreshTimer = 0;
                RefreshSpeedUpMultiplier();
            }
        }

        private void RefreshSpeedUpMultiplier()
        {
            SpeedUpMultiplier = 1;
            RefuseRate = 0;
            HasRefuse = false;
            foreach (var parameter in CellHold.Cell.PlaceableData.BuildingSpecialParameters)
            {
                if (parameter.Key.HasComponent(typeof(WaterDerrick)))
                {
                    SpeedUpMultiplier += parameter.Value;
                }
                else if (parameter.Key.HasComponent(typeof(RefuseWell)))
                {
                    RefuseRate += parameter.Value;
                    HasRefuse = true;
                }
            }

            RefuseRate *= CurrentCell.PlaceableData.TotalBuildingBuffMultiplier;
        }

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            switch (_current)
            {
                case State.Idle:
                    GameEvent.Instance.ShowTipEvent.RaiseEvent("Tip_Restoring");
                    break;
                case State.Full:
                    // 满体力保护
                    if (GameData.Instance.IsStaminaFull)
                    {
                        GameEvent.Instance.ShowTipEvent.RaiseEvent("Tip_StaminaFull");
                        return;
                    }

                    GameData.Instance.SetStaminaFull();
                    TriggerBounce();
                    SetState(State.Idle);
                    break;
            }
        }

        private void SetState(State current)
        {
            _current = current;
            switch (current)
            {
                case State.Idle:
                    Debug.Log("SetState : Idle");
                    PawnAnimator.SetBool(IsFull, false);
                    _timer = 0;
                    break;
                case State.Full:
                    PawnAnimator.SetBool(IsFull, true);
                    TriggerBounce();
                    break;
            }
        }

        public override void GetSavingData(out List<string> output)
        {
            base.GetSavingData(out output);
            output.Add(_timer.ToString("E"));
            output.Add(_current.ToString());
            output.Add(HasRefuse.ToString());
            output.Add(RefuseRate.ToString("E"));
            output.Add(SpeedUpMultiplier.ToString("E"));
        }

        public override void CopyFromSavingData(List<string> output, WorkState workState, int progress)
        {
            base.CopyFromSavingData(output, workState, progress);
            _timer = Convert.ToSingle(output[0]);
            Enum.TryParse(output[1], out State state);
            SetState(state);
            HasRefuse = Convert.ToBoolean(output[2]);
            RefuseRate = Convert.ToSingle(output[3]);
            SpeedUpMultiplier = Convert.ToSingle(output[4]);
        }
    }
}