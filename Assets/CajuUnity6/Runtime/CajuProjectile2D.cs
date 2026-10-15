using UnityEngine;

// Implemente esta interface no seu sistema de vida para receber a pedra.
public interface ICajuDamageable2D
{
    void ReceberDano(int amount, Vector2 hitDirection);
}

// Pedra cinemática: varre todo o caminho por física 2D, sem depender de Rigidbody no projétil.
public class CajuProjectile2D : MonoBehaviour
{
    readonly RaycastHit2D[] hits = new RaycastHit2D[32];
    Rigidbody2D owner;
    Vector2 direction;
    float speed, expiresAt, radius;
    public bool spiritual;
    int damage;
    ContactFilter2D filter;
    bool launched;
    static Sprite fallbackSprite;

    public void Launch(Rigidbody2D shooter, Vector2 travelDirection, float travelSpeed,
        float lifetime, float collisionRadius, int hitDamage, LayerMask layers,
        Sprite art, int sortingLayer, int sortingOrder)
    {
        owner = shooter;
        direction = travelDirection.normalized;
        speed = Mathf.Max(0.1f, travelSpeed);
        expiresAt = Time.time + Mathf.Max(0.1f, lifetime);
        radius = Mathf.Max(0.01f, collisionRadius);
        damage = Mathf.Max(1, hitDamage);
        filter = new ContactFilter2D();
        filter.SetLayerMask(layers);
        filter.useTriggers = true;
        var renderer = GetComponent<SpriteRenderer>();
        if (renderer == null) renderer = gameObject.AddComponent<SpriteRenderer>();
        if (art != null) renderer.sprite = art;
        else if (renderer.sprite == null)
        {
            if (fallbackSprite == null)
            {
                // Discreto círculo de fallback; substitua projectileSprite pela arte desejada.
                var texture = new Texture2D(12, 12, TextureFormat.RGBA32, false);
                for (int y = 0; y < 12; y++)
                    for (int x = 0; x < 12; x++)
                        texture.SetPixel(x, y, (new Vector2(x - 5.5f, y - 5.5f)).sqrMagnitude <= 28 ?
                            new Color(0.48f, 0.37f, 0.25f, 1f) : Color.clear);
                texture.Apply();
                fallbackSprite = Sprite.Create(texture, new Rect(0, 0, 12, 12), new Vector2(.5f, .5f), 120);
            }
            renderer.sprite = fallbackSprite;
        }
        renderer.sortingLayerID = sortingLayer;
        renderer.sortingOrder = sortingOrder;
        launched = true;
    }

    void FixedUpdate()
    {
        if (!launched) return;
        if (Time.time >= expiresAt) { launched = false; Destroy(gameObject); return; }
        Vector2 origin = transform.position;
        float distance = speed * Time.fixedDeltaTime;
        int count = Physics2D.CircleCast(origin, radius, direction, filter, hits, distance);
        // Cast results are sorted by distance. Ignore shooter, projectile and unrelated trigger zones.
        for (int i = 0; i < count; i++)
        {
            var collider = hits[i].collider;
            if (collider == null || collider.transform.IsChildOf(transform)) continue;
            if (owner != null && (collider.attachedRigidbody == owner || collider.transform.IsChildOf(owner.transform))) continue;
            ICajuDamageable2D receiver = null;
            foreach (var component in collider.GetComponentsInParent<MonoBehaviour>())
                if (component is ICajuDamageable2D target && component.isActiveAndEnabled) { receiver = target; break; }
            if (collider.isTrigger && receiver == null) continue;
            launched = false;
            if(spiritual && receiver is Anjico.Caatinga.CaatingaEnemy ghost)ghost.ReceberDanoEspiritual(damage,direction);
            else if (receiver != null) receiver.ReceberDano(damage, direction);
            transform.position = hits[i].centroid;
            Destroy(gameObject);
            return;
        }
        transform.position = origin + direction * distance;
    }
}
