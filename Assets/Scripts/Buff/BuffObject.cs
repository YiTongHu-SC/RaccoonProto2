using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Data;
using Raccoon;
using UnityEngine;

namespace Buff
{
    public class BuffObject : MonoBehaviour
    {
        public AbstractPawn Owner { get; private set; }
        private List<Buff> _buffs;

        private List<BuffData> _addBuffBuffer;
        private List<Buff> _removeBuffBuffer;
        private bool _buffAdded;

        private void Awake()
        {
            _buffs = GetComponents<Buff>().ToList();
            _addBuffBuffer = new List<BuffData>();
            _removeBuffBuffer = new List<Buff>();
        }

        private void Start()
        {
            foreach (var buff in _buffs)
            {
                buff.Register(this);
                buff.Init();
            }
        }

        private void Register(AbstractPawn owner)
        {
            Owner = owner;
        }

        public void Init(AbstractPawn owner)
        {
            Register(owner);
            _buffAdded = false;
        }

        public void AddBuff(BuffData buffData)
        {
            _addBuffBuffer.Add(buffData);
        }

        private void AddBuffCompo(BuffData buffData)
        {
            Type buffType = Type.GetType(buffData.BuffTypeName);
            var component = gameObject.AddComponent(buffType);
            if (component is Buff buff)
            {
                buff.Register(this);
                buff.Init();
                buff.SetBuffData(buffData);
                _buffs.Add(buff);
            }
        }

        public void RemoveBuff(Buff buff)
        {
            _removeBuffBuffer.Add(buff);
        }

        public void TickBuff()
        {
            foreach (var buff in _buffs)
            {
                buff.Tick();
            }
        }

        private void LateUpdate()
        {
            foreach (var buffData in _addBuffBuffer)
            {
                AddBuffCompo(buffData);
            }

            foreach (var buff in _removeBuffBuffer)
            {
                _buffs.Remove(buff);
            }

            _addBuffBuffer.Clear();
            _removeBuffBuffer.Clear();
        }
    }
}