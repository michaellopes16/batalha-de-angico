using UnityEngine;
namespace Anjico.Caatinga {
 public sealed class CaatingaWildShot:MonoBehaviour {
  public CaatingaLevel level;public Vector2 velocity;float life=3;
  void FixedUpdate(){if(!level||level.Finished){Destroy(gameObject);return;}life-=Time.fixedDeltaTime;if(life<=0){Destroy(gameObject);return;}Vector3 old=transform.position;velocity+=Vector2.down*1.2f*Time.fixedDeltaTime;Vector3 delta=(Vector3)velocity*Time.fixedDeltaTime;var sweep=new Bounds(old,new Vector3(.25f,.25f,1));sweep.Encapsulate(new Bounds(old+delta,sweep.size));if(sweep.Intersects(level.player.GetComponent<Collider2D>().bounds)){level.Hit(old);Destroy(gameObject);return;}foreach(var h in Physics2D.RaycastAll(old,delta.normalized,delta.magnitude))if(h.collider&&!h.collider.isTrigger){var e=h.collider.GetComponent<PlatformEffector2D>();if(e&&e.useOneWay&&old.y<h.collider.bounds.max.y-.06f)continue;Destroy(gameObject);return;}transform.position=old+delta;}
 }
}

