using UnityEngine;
namespace Anjico.Caatinga
{
    [DefaultExecutionOrder(200)]
    public sealed class CaatingaParallax : MonoBehaviour
    {
        public Transform cameraTransform;
        [Range(0,1)] public float speed = .3f;
        public float width;
        Vector3 origin, cameraOrigin;
        void Start() { origin = transform.position; cameraOrigin = cameraTransform.position; }
        void LateUpdate()
        {
            Vector3 delta = cameraTransform.position - cameraOrigin;
            float x = origin.x + delta.x * (1 - speed);
            if (width > 0) x += Mathf.Round((cameraTransform.position.x - x) / width) * width;
            transform.position = new Vector3(x, origin.y + delta.y, origin.z);
        }
    }
}
