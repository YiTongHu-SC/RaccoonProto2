using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class WaterWell : Placeable
    {
        [Tooltip("蓄满需要时间（分钟）")] public float CoolDown = 1;

        private static readonly int IsFull = Animator.StringToHash("IsFull");
        private State _current;
        private float _timer;
        private float _coolDownTime;

        private enum State
        {
            Idle,
            Full
        }

        protected override void Start()
        {
            base.Start();
            _coolDownTime = CoolDown * 60;
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            SetState(State.Full);
            // GameEvent.Instance.OnStaminaRunOut.EventRaised += OnStaminaRunOut;
        }

        // private void OnStaminaRunOut()
        // {
        //     if (_current == State.Idle) return;
        //     // 考虑多个水井同时起作用的情况,体力满的情况下不会消耗
        //     if (GameData.Instance.IsStaminaFull) return;
        //     GameData.Instance.SetStaminaFull();
        //     TriggerBounce();
        //     SetState(State.Idle);
        // }

        public override void OnDespawn()
        {
            base.OnDespawn();
            // GameEvent.Instance.OnStaminaRunOut.EventRaised -= OnStaminaRunOut;
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            switch (_current)
            {
                case State.Idle:
                    _timer += deltaTime;
                    if (_timer > _coolDownTime)
                    {
                        SetState(State.Full);
                    }

                    break;
            }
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
                    PawnAnimator.SetBool(IsFull, false);
                    _timer = 0;
                    break;
                case State.Full:
                    PawnAnimator.SetBool(IsFull, true);
                    TriggerBounce();
                    break;
            }
        }
    }
}