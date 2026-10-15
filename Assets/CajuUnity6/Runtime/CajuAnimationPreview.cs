using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace CajuUnity6
{
    public enum CajuAction { Parado, Andando, Correndo, Pulando, Dash, Abaixando, Atacando, Dano, Celebrando, Deslizando }
    public class CajuAnimationPreview : MonoBehaviour
    {
        public Animator animator;
        public SpriteRenderer spriteRenderer;
        public bool enableKeyboard = true;
        public bool showButtons = true;
        float lockedUntil;
        void Update()
        {
            if (!enableKeyboard || animator == null || Time.time < lockedUntil) return;
            bool left = false, right = false, run = false, crouch = false;
            int once = -1;
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k != null) {
                left = k.aKey.isPressed || k.leftArrowKey.isPressed; right = k.dKey.isPressed || k.rightArrowKey.isPressed;
                run = k.leftShiftKey.isPressed; crouch = k.sKey.isPressed || k.downArrowKey.isPressed;
                if (k.spaceKey.wasPressedThisFrame) once = 3;
                if (k.qKey.wasPressedThisFrame) once = 4;
                if (k.jKey.wasPressedThisFrame) once = 6;
                if (k.hKey.wasPressedThisFrame) once = 7;
                if (k.vKey.wasPressedThisFrame) once = 8;
                if (k.eKey.wasPressedThisFrame) once = 9;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow); right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
            run = Input.GetKey(KeyCode.LeftShift); crouch = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
            if (Input.GetKeyDown(KeyCode.Space)) once = 3;
            if (Input.GetKeyDown(KeyCode.Q)) once = 4;
            if (Input.GetKeyDown(KeyCode.J)) once = 6;
            if (Input.GetKeyDown(KeyCode.H)) once = 7;
            if (Input.GetKeyDown(KeyCode.V)) once = 8;
            if (Input.GetKeyDown(KeyCode.E)) once = 9;
#endif
            if (once >= 0) { PlayAction((CajuAction)once); return; }
            if (spriteRenderer != null && left != right) spriteRenderer.flipX = left;
            animator.SetInteger("Acao", crouch ? 5 : (left != right ? (run ? 2 : 1) : 0));
        }
        public void PlayAction(CajuAction action)
        {
            if (animator == null) return;
            animator.SetInteger("Acao", (int)action);
            // Explicit play allows previewing the same non-looped action repeatedly.
            string[] states = {"parado", "andando", "correndo", "pulando", "dash", "abaixando", "atacando", "dano", "celebrando", "deslizando"};
            animator.Play(states[(int)action], 0, 0);
            lockedUntil = Time.time + .75f;
        }
        void OnGUI()
        {
            if (!showButtons) return;
            GUILayout.BeginArea(new Rect(12, 12, 210, 340), GUI.skin.box);
            GUILayout.Label("Caju • prévia de animações");
            foreach (CajuAction action in System.Enum.GetValues(typeof(CajuAction)))
                if (GUILayout.Button(action.ToString())) PlayAction(action);
            GUILayout.EndArea();
        }
    }
}
