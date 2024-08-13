using UnityEngine;

namespace UI
{
    public enum PermitStatus
    {
        Permitted,
        NotPermitted,
        DeActive
    }

    public class CellPermitShow : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer MainSprite;
        [SerializeField] private Color PermitColor;
        [SerializeField] private Color NotPermitColor;
        public PermitStatus PermitStatus { get; private set; }

        public void SetStatus(PermitStatus status)
        {
            PermitStatus = status;
            switch (status)
            {
                case PermitStatus.Permitted:
                    MainSprite.gameObject.SetActive(true);
                    MainSprite.color = PermitColor;
                    break;
                case PermitStatus.NotPermitted:
                    MainSprite.gameObject.SetActive(true);
                    MainSprite.color = NotPermitColor;
                    break;
                case PermitStatus.DeActive:
                    MainSprite.gameObject.SetActive(false);
                    break;
            }
        }
    }
}