using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Raccoon.Tool
{
    public class GameDebugInputData : MonoBehaviour
    {
        [SerializeField] private List<TMP_InputField> InputList;

        public string GetParameter(int index)
        {
            return InputList[index].text;
        }
    }
}