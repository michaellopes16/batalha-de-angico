using System.Linq;
using UnityEngine;
namespace SertaoExploravelV2.Ecos {
public static class EchoArrival {
 static EchoWorld cachedWorld;static Renderer[] scenery;
 static Renderer[] Scenery(EchoWorld world){if(cachedWorld!=world||scenery==null){cachedWorld=world;scenery=Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r=>r.gameObject.scene==world.gameObject.scene&&!r.transform.IsChildOf(world.player.transform)&&!r.GetComponentInParent<EchoBandit>()).Where(r=>{string n=r.name.ToLowerInvariant();return n.Contains("rocha")||n.Contains("estalag")||n.Contains("poço")||n.Contains("poco")||n.Contains("well")||n.Contains("casa");}).Where(r=>r.bounds.size.x<25&&r.bounds.size.z<25&&r.bounds.size.y>.3f).ToArray();}return scenery;}
 public static bool Safe(EchoWorld world,Vector3 point){
  if(Vector3.ProjectOnPlane(point-world.well.position,Vector3.up).magnitude<4)return false;
  var cc=world.player.GetComponent<CharacterController>();float radius=Mathf.Max(.35f,cc.radius)+.06f;
  var low=point+Vector3.up*(radius+.04f);var high=point+Vector3.up*Mathf.Max(radius+.04f,cc.height-radius);
  if(Physics.OverlapCapsule(low,high,radius,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).Any(c=>c.gameObject.scene==world.gameObject.scene&&!c.transform.IsChildOf(world.player.transform)&&c.bounds.max.y>point.y+.12f))return false;
  var body=new Bounds(point+Vector3.up*.9f,new Vector3(radius*2,1.65f,radius*2));return !Scenery(world).Any(r=>r&&r.enabled&&r.gameObject.activeInHierarchy&&r.bounds.Intersects(body));
 }
 public static Vector3 Find(EchoWorld world,Vector3 wanted){
  Physics.SyncTransforms();for(int ring=0;ring<40;ring++)for(int n=0;n<(ring==0?1:16);n++){
   float a=n*Mathf.PI/8;var p=wanted+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*ring*.8f;
   if(!EchoGroundSupport.Sample(p,world.player.transform,out var floor)||floor.normal.y<.75f)continue;
   p=floor.point+Vector3.up*.06f;if(Safe(world,p)&&ExitDirection(world,p).sqrMagnitude>.1f)return p;
  }Debug.LogWarning("Sem ponto livre de chegada próximo de "+wanted);return wanted;
 }
 public static Vector3 ExitDirection(EchoWorld world,Vector3 point){foreach(var direction in new[]{Vector3.forward,Vector3.right,Vector3.back,Vector3.left}){bool clear=true;foreach(float step in new[]{.8f,1.6f}){var at=point+direction*step;if(!EchoGroundSupport.Sample(at,world.player.transform,out var ground)||Mathf.Abs(ground.point.y+.06f-point.y)>.4f||!Safe(world,ground.point+Vector3.up*.06f)){clear=false;break;}}if(clear)return direction;}return Vector3.zero;}
 public static void Ensure(EchoWorld world){
  var player=world.player;var at=Find(world,player.transform.position);var cc=player.GetComponent<CharacterController>();bool enabled=cc.enabled;cc.enabled=false;player.transform.position=at;player.spawn=at;cc.enabled=enabled;Physics.SyncTransforms();
  var camera=player.view.GetComponent<EchoArrivalCamera>();if(!camera)camera=player.view.gameObject.AddComponent<EchoArrivalCamera>();camera.world=world;
 }
 public static float CameraDistance(EchoWorld world,Vector3 focus,Vector3 direction,float distance){foreach(var r in Scenery(world)){if(!r||!r.enabled||!r.gameObject.activeInHierarchy)continue;var bounds=r.bounds;bounds.Expand(.2f);if(bounds.IntersectRay(new Ray(focus,direction),out float hit)&&hit>.01f&&hit<distance)distance=Mathf.Max(.35f,hit-.15f);}return distance;}
}
}
