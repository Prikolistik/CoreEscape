using UnityEngine;

namespace CoreEscape
{
    [RequireComponent(typeof(Collider))]
    public sealed class Crystal : MonoBehaviour
    {
        [SerializeField] private float spinSpeed = 75f;
        [SerializeField] private float bobHeight = 0.13f;
        [SerializeField] private ParticleSystem collectEffect;
        [SerializeField] private AudioClip collectSound;
        private Vector3 restPosition;
        private GameManager game;
        private bool collected;

        public void SetGame(GameManager owner) => game = owner;

        private void Start() => restPosition = transform.localPosition;

        private void Update()
        {
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
            transform.localPosition = restPosition + Vector3.up * (Mathf.Sin(Time.time * 2.8f) * bobHeight);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected || game == null || !other.TryGetComponent<PlayerController>(out _))
                return;

            collected = true;
            Instantiate(collectEffect, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(collectSound, transform.position, 0.8f);
            game.CollectCrystal();
            Destroy(gameObject);
        }
    }
}
