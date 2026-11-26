using UnityEngine;
namespace Anjico.Rpg3D {
 public sealed class Sertao3DEnemy:MonoBehaviour {
  public string displayName="Cururu";public CharacterController controller;public Animator animator;public Sertao3DRig rig;public Transform visual;public bool flying,boss;public int health=45;public float patrolSpeed=1.3f,aggro=9;public Transform warning;public bool Dead=>health<=0;public int CurrentAction{get;private set;}public Vector3 home;public float attackAt=-1;float nextAttack,stunUntil,deathAt,patrolTime;bool summoned;
  void Start(){home=transform.position;nextAttack=Time.time+1;if(warning)warning.gameObject.SetActive(false);}
  void Update(){var w=Sertao3DWorld.Current;if(!w||w.Menu||w.Paused||w.Won)return;var p=w.player;if(!p)return;if(Dead){if(Time.time>deathAt+4)gameObject.SetActive(false);return;}if(Time.time<stunUntil){Set(4,0);return;}Vector3 delta=Vector3.ProjectOnPlane(p.transform.position-transform.position,Vector3.up);float distance=delta.magnitude;
   if(boss&&health<90&&!summoned){summoned=true;foreach(var e in w.reinforcements)e.gameObject.SetActive(true);w.Notice("O coronel chamou reforços! Use o poder para atingir vários inimigos.");}
   if(attackAt>=0){Set(3,0);if(Time.time>=attackAt){if(!p.Dead&&distance<(boss?3.2f:2.1f))p.Hurt(boss?18:8,transform.position);attackAt=-1;nextAttack=Time.time+(boss?1.4f:1.7f);if(warning)warning.gameObject.SetActive(false);}return;}
   if(distance<(boss?3:1.9f)&&Time.time>=nextAttack&&!p.Dead){attackAt=Time.time+(boss?.85f:.65f);if(warning)warning.gameObject.SetActive(true);Set(3,0);return;}
   Vector3 direction;float speed;if(distance<aggro&&!p.Dead){direction=delta.normalized;speed=patrolSpeed*1.35f;}else{patrolTime+=Time.deltaTime;var destination=home+new Vector3(Mathf.Sin(patrolTime*.45f)*2,0,Mathf.Cos(patrolTime*.45f)*2);direction=Vector3.ProjectOnPlane(destination-transform.position,Vector3.up).normalized;speed=patrolSpeed*.7f;}if(direction.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(direction),Time.deltaTime*7);
   if(Physics.SphereCast(transform.position+Vector3.up*.8f,.3f,direction,out var hit,.8f)&&hit.collider.gameObject!=p.gameObject&&hit.collider.GetComponent<Sertao3DEnemy>()==null)direction=Vector3.Cross(direction,Vector3.up);if(controller&&controller.enabled)controller.Move((direction*speed+Vector3.down*4)*Time.deltaTime);Set(1,speed);if(flying&&visual)visual.localPosition=new Vector3(0,1.6f+Mathf.Sin(Time.time*3)*.2f,0);
  }
  void Set(int action,float speed){CurrentAction=action;if(animator)animator.SetInteger("Acao",action);if(rig)rig.Set(action,speed);}
  public void Hit(int damage,Vector3 source){if(Dead)return;health=Mathf.Max(0,health-damage);stunUntil=Time.time+.25f;attackAt=-1;if(warning)warning.gameObject.SetActive(false);if(Dead){deathAt=Time.time;Set(5,0);if(controller)controller.enabled=false;Sertao3DWorld.Current.EnemyDown(this);}else Set(4,0);}
 }
}
