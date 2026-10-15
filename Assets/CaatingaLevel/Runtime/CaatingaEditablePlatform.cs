using UnityEngine;

namespace Anjico.Caatinga
{
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(BoxCollider2D))]
    public sealed class CaatingaEditablePlatform : MonoBehaviour
    {
        [Min(1)] public float largura = 8.96f;
        [Range(.15f, 2)] public float espessuraVisual = .6f;
        [Min(.05f)] public float espessuraColisao = .28f;
        public bool atravessarPorBaixo = true;
        public Sprite esquerda, centro, direita;
        public Material material;
        public int ordem = 7;
        bool pending;
        void OnEnable() { pending = true; }
        void OnValidate() { pending = true; }
        void Update() { if (pending) { pending = false; Rebuild(); } }

        public void Rebuild()
        {
            if (!esquerda || !centro || !direita) return;
            largura = Mathf.Max(1, largura);
            var root = transform.Find("Visual automático");
            if (!root) { root = new GameObject("Visual automático").transform; root.SetParent(transform, false); }
            root.localPosition = Vector3.zero; root.localScale = new Vector3(1, espessuraVisual, 1);
            float cap = Mathf.Min(esquerda.bounds.size.x, largura * .28f);
            float middle = largura - 2 * cap, unit = Mathf.Max(.1f, centro.bounds.size.x);
            int count = Mathf.CeilToInt(middle / unit), index = 0;
            Draw(root, index++, esquerda, -largura / 2 + cap / 2, cap);
            for (int i = 0; i < count; i++) {
                float w = Mathf.Min(unit, middle - i * unit);
                Draw(root, index++, centro, -largura / 2 + cap + i * unit + w / 2, w);
            }
            Draw(root, index++, direita, largura / 2 - cap / 2, cap);
            for (int i = index; i < root.childCount; i++) root.GetChild(i).gameObject.SetActive(false);
            var box = GetComponent<BoxCollider2D>(); box.size = new Vector2(largura, espessuraColisao);
            box.offset = new Vector2(0, -espessuraColisao / 2); box.usedByEffector = atravessarPorBaixo;
            var eff = GetComponent<PlatformEffector2D>();
            if (atravessarPorBaixo && !eff) eff = gameObject.AddComponent<PlatformEffector2D>();
            if (eff) { eff.enabled = atravessarPorBaixo; eff.useOneWay = true; eff.useOneWayGrouping = true; eff.surfaceArc = 170; }
            var rb = GetComponent<Rigidbody2D>();
            if (!rb) { rb = gameObject.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Static; }
        }

        void Draw(Transform root, int index, Sprite sprite, float x, float width)
        {
            Transform child;
            if (index < root.childCount) child = root.GetChild(index);
            else { child = new GameObject("Trecho " + index, typeof(SpriteRenderer)).transform; child.SetParent(root, false); }
            child.gameObject.SetActive(true);
            child.localPosition = new Vector3(x, 0, 0);
            child.localScale = new Vector3(width / sprite.bounds.size.x, 1, 1);
            var sr = child.GetComponent<SpriteRenderer>(); sr.sprite = sprite; sr.drawMode = SpriteDrawMode.Simple;
            sr.sharedMaterial = material; sr.sortingOrder = ordem;
        }
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan; Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(new Vector3(0, -espessuraColisao / 2, 0), new Vector3(largura, espessuraColisao, 0));
        }
    }
}
