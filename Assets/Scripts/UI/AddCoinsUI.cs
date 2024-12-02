using System;
using UnityEngine;

namespace UI
{
    public class AddCoinsUI : AddPropsUI
    {
        public override void SetItem(int itemId, long num)
        {
            Content.text = $"+{Mathf.Round(num):F0}";
        }
    }
}