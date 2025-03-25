using I2.Loc;
using UnityEngine;

namespace UI
{
    public class LoadingShowTip : MonoBehaviour
    {
        [SerializeField] private Localize Tip;

        public void ShowTip(string tipTerm)
        {
            Tip.Term = tipTerm;
        }
    }
}