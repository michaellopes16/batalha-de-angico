using UnityEngine;
using Anjico.Sprite25D;
namespace Anjico.Rpg3D {
 public sealed class AngicoImportedCharacter:MonoBehaviour {
  public Angico25DPlayer movement;public Animator animator;public Transform model;Vector3 previous;
  void Start(){previous=transform.position;movement.visual.enabled=false;animator.applyRootMotion=false;}
  void LateUpdate(){if(!movement||!animator||!model)return;var delta=transform.position-previous;previous=transform.position;delta.y=0;float speed=Time.deltaTime>0?delta.magnitude/Time.deltaTime:0;if(movement.Paused)return;if(movement.Preview){speed=movement.Mode==2?movement.runSpeed:movement.walkSpeed;float angle=Mathf.Floor(Time.time/1.1f)*45;model.rotation=Quaternion.Euler(0,angle,0);}else if(delta.sqrMagnitude>.00001f)model.rotation=Quaternion.Slerp(model.rotation,Quaternion.LookRotation(delta),1-Mathf.Exp(-14*Time.deltaTime));animator.SetFloat("Speed",speed,.10f,Time.deltaTime);if(Physics.Raycast(transform.position+Vector3.up*1.2f,Vector3.down,out var hit,3,~0,QueryTriggerInteraction.Ignore)&&movement.controller.isGrounded)model.position=new Vector3(transform.position.x,hit.point.y+.01f,transform.position.z);}
 }
}
