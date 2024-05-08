using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
    [Category("Custom")]
    public class SubtractVector2 : ActionTask
    {
        [BlackboardOnly] 
        public BBParameter<Vector2> valueA;
        public BBParameter<Vector2> valueB;
        public BBParameter<Vector2> valueC;

        protected override string info
        {
            get { return valueC + "=" + valueA + " - " + valueB; }
        }

        protected override void OnExecute()
        {
            valueC.value = valueA.value - valueB.value;
            EndAction();
        }
    }
}