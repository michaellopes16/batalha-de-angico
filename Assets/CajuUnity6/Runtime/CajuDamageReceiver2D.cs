using UnityEngine;
using UnityEngine.Events;

// Opcional: adicione ao inimigo/alvo para demonstrar dano da baladeira.
// Se já existe um sistema de vida, implemente ICajuDamageable2D nele.
public class CajuDamageReceiver2D : MonoBehaviour, ICajuDamageable2D
{
    [Min(1)] public int health = 3;
    public bool destroyOnDeath;
    public UnityEvent onHit = new UnityEvent();
    public UnityEvent onDeath = new UnityEvent();
    bool dead;
    public void ReceberDano(int amount, Vector2 hitDirection)
    {
        if (dead || !isActiveAndEnabled) return;
        health = Mathf.Max(0, health - Mathf.Max(1, amount));
        onHit.Invoke();
        if (health > 0) return;
        dead = true;
        onDeath.Invoke();
        if (destroyOnDeath) Destroy(gameObject);
    }
}
