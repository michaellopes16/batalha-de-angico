using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace Anjico.Caatinga
{
 public sealed class CaatingaSpirit:MonoBehaviour
 {
  public CaatingaLevel level;public int charges;public float duration=18,cooldown=.75f;public Sprite boltSprite;public LineRenderer aura;
  float until,nextShot;public bool Active=>Time.time<until;public float Remaining=>Mathf.Max(0,until-Time.time);public int Shots{get;private set;}
  public void Collect(){charges++;if(level.audio)level.audio.Rest();level.Show("POÇÃO ESPIRITUAL\nT ativa a luz por 18s. T novamente lança raios contra fantasmas!",4);}
  public void End(){until=0;if(aura)aura.enabled=false;}
  void Update(){if(!level||level.DialogueOpen||level.Finished||(level.endScreen&&level.endScreen.IsOpen))return;
#if ENABLE_INPUT_SYSTEM
   if(CaatingaControls.Potion||(Keyboard.current!=null&&Keyboard.current.tKey.wasPressedThisFrame))Use();
#else
   if(Input.GetKeyDown(KeyCode.T))Use();
#endif
  }
  public void Use()
  {
   if(!level||level.DialogueOpen||level.Finished||level.player.IsDead)return;
   if(!Active){if(charges<=0){level.Show("SEM POÇÕES\nProcure o frasco azul para enfrentar o fantasma",2);return;}charges--;until=Time.time+duration;level.Show("LUZ ESPIRITUAL\nT dispara raios. Seus golpes agora atingem os fantasmas!",3);}
   if(Time.time<nextShot)return;nextShot=Time.time+cooldown;Shots++;level.player.Atacar();
   Vector3 origin=level.player.transform.position+Vector3.up*.9f;float dir=level.player.spriteRenderer.flipX?-1:1;Vector2 aim=Vector2.right*dir;
   CaatingaEnemy target=null;float best=10;foreach(var e in FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None))if(e.spiritualOnly&&!e.Dead){float d=Vector3.Distance(origin,e.transform.position+Vector3.up*.65f);if(d<best){best=d;target=e;}}
   if(target)aim=(target.transform.position+Vector3.up*.65f-origin).normalized;origin+=(Vector3)aim*.5f;
   var go=new GameObject("Raio • luz espiritual");go.transform.position=origin;go.transform.localScale=Vector3.one*.28f;var shot=go.AddComponent<CajuProjectile2D>();shot.spiritual=true;shot.Launch(level.player.GetComponent<Rigidbody2D>(),aim,12,1.8f,.20f,2,~0,boltSprite,level.player.spriteRenderer.sortingLayerID,30);go.GetComponent<SpriteRenderer>().color=new Color(.35f,1,1);if(level.audio)level.audio.Play(level.audio.ranged,.55f);
  }
  void LateUpdate(){if(!aura||!level)return;if(!Active||level.player.IsDead||level.Finished){aura.enabled=false;return;}aura.enabled=true;aura.startWidth=aura.endWidth=.055f;aura.startColor=aura.endColor=new Color(.25f,.95f,1,.8f);Vector3 c=level.player.transform.position+Vector3.up*.8f;for(int i=0;i<aura.positionCount;i++){float a=i*Mathf.PI*2/(aura.positionCount-1);aura.SetPosition(i,c+new Vector3(Mathf.Cos(a)*.95f,Mathf.Sin(a)*.95f,0));}}
 }
}


