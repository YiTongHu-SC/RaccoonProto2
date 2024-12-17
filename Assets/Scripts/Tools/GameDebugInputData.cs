using System;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

namespace Raccoon.Tool
{
    public class GameDebugInputData : MonoBehaviour
    {
        [SerializeField] private List<string> DefaultParameters;
        [SerializeField] private List<TMP_InputField> InputList;

        private void Start()
        {
            var num = Mathf.Min(DefaultParameters.Count, InputList.Count);
            for (int i = 0; i < num; i++)
            {
                InputList[i].text = DefaultParameters[i];
            }
        }

        public string GetParameter(int index)
        {
            return InputList[index].text;
        }

        public void Clear()
        {
            foreach (var input in InputList)
            {
                input.text = "";
            }
        }
    }
}