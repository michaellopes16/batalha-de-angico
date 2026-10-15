using UnityEngine;

namespace Caju.Plataformas
{
    [ExecuteAlways]
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public sealed class CajuPlataformaContinua : MonoBehaviour
    {
        [Min(4.49f)] public float largura = 6.72f;
        [Tooltip("Altura do desenho em unidades da Unity. A altura original das faixas deste pacote é 1.84.")]
        [Min(0.01f)] public float altura = 1.84f;
        [Tooltip("Profundidade do colisor na altura original do sprite. Acompanha proporcionalmente o campo Altura.")]
        [Min(0.01f)] public float profundidadeColisor = 1.76f;
        public bool usarColisor = true;
        MaterialPropertyBlock propriedades;

        void OnEnable() { Atualizar(); }
        void OnValidate() { Atualizar(); }

        public void Atualizar()
        {
            var visual = GetComponent<SpriteRenderer>();
            if (visual == null || visual.sprite == null) return;
            var sprite = visual.sprite;
            float minimo = (sprite.border.x + sprite.border.z) / sprite.pixelsPerUnit;
            largura = Mathf.Max(largura, Mathf.Max(4.49f, minimo + 0.01f));
            altura = Mathf.Max(0.01f, altura);
            float alturaOriginal = sprite.rect.height / sprite.pixelsPerUnit;
            visual.drawMode = SpriteDrawMode.Sliced;
            visual.size = new Vector2(largura, altura);
            if (propriedades == null) propriedades = new MaterialPropertyBlock();
            visual.GetPropertyBlock(propriedades);
            propriedades.SetFloat("_PlatformWidth", largura);
            propriedades.SetFloat("_PixelsPerUnit", sprite.pixelsPerUnit);
            propriedades.SetFloat("_TextureWidth", sprite.texture.width);
            propriedades.SetFloat("_TilePixels", 224f);
            propriedades.SetFloat("_BlendPixels", 32f);
            visual.SetPropertyBlock(propriedades);

            var colisor = GetComponent<BoxCollider2D>();
            if (colisor == null) return;
            colisor.enabled = usarColisor;
            float profundidade = Mathf.Max(0.01f, profundidadeColisor * altura / alturaOriginal);
            colisor.size = new Vector2(largura, profundidade);
            // The sprite pivot is aligned to the walkable surface, above the rock face.
            colisor.offset = new Vector2(0f, -colisor.size.y * 0.5f);
        }
    }
}
