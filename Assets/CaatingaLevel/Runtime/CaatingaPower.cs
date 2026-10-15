using System.Collections.Generic;
using UnityEngine;
namespace Anjico.Caatinga
{
 public sealed class CaatingaPower:MonoBehaviour
 {
  public CaatingaLevel level;public LineRenderer aura,shockwave;public float radius=4;
  float pulseAt=-99;public int Pulses{get;private set;}public int EnemiesHit{get;private set;}
  void Start(){level.player.onPowerPulse.AddListener(Pulse);}
  public void Pulse()
  {
   if(!level.player.IsSuperpowerActive||level.Finished)return;Pulses++;pulseAt=Time.time;var seen=new HashSet<CaatingaEnemy>();Physics2D.SyncTransforms();
   foreach(var c in Physics2D.OverlapCircleAll(level.player.transform.position+Vector3.up*.7f,radius))
   {var enemy=c.GetComponentInParent<CaatingaEnemy>();if(enemy&&seen.Add(enemy)&&!enemy.Dead){enemy.ReceberDano(3,(enemy.transform.position-level.player.transform.position).normalized);EnemiesHit++;}}
   var armadillos=new HashSet<CaatingaTatu>();foreach(var c in Physics2D.OverlapCircleAll(level.player.transform.position+Vector3.up*.7f,radius)){var tatu=c.GetComponentInParent<CaatingaTatu>();if(tatu&&armadillos.Add(tatu))tatu.ReceberDano(3,(tatu.transform.position-level.player.transform.position).normalized);}
   var wilds=new HashSet<CaatingaWildEnemy>();foreach(var c in Physics2D.OverlapCircleAll(level.player.transform.position+Vector3.up*.7f,radius)){var wild=c.GetComponentInParent<CaatingaWildEnemy>();if(wild&&wilds.Add(wild)){wild.ReceberDano(3,(wild.transform.position-level.player.transform.position).normalized);EnemiesHit++;}}
   var foxes=new HashSet<CaatingaFoxBoss>();foreach(var c in Physics2D.OverlapCircleAll(level.player.transform.position+Vector3.up*.7f,radius)){var fox=c.GetComponentInParent<CaatingaFoxBoss>();if(fox&&foxes.Add(fox)){fox.ReceberDano(3,(fox.transform.position-level.player.transform.position).normalized);EnemiesHit++;}}
   if(level.audio)level.audio.Rest();if(level.hud)level.hud.Show("ONDA DO SERTÃO!",.65f);
  }
  void Circle(LineRenderer line,Vector3 center,float r,Color color,float width)
  {line.enabled=true;line.startWidth=line.endWidth=width;line.startColor=line.endColor=color;for(int i=0;i<line.positionCount;i++){float a=i*Mathf.PI*2/(line.positionCount-1);line.SetPosition(i,center+new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,0));}}
  void LateUpdate()
  {
   var center=level.player.transform.position+Vector3.up*.75f;
   if(level.player.IsSuperpowerActive&&!level.player.IsDead)Circle(aura,center,.86f+Mathf.Sin(Time.time*7)*.07f,new Color(1,.7f,.16f,.65f),.045f);else aura.enabled=false;
   float t=(Time.time-pulseAt)/.45f;if(t<1)Circle(shockwave,center,Mathf.Lerp(.4f,radius,t),new Color(1,.8f,.2f,1-t),.10f*(1-t));else shockwave.enabled=false;
  }
 }
}
