using UnityEngine;
namespace Anjico.Caatinga
{
 public sealed class CaatingaEnemy : MonoBehaviour, ICajuDamageable2D
 {
  public CaatingaLevel level;
  public float left,right,speed=1.3f,attackRange=1.9f,attackCooldown=1.2f;
  public bool bossEncounter;public int health=3,idleAction,moveAction=1,attackAction=2,hurtAction=3,deathAction=4;
  public Color baseTint=Color.white;
  public bool spiritualOnly;public int BlockedHits{get;private set;}
  public bool flying;public float flightHeight=2.4f,chaseRadius=6,bobAmplitude=.35f;
  public string moveState="movimento";
  SpriteRenderer visual;Animator anim;Collider2D hitbox;
  int direction=-1,action=-1;float hitUntil,actionUntil,attackStarted,attackDuration,nextAttack;bool dead,impactSent;
  public bool Dead=>dead;
  public bool Attacking=>!dead&&action==attackAction;
  public int AttackCount{get;private set;}
  public string AnimationState{get;private set;}
  void Awake(){visual=GetComponentInChildren<SpriteRenderer>();anim=GetComponentInChildren<Animator>();hitbox=GetComponent<Collider2D>();foreach(var m in GetComponentsInChildren<MonoBehaviour>())if(m&&(m.GetType().Name.Contains("Preview")||m is CajuDamageReceiver2D))m.enabled=false;}
  float Length(string state,float fallback){if(anim&&anim.runtimeAnimatorController)foreach(var c in anim.runtimeAnimatorController.animationClips)if(c.name==state)return Mathf.Max(.15f,c.length);return fallback;}
  void Animate(string state,int value){if(action==value)return;action=value;AnimationState=state;if(anim){anim.speed=1;anim.SetInteger("Acao",value);anim.Play(state,0,0);}}
  void FixedUpdate()
  {
   if(dead||!level||level.Finished)return;
   if(visual)visual.color=Time.time<hitUntil?new Color(1,.65f,.5f):baseTint;
   if(action==hurtAction&&Time.time<actionUntil)return;
   var delta=level.player.transform.position-transform.position;
   if(action==attackAction&&Time.time<actionUntil){if(!impactSent&&Time.time>=attackStarted+attackDuration*.45f){impactSent=true;if(Mathf.Abs(delta.x)<=attackRange+.25f&&Mathf.Abs(delta.y)<1.6f&&delta.x*direction>=-.25f)level.Hit(transform.position);}return;}
   if(Mathf.Abs(delta.x)<=attackRange&&Mathf.Abs(delta.y)<1.6f){direction=delta.x<0?-1:1;if(visual)visual.flipX=direction<0;if(Time.time>=nextAttack){attackDuration=Length("atacando",.7f);attackStarted=Time.time;actionUntil=Time.time+attackDuration;nextAttack=actionUntil+attackCooldown;impactSent=false;AttackCount++;Animate("atacando",attackAction);}else Animate("parado",idleAction);return;}
   if(transform.position.x<=left)direction=1;if(transform.position.x>=right)direction=-1;
   if(flying){
    Vector3 target=transform.position;
    if(delta.sqrMagnitude<chaseRadius*chaseRadius){target=level.player.transform.position+Vector3.up*.25f;target.x=Mathf.Clamp(target.x,left,right);target.y=Mathf.Clamp(target.y,.15f,flightHeight+1.5f);direction=target.x<transform.position.x?-1:1;}
    else{target.x+=direction*2;target.y=flightHeight+Mathf.Sin(Time.time*1.8f+left)*bobAmplitude;}
    transform.position=Vector3.MoveTowards(transform.position,target,speed*Time.fixedDeltaTime);
   }else transform.position+=Vector3.right*direction*speed*Time.fixedDeltaTime;if(visual)visual.flipX=direction<0;Animate(moveState,moveAction);
  }
  void OnTriggerStay2D(Collider2D other){if(dead||spiritualOnly||!other.GetComponentInParent<CajuController2D>())return;if(other.attachedRigidbody&&other.attachedRigidbody.velocity.y< -1&&other.bounds.min.y>hitbox.bounds.center.y){ReceberDano(bossEncounter?1:health,Vector2.up);other.attachedRigidbody.velocity=new Vector2(other.attachedRigidbody.velocity.x,6);}}
  public void ReceberDano(int amount,Vector2 directionOfHit)
  {
   if(spiritualOnly && (!level || !level.GetComponent<CaatingaSpirit>() || !level.GetComponent<CaatingaSpirit>().Active)){BlockedHits++;if(level)level.Show("FANTASMA INTANGÍVEL\nRecolha a poção azul e use T para lançar luz espiritual",2);return;}
   Damage(amount,directionOfHit);
  }
  public void ReceberDanoEspiritual(int amount,Vector2 directionOfHit){Damage(amount,directionOfHit);}
  void Damage(int amount,Vector2 directionOfHit)
  {
   if(dead||Time.time<hitUntil)return;health-=amount;hitUntil=Time.time+.3f;
   if(health<=0){dead=true;Animate("morte",deathAction);if(visual)visual.color=baseTint;if(level&&level.audio)level.audio.EnemyDied();if(hitbox)hitbox.enabled=false;Destroy(gameObject,Length("morte",.8f)+.15f);}
   else{actionUntil=Time.time+Length("dano",.4f);nextAttack=actionUntil+.35f;Animate("dano",hurtAction);}
  }
 }
}
