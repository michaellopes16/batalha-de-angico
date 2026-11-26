using UnityEngine;

namespace Anjico.Caatinga
{
    // Compatibility for existing scenes. Full-body sprites replaced this old rig.
    [DefaultExecutionOrder(-600)]
    public sealed class CajaContinuousGait : MonoBehaviour
    {
        public CaatingaLevel level;
        public Transform rig, body, nearArm, farArm;
        public Transform[] thighs, calves, boots;
        public Vector2[] FootPositions = new Vector2[2];
        public float Phase => 0f;
        public bool Active => false;

        private void Awake() { RestoreFullBody(); enabled = false; }
        private void OnEnable() { RestoreFullBody(); enabled = false; }
        private void OnDisable() { RestoreFullBody(); }

        private void RestoreFullBody()
        {
            if (rig && rig.gameObject != gameObject)
                rig.gameObject.SetActive(false);
            if (level && level.player && level.player.spriteRenderer)
                level.player.spriteRenderer.forceRenderingOff = false;
        }
    }
}
