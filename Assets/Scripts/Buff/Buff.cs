using System;
using Core;
using Data;
using UnityEngine;

namespace Buff
{
    public enum BuffCountType
    {
        Count,
        Infinite
    }

    public enum BuffSprintType
    {
        LifeTime,
        Infinite
    }

    public abstract class Buff : MonoBehaviour
    {
        public string BuffName;
        public float CoolDown;
        public BuffCountType BuffCountType;
        public BuffSprintType BuffSprintType;
        public int MaxCount; // 0-无限次
        public float MaxLife;
        private int _count;
        private float _timerCoolDown;
        private float _timerLife;
        public bool IsActive { get; set; }
        public BuffObject BuffObj { get; private set; }
        public AbstractPawn Owner => BuffObj.Owner;

        public virtual void Register(BuffObject owner)
        {
            BuffObj = owner;
        }

        public virtual void Init()
        {
            _count = 0;
            _timerCoolDown = 0;
            IsActive = true;
        }

        public virtual void SetBuffData(BuffData buffData)
        {
            BuffName = buffData.BuffName;
            BuffCountType = buffData.BuffCountType;
            BuffSprintType = buffData.BuffSprintType;
            MaxLife = buffData.MaxLife;
            MaxCount = buffData.MaxCount;
            CoolDown = buffData.CoolDown;
        }

        public virtual void Tick()
        {
            if (!IsActive) return;
            _timerCoolDown += Time.fixedDeltaTime;
            if (_timerCoolDown > CoolDown)
            {
                _timerCoolDown = 0;
                Perform();
            }

            switch (BuffSprintType)
            {
                case BuffSprintType.LifeTime:
                    _timerLife += Time.fixedDeltaTime;
                    if (_timerLife > MaxLife)
                    {
                        RemoveSelf();
                    }

                    break;
                case BuffSprintType.Infinite:
                    break;
            }
        }

        protected virtual void Perform()
        {
            if (BuffCountType == BuffCountType.Count)
            {
                _count += 1;
                if (_count == MaxCount)
                {
                    RemoveSelf();
                }
            }
        }

        private void RemoveSelf()
        {
            IsActive = false;
            BuffObj.RemoveBuff(this);
            Debug.Log($"remove buff {BuffName}");
        }
    }
}