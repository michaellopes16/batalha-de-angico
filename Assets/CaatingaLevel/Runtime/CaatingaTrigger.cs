using UnityEngine;
namespace Anjico.Caatinga
{
    public sealed class CaatingaTrigger : MonoBehaviour
    {
        public enum Kind { Star, Heal, Hazard, Checkpoint, Finish, Message, Coin, Power, Ammo, Spirit }
        public Kind kind;
        public CaatingaLevel level;
        public string text;
        public int stoneAmount=6;
        bool used;
        Vector3 origin;
        void Start() { origin = transform.position; }
        void Update()
        {
            if (kind == Kind.Star || kind == Kind.Heal || kind == Kind.Coin || kind == Kind.Power || kind == Kind.Ammo || kind == Kind.Spirit)
                transform.position = origin + Vector3.up * Mathf.Sin(Time.time * 2.5f + origin.x) * .12f;
        }
        void OnTriggerEnter2D(Collider2D other) { Handle(other); }
        void OnTriggerStay2D(Collider2D other) { if (kind == Kind.Hazard) Handle(other); }
        void Handle(Collider2D other)
        {
            if (!other.GetComponentInParent<CajuController2D>() || !level || level.Finished) return;
            if (kind == Kind.Hazard) { level.Hit(transform.position); return; }
            if(kind==Kind.Finish&&!level.CanFinish){level.Show("A PASSAGEM AINDA ESTÁ PROTEGIDA\nDerrote o guardião desta fase antes de seguir viagem",2);return;}
            if (used) return;
            if(kind==Kind.Ammo){if(level.CollectStones(stoneAmount)){used=true;gameObject.SetActive(false);}return;}
            used = true;
            switch (kind)
            {
                case Kind.Spirit: level.GetComponent<CaatingaSpirit>().Collect();gameObject.SetActive(false);break;
                case Kind.Coin: level.CollectCoin(); gameObject.SetActive(false); break;
                case Kind.Power: level.CollectPower(); gameObject.SetActive(false); break;
                case Kind.Star: level.Collect(false); gameObject.SetActive(false); break;
                case Kind.Heal: level.Collect(true); gameObject.SetActive(false); break;
                case Kind.Checkpoint:
                    level.Checkpoint(transform.position + Vector3.up * .25f);
                    GetComponent<SpriteRenderer>().color = new Color(.65f, 1, .5f); break;
                case Kind.Finish: level.Finish(); break;
                case Kind.Message: level.Show(text, 4); break;
            }
        }
    }
}
