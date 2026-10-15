using UnityEngine;
using TMPro;
namespace Anjico.Caatinga {
 public sealed class CaatingaBossTelegraph:MonoBehaviour {
  public CaatingaBoss boss;public SpriteRenderer[] marks;public SpriteRenderer leftDust,rightDust;public TMP_Text attackLabel;public ParticleSystem dust;
  public int VisibleMarks{get;private set;}
  void Awake(){Hide();if(dust)dust.Play();}
  void Hide(){VisibleMarks=0;foreach(var mark in marks)if(mark)mark.enabled=false;if(leftDust)leftDust.enabled=false;if(rightDust)rightDust.enabled=false;if(attackLabel)attackLabel.text="";}
  void LateUpdate(){
   // Old LineRenderers were one unit wide. They remain disabled: no ribbons across the arena.
   if(!boss){Hide();return;}if(boss.warning)boss.warning.enabled=false;if(boss.wave)boss.wave.enabled=false;
   if(!boss.enemy||boss.enemy.Dead||boss.level.Dying||boss.level.DialogueOpen){Hide();return;}
   bool warning=boss.Current==CaatingaBoss.State.Warning,wave=boss.Current==CaatingaBoss.State.Wave;
   string jump=CaatingaControls.Connected?CaatingaControls.Jump:"ESPAÇO",attack=CaatingaControls.Connected?CaatingaControls.Attack:"J";
   Hide();
   if(warning){
    string action=boss.PendingAttack==CaatingaBoss.State.Wave?"ONDA NO CHÃO • "+jump+" PARA SALTAR":boss.PendingAttack==CaatingaBoss.State.Charge?"INVESTIDA • DESVIE":"DISPAROS • PROCURE UMA ABERTURA";
    attackLabel.text=action;attackLabel.color=new Color(1,.84f,.51f);
    float center=boss.transform.position.x;float from=center-7,to=center+7;
    if(boss.PendingAttack==CaatingaBoss.State.Charge){from=center;to=Mathf.Clamp(center+(boss.level.player.transform.position.x<center?-6:6),boss.left,boss.right);}
    if(boss.PendingAttack==CaatingaBoss.State.Volley){from=center-.7f;to=center+.7f;}
    int count=boss.PendingAttack==CaatingaBoss.State.Volley?3:marks.Length;
    for(int i=0;i<count;i++){var mark=marks[i];mark.enabled=true;mark.transform.position=new Vector3(Mathf.Lerp(from,to,i/(float)(count-1)),.10f,0);mark.transform.localScale=new Vector3(.40f,.14f,1);mark.color=new Color(.95f,.53f,.20f,.50f+.15f*Mathf.Sin(Time.time*12));}VisibleMarks=count;
   }else if(wave){
    attackLabel.text="ONDA NO CHÃO • "+jump+" PARA SALTAR";attackLabel.color=new Color(1,.92f,.72f);
    float radius=boss.WaveRadius;leftDust.enabled=rightDust.enabled=true;
    leftDust.transform.position=boss.transform.position+new Vector3(-radius,.16f,0);rightDust.transform.position=boss.transform.position+new Vector3(radius,.16f,0);
    leftDust.transform.localScale=rightDust.transform.localScale=new Vector3(.65f,.32f,1);leftDust.color=rightDust.color=new Color(.80f,.61f,.38f,.75f);
    if(Time.timeScale>0){Emit(leftDust.transform.position);Emit(rightDust.transform.position);}
   }else if(boss.Current==CaatingaBoss.State.Charge){attackLabel.text="INVESTIDA";attackLabel.color=new Color(1,.83f,.59f);if(Time.timeScale>0)Emit(boss.transform.position+Vector3.up*.12f);}
   else if(boss.Current==CaatingaBoss.State.Volley){attackLabel.text="DISPAROS";attackLabel.color=new Color(1,.83f,.59f);}
   else if(boss.Current==CaatingaBoss.State.Recovery){attackLabel.text="RECUPERANDO O FÔLEGO • "+attack+" PARA ATACAR";attackLabel.color=new Color(.66f,.92f,.65f);}
  }
  void Emit(Vector3 position){if(!dust)return;var p=new ParticleSystem.EmitParams{position=position,velocity=new Vector3(Random.Range(-.25f,.25f),Random.Range(.15f,.5f),0),startSize=Random.Range(.12f,.24f),startLifetime=.45f,startColor=new Color(.70f,.50f,.28f,.7f)};dust.Emit(p,1);}
 }
}
