using UnityEngine;
namespace Anjico.Caatinga {
 public sealed class CaatingaBossShot:MonoBehaviour {public CaatingaLevel level;public Vector3 velocity;float life=3;void Update(){if(!level||level.Finished){Destroy(gameObject);return;}var move=velocity*Time.deltaTime;var sweep=new Bounds(transform.position,Vector3.one*.26f);sweep.Encapsulate(new Bounds(transform.position+move,Vector3.one*.26f));if(sweep.Intersects(level.player.GetComponent<Collider2D>().bounds)){level.Hit(transform.position);Destroy(gameObject);return;}transform.position+=move;life-=Time.deltaTime;if(life<=0)Destroy(gameObject);}}
}
