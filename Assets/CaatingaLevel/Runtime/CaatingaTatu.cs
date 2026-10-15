using UnityEngine;
namespace Anjico.Caatinga
{
 public sealed class CaatingaTatu:MonoBehaviour,ICajuDamageable2D
 {
  public CaatingaLevel level;public float left,right,walkSpeed=1.15f,rollSpeed=7.5f,sight=6;public int health=3;
  public enum State{Walking,Preparing,Rolling,Recovering,Hurt,Dead}
  public int DamageHits{get;private set;}public State Current{get;private set;}public int Rolls{get;private set;}public int BlockedHits{get;private set;}
  float until,invulnerable,noticeUntil;int direction=-1;Animator anim;SpriteRenderer visual;BoxCollider2D hitbox;
  void Awake(){anim=GetComponentInChildren<Animator>();visual=GetComponentInChildren<SpriteRenderer>();hitbox=GetComponent<BoxCollider2D>();Current=State.Walking;}
  void StateTo(State state,float time){Current=state;until=Time.time+time;string name=state==State.Walking?"andando":state==State.Preparing?"preparando":state==State.Rolling?"rolando":state==State.Hurt?"dano":state==State.Dead?"morte":"parado";anim.Play(name,0,0);hitbox.size=new Vector2(1.1f,state==State.Rolling?.75f:1);hitbox.offset=new Vector2(0,hitbox.size.y*.5f);}
  void FixedUpdate()
  {
   if(Current==State.Dead||!level||level.Finished)return;
   Contact(Vector2.zero);
   if(Current==State.Hurt||Current==State.Recovering){if(Time.time>=until)StateTo(State.Walking,0);else return;}
   if(Current==State.Preparing){if(Time.time>=until){Rolls++;StateTo(State.Rolling,1.1f);}else return;}
   if(Current==State.Rolling){if(Time.time>=until||BlockedAhead()||transform.position.x<=left||transform.position.x>=right){StateTo(State.Recovering,1.15f);return;}var movement=Vector2.right*direction*rollSpeed*Time.fixedDeltaTime;Contact(movement);transform.position+=(Vector3)movement;return;}
   Vector3 delta=level.player.transform.position-transform.position;
   if(Mathf.Abs(delta.x)<sight&&Mathf.Abs(delta.y)<1.4f&&CanSeePlayer()){direction=delta.x<0?-1:1;visual.flipX=direction<0;StateTo(State.Preparing,.75f);return;}
   if(transform.position.x<=left)direction=1;if(transform.position.x>=right)direction=-1;if(BlockedAhead())direction=-direction;
   transform.position+=Vector3.right*direction*walkSpeed*Time.fixedDeltaTime;visual.flipX=direction<0;
   if(!anim.GetCurrentAnimatorStateInfo(0).IsName("andando"))anim.Play("andando");
  }
  bool CanSeePlayer(){var filter=new ContactFilter2D();filter.SetLayerMask(~0);filter.useTriggers=false;var origin=(Vector2)transform.position+Vector2.up*.5f;var target=(Vector2)level.player.GetComponent<Collider2D>().bounds.center;var delta=target-origin;var hits=new RaycastHit2D[16];int count=Physics2D.Raycast(origin,delta.normalized,filter,hits,delta.magnitude);for(int i=0;i<count;i++){var c=hits[i].collider;if(!c||c.transform.IsChildOf(transform)||c.GetComponent<PlatformEffector2D>())continue;if(c.GetComponentInParent<CajuController2D>())return true;return false;}return true;}
  bool BlockedAhead(){var filter=new ContactFilter2D();filter.SetLayerMask(~0);filter.useTriggers=false;var hits=new RaycastHit2D[8];int n=Physics2D.Raycast(transform.position+Vector3.up*.4f,Vector2.right*direction,filter,hits,.7f);for(int i=0;i<n;i++)if(hits[i].collider&&!hits[i].collider.transform.IsChildOf(transform)&&!hits[i].collider.GetComponent<PlatformEffector2D>()&&!hits[i].collider.GetComponentInParent<CajuController2D>())return true;return false;}
  void Contact(Vector2 movement){if(Current!=State.Walking&&Current!=State.Preparing&&Current!=State.Rolling)return;if(!level||level.Finished||!level.player||level.player.IsDead)return;var playerBox=level.player.GetComponent<Collider2D>();if(!playerBox||!playerBox.enabled)return;var box=new Bounds(transform.TransformPoint(hitbox.offset),Vector3.Scale(hitbox.size,transform.lossyScale));var sweep=box;sweep.Encapsulate(new Bounds(box.center+(Vector3)movement,box.size));if(!sweep.Intersects(playerBox.bounds))return;int before=level.health;level.Hit(transform.position);if(level.health<before)DamageHits++;}
  void OnTriggerEnter2D(Collider2D other){if(other.GetComponentInParent<CajuController2D>())Contact(Vector2.zero);}
  void OnTriggerStay2D(Collider2D other){if(other.GetComponentInParent<CajuController2D>())Contact(Vector2.zero);}
  public void ReceberDano(int amount,Vector2 hitDirection)
  {
   if(Current==State.Dead||Time.time<invulnerable)return;
   if(Current==State.Rolling||Current==State.Preparing){BlockedHits++;if(Time.time>noticeUntil){noticeUntil=Time.time+2;level.Show("TATU-BOLA ENCOURAÇADO\nPule o rolamento e ataque enquanto ele recupera o fôlego!",2);}return;}
   health-=amount;invulnerable=Time.time+.35f;
   if(health<=0){StateTo(State.Dead,.9f);hitbox.enabled=false;if(level.audio)level.audio.EnemyDied();Destroy(gameObject,1.2f);}else StateTo(State.Hurt,.55f);
  }
 }
}


