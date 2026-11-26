using UnityEngine;
namespace SertaoExploravelV2 {
public sealed class SertaoVenomBolt : MonoBehaviour {
 public SertaoV2Explorer target;
 public Vector3 velocity;
 public bool stone;
 float life=2.4f;
 void Update(){
  float dt=Time.deltaTime;
  if((life-=dt)<=0){Destroy(gameObject);return;}
  if(stone){velocity+=Vector3.down*5.2f*dt;transform.Rotate(155*dt,245*dt,85*dt);}
  float distance=velocity.magnitude*dt;
  if(distance<=0)return;
  if(Physics.SphereCast(transform.position,.15f,velocity.normalized,out var hit,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){
   var player=hit.collider.GetComponentInParent<SertaoV2Explorer>();
   if(player&&player==target){if(stone)player.Hit();else player.Poison();}
   Destroy(gameObject);return;
  }
  transform.position+=velocity*dt;
 }
}
}
