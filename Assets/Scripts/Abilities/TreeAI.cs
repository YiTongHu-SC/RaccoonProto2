using System;
using Core;
using NodeCanvas.BehaviourTrees;

namespace Raccoon.Abilities
{
    public class TreeAI : Ability
    {
        private BehaviourTreeOwner _treeOwner;

        private void Awake()
        {
            _treeOwner = GetComponent<BehaviourTreeOwner>();
        }

        public override void ProcessAbility()
        {
            base.ProcessAbility();
            // _treeOwner.UpdateBehaviour();
        }
    }
}