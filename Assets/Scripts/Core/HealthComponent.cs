using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public class HealthComponent : MonoBehaviour
    {
        public int MaxHealth;
        public int CurrentHealth;

        public void Init()
        {
            CurrentHealth = MaxHealth;
        }

        public void AddHealth(int val)
        {
            CurrentHealth += val;
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);

            GameEvent.Instance.UpdateHealthEvent.RaiseEvent((float)CurrentHealth / MaxHealth);
        }
    }
}