using UnityEngine;
namespace Anjico.Caatinga {
 public sealed class CaatingaPolicePressure:MonoBehaviour {
  public CaatingaEnemy enemy;public Sprite projectile;float next,until;bool warning;SpriteRenderer visual;Animator animator;
  void Start(){visual=GetComponentInChildren<SpriteRenderer>();animator=GetComponentInChildren<Animator>();next=Time.time+2.5f;}
  void Update(){if(!enemy||enemy.Dead||!enemy.level||enemy.level.Finished||enemy.level.DialogueOpen||Time.timeScale==0)return;var l=enemy.level;float dx=l.player.transform.position.x-transform.position.x;if(warning){visual.color=new Color(1,.7f,.45f);if(Time.time>=until){warning=false;next=Time.time+3.8f;var go=new GameObject("Tiro • aviso e trajetória",typeof(SpriteRenderer),typeof(CaatingaBossShot));go.transform.position=transform.position+Vector3.up*.9f;var sr=go.GetComponent<SpriteRenderer>();sr.sprite=projectile;sr.sharedMaterial=visual.sharedMaterial;sr.sortingOrder=24;sr.color=new Color(.98f,.8f,.3f);go.transform.localScale=Vector3.one*.13f;var shot=go.GetComponent<CaatingaBossShot>();shot.level=l;shot.velocity=new Vector2(Mathf.Sign(dx)*6,0);l.audio.Play(l.audio.bossShot,.35f);}}else if(Time.time>=next&&Mathf.Abs(dx)>2.8f&&Mathf.Abs(dx)<13){warning=true;until=Time.time+.9f;animator.Play("atacando",0,0);l.Show("VOLANTE PREPARA DISPARO • PULE OU USE O DASH",.9f);}}
 }
}
