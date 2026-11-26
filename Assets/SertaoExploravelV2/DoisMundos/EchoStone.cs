using UnityEngine;
namespace SertaoExploravelV2.Ecos {
public sealed class EchoStone : MonoBehaviour {
 public EchoWorld world;public Vector3 velocity;public bool spirit;float life=3;
 void Update(){if(!world||!world.Running||spirit!=world.Fantasy){Destroy(gameObject);return;}float dt=Time.deltaTime;var step=velocity*dt;
  EchoBandit target=null;float closest=step.magnitude+.35f;
  foreach(var e in world.enemies){if(!e||!e.Active)continue;var center=e.transform.position+Vector3.up*.75f;var along=Vector3.Dot(center-transform.position,velocity.normalized);if(along<-.2f||along>closest)continue;var q=transform.position+velocity.normalized*along;if(Vector3.Distance(q,center)<.8f){target=e;closest=along;}}
  float wall=Physics.Raycast(transform.position,velocity.normalized,out var hit,step.magnitude+.1f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)?hit.distance:float.PositiveInfinity;
  if(target&&closest<wall){target.Damage(spirit?2:1);Destroy(gameObject);return;}
  if(wall<=step.magnitude+.1f){Destroy(gameObject);return;}
  transform.position+=step;if((life-=dt)<0)Destroy(gameObject);
 }
}
}
