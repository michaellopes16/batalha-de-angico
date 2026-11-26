using UnityEngine;
namespace SertaoExploravelV2 {
public class SertaoV2NPC : MonoBehaviour {
 public string species, speech; public bool flying; public float patrol=3.5f;
 public Animator animalAnimator;
 bool animalWalking;
 Vector3 home,last; float phase,turn; Transform visual;
 void Start(){home=transform.position;last=home;phase=(Mathf.Abs(home.x)+Mathf.Abs(home.z))%6.28f;visual=transform.childCount>0?transform.GetChild(0):null;if(animalAnimator){animalAnimator.applyRootMotion=false;animalAnimator.Play("idle",0,0);}}
 void Update(){
  float t=Time.time*.45f+phase;Vector3 next=home;
  if(flying){next+=new Vector3(Mathf.Cos(t)*patrol,Mathf.Sin(t*2)*.35f,Mathf.Sin(t)*patrol);transform.position=next;}
  else if(patrol>0){
   next+=Vector3.right*(Mathf.Sin(t)*patrol);
   if(Physics.Raycast(next+Vector3.up*4,Vector3.down,out var floor,10,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){
    next.y=floor.point.y;
    Vector3 delta=next-transform.position;
    if(Mathf.Abs(next.y-transform.position.y)<.45f&&!Physics.SphereCast(transform.position+Vector3.up*.55f,.25f,delta.normalized,out _,delta.magnitude+.08f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))transform.position=next;
   }
  }
  Vector3 velocity=transform.position-last;velocity.y=0;
  if(velocity.sqrMagnitude>.000001f){turn=Mathf.Atan2(velocity.x,velocity.z)*Mathf.Rad2Deg;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.Euler(0,turn,0),Time.deltaTime*5);}
  if(animalAnimator){
   bool walking=velocity.sqrMagnitude>Mathf.Pow(Time.deltaTime*.14f,2);
   if(walking!=animalWalking){animalWalking=walking;animalAnimator.CrossFade(walking?"walk_forward":"idle",.13f,0);}
  }else if(visual){var p=visual.localPosition;p.y=(flying?.08f:patrol>0?.025f:.006f)*Mathf.Sin(Time.time*(flying?9:5)+phase);visual.localPosition=p;}
  last=transform.position;
 }
}
}
