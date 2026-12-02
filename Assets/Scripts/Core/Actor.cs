using UnityEngine;

namespace CoreEscape
{
    public abstract class Actor : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float speed = 5f;
        public float Speed => speed;

        protected float DistanceSquaredTo(Vector3 point)
        {
            return (point - transform.position).sqrMagnitude;
        }
    }
}
