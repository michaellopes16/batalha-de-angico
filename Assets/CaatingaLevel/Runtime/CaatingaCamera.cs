using UnityEngine;
namespace Anjico.Caatinga
{
    [DefaultExecutionOrder(100)]
    public sealed class CaatingaCamera : MonoBehaviour
    {
        public Transform target;
        public float minX = 6, maxX = 270;
        Vector3 velocity;
        void LateUpdate()
        {
            if (!target) return;
            Vector3 goal = new Vector3(Mathf.Clamp(target.position.x + 2, minX, maxX), Mathf.Clamp(target.position.y + 1.9f, 3, 14), -10);
            transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, .18f);
        }
    }
}
