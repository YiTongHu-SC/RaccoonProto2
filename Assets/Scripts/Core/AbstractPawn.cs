using System;
using System.Collections.Generic;
using System.Linq;
using Buff;
using Lean.Pool;
using Matrix;
using Raccoon;
using Raccoon.Abilities;
using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public enum CharacterGroup
    {
        Hero,
        Enemy
    }

    public enum InputMethod
    {
        None,
        Input,
        AI
    }

    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    [RequireComponent(typeof(HealthComponent))]
    public abstract class AbstractPawn : MonoBehaviour, IPoolable
    {
        [SerializeField] public InputMethod InputMethod = InputMethod.None;
        [SerializeField] protected Transform Model;
        [SerializeField] public CharacterGroup Group;
        public Animator Animator { get; private set; }
        public PawnController Controller { get; private set; }
        public HealthComponent Health { get; set; }
        public BuffObject BuffObject { get; set; }
        public Vector2 Position => transform.position;
        protected List<Ability> Abilities;
        public EnergyComponent EnergyComponent { get; set; }
        public HungerAbility Hunger { get; set; }

        protected virtual void Awake()
        {
            Controller = GetComponent<PawnController>();
            Abilities = GetComponents<Ability>().ToList();
            Health = GetComponent<HealthComponent>();
            Animator = Model.GetComponent<Animator>();
            BuffObject = GetComponentInChildren<BuffObject>();
            EnergyComponent = GetComponent<EnergyComponent>();
            Hunger = GetComponent<HungerAbility>();
        }

        protected virtual void Start()
        {
            Abilities.Sort(Comparison);
        }

        private static int Comparison(Ability x, Ability y)
        {
            return y.Order - x.Order;
        }

        public virtual void Init()
        {
            Health.Init();

            switch (InputMethod)
            {
                case InputMethod.Input:
                    foreach (var ability in Abilities)
                    {
                        ability.SetInputManager(GameData.Instance.InputManager);
                    }

                    break;
                case InputMethod.AI:
                    var input = GetComponent<AIInputManager>();
                    foreach (var ability in Abilities)
                    {
                        ability.SetInputManager(input);
                    }

                    break;
            }

            // ability
            foreach (var ability in Abilities)
            {
                ability.SetOwner(this);
                ability.InitAbility();
                ability.ResetInput();
            }

            BuffObject.Init(this);
        }

        public virtual void OnSpawn()
        {
            Init();
        }

        public virtual void OnDespawn()
        {
        }

        protected virtual void FixedUpdate()
        {
            foreach (var ability in Abilities)
            {
                ability.FixedProcessAbility();
            }

            BuffObject.TickBuff();
        }

        protected virtual void Update()
        {
            foreach (var ability in Abilities)
            {
                ability.InternalHandleInput();
                ability.ProcessAbility();
            }
        }


        public T FindAbility<T>() where T : Ability
        {
            // Type searchedAbilityType = typeof(T);
            foreach (Ability ability in Abilities)
            {
                if (ability is T characterAbility)
                {
                    return characterAbility;
                }
            }

            return null;
        }
    }
}