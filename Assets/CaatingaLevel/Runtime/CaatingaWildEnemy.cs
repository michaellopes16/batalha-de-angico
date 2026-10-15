using UnityEngine;
namespace Anjico.Caatinga {
 public sealed class CaatingaWildEnemy:MonoBehaviour,ICajuDamageable2D {
  public enum Species{Carcara,Escorpiao,Cururu}public enum State{Patrol,Warning,Attack,Recover,Hurt,Dead}
  public Species species;public CaatingaLevel level;public float left,right,ground,flightHeight=3.5f;public int health=3;public SpriteRenderer visual;public Animator animator;public Collider2D hitbox;public Sprite projectile;public Color baseTint=Color.white;public State Current{get;private set;}public int Attacks{get;private set;}public int DamageHits{get;private set;}public bool Dead=>Current==State.Dead;
  float until,nextAttack,hitUntil,hopTime;int direction=-1;Vector3 target;bool hitSent;public string AnimationState{get;private set;}
  void Awake(){Animate("parado");}
  void Animate(string state){AnimationState=state;if(animator){animator.speed=1;animator.Play(state,0,0);}}
  void Set(State state,float duration){Current=state;until=Time.time+duration;if(state==State.Patrol)Animate("andando");if(state==State.Warning)Animate(species==Species.Carcara?"parado":"atacando");if(state==State.Attack){Attacks++;hitSent=false;if(species==Species.Carcara){Animate("atacando");if(level.audio)level.audio.Play(level.audio.dash,.45f);}else if(species==Species.Escorpiao&&level.audio)level.audio.Play(level.audio.attack,.4f);}if(state==State.Recover)Animate("parado");}
  void FixedUpdate(){if(Dead){if(Time.timeScale>0){var p=transform.position;p.y=Mathf.MoveTowards(p.y,ground+(species==Species.Carcara?.18f:0),Time.fixedDeltaTime*4.5f);transform.position=p;}return;}if(!level||level.Finished||level.DialogueOpen||Time.timeScale==0)return;
   visual.color=Time.time<hitUntil?new Color(1,.55f,.45f):baseTint;
   Vector3 player=level.player.transform.position;float dx=player.x-transform.position.x;
   if(Current==State.Hurt){if(Time.time>=until)Set(State.Recover,.55f);return;}
   if(Current==State.Patrol){
    if(transform.position.x<=left)direction=1;if(transform.position.x>=right)direction=-1;visual.flipX=direction<0;
    if(species==Species.Carcara){transform.position+=new Vector3(direction*1.65f*Time.fixedDeltaTime,0,0);var p=transform.position;p.y=flightHeight+Mathf.Sin(Time.time*2.5f+left)*.25f;transform.position=p;}
    else{transform.position+=Vector3.right*direction*(species==Species.Cururu?1.6f:.95f)*Time.fixedDeltaTime;if(species==Species.Cururu){hopTime+=Time.fixedDeltaTime;var p=transform.position;p.y=ground+Mathf.Abs(Mathf.Sin(hopTime*Mathf.PI*1.65f))*.7f;transform.position=p;}}
    if(AnimationState!="andando")Animate("andando");float range=species==Species.Carcara?7:species==Species.Cururu?5.5f:1.75f;
    if(Time.time>=nextAttack&&Mathf.Abs(dx)<range&&Mathf.Abs(player.y-transform.position.y)<(species==Species.Carcara?6:2.2f)){
     direction=dx<0?-1:1;visual.flipX=direction<0;target=player+Vector3.up*.6f;target.x=Mathf.Clamp(target.x,left-1,right+1);Set(State.Warning,species==Species.Carcara?.75f:.42f);
    }
   }else if(Current==State.Warning){visual.color=Color.Lerp(baseTint,new Color(1,.65f,.18f),.5f+.3f*Mathf.Sin(Time.time*16));if(Time.time>=until){Set(State.Attack,species==Species.Carcara?.85f:.4f);if(species==Species.Cururu)Spit();}}
   else if(Current==State.Attack){
    if(species==Species.Carcara){var before=transform.position;transform.position=Vector3.MoveTowards(before,target,11*Time.fixedDeltaTime);var sweep=new Bounds(before,new Vector3(1.0f,.75f,1));sweep.Encapsulate(new Bounds(transform.position,sweep.size));if(sweep.Intersects(level.player.GetComponent<Collider2D>().bounds))Hit();}
    else if(species==Species.Escorpiao&&!hitSent){hitSent=true;if(Mathf.Abs(dx)<2.05f&&Mathf.Abs(player.y-ground)<1.7f)Hit();}
    if(Time.time>=until){nextAttack=Time.time+(species==Species.Carcara?2.2f:1.3f);Set(State.Recover,species==Species.Carcara?1.3f:.65f);}
   }else if(Current==State.Recover){if(species==Species.Carcara){var p=new Vector3(Mathf.Clamp(transform.position.x,left,right),flightHeight,0);transform.position=Vector3.MoveTowards(transform.position,p,5*Time.fixedDeltaTime);}else{var p=transform.position;p.y=Mathf.MoveTowards(p.y,ground,Time.fixedDeltaTime*4);transform.position=p;}if(Time.time>=until)Set(State.Patrol,0);}
  }
  void Hit(){int old=level.health;level.Hit(transform.position);if(level.health<old)DamageHits++;}
  void Spit(){var go=new GameObject("Gota • ataque do cururu",typeof(SpriteRenderer),typeof(CaatingaWildShot));go.transform.position=transform.position+new Vector3(direction*.6f,.45f,0);go.transform.localScale=Vector3.one*.2f;var sr=go.GetComponent<SpriteRenderer>();sr.sprite=projectile;sr.sharedMaterial=visual.sharedMaterial;sr.color=new Color(.55f,.92f,.28f);sr.sortingOrder=25;var shot=go.GetComponent<CaatingaWildShot>();shot.level=level;var aim=((Vector2)level.player.GetComponent<Collider2D>().bounds.center-(Vector2)go.transform.position).normalized;shot.velocity=aim*7+Vector2.up*.2f;if(level.audio)level.audio.Play(level.audio.ranged,.4f);}
  public void ReceberDano(int amount,Vector2 directionOfHit){if(Dead||Time.time<hitUntil)return;health-=amount;hitUntil=Time.time+.3f;if(health<=0){Current=State.Dead;hitbox.enabled=false;visual.color=baseTint;Animate("morte");if(level.audio)level.audio.EnemyDied();Destroy(gameObject,1.05f);}else{Current=State.Hurt;until=Time.time+.5f;Animate("dano");}}
 }
}
