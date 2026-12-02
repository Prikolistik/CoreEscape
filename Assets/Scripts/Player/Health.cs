using System;
using UnityEngine;

namespace CoreEscape
{
    public sealed class Health : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maximumHealth = 100;
        [SerializeField] private AudioSource feedback;
        [SerializeField] private AudioClip hurtSound;
        public int Current { get; private set; }
        public int Maximum => maximumHealth;
        public event Action Changed;

        private void Awake() => Current = maximumHealth;

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || Current == 0)
                return;

            Current = Mathf.Max(0, Current - amount);
            feedback.PlayOneShot(hurtSound);
            Changed?.Invoke();
        }
    }
}
