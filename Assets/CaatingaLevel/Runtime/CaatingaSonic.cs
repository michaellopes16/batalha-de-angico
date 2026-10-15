using UnityEngine;
namespace Anjico.Caatinga
{
 public sealed class CaatingaSonic:MonoBehaviour
 {
  public CaatingaEnemy enemy;public CaatingaLevel level;public LineRenderer ring;float next=2,warningUntil,pulseAt=-99;public int Pulses{get;private set;}
  void Update(){if(enemy.Dead||level.Finished){ring.enabled=false;return;}float distance=Mathf.Abs(level.player.transform.position.x-transform.position.x);
   if(warningUntil>0&&Time.time>=warningUntil){warningUntil=0;pulseAt=Time.time;Pulses++;next=Time.time+3.4f;if(distance<4.5f&&level.player.GetComponent<Collider2D>().bounds.min.y<.7f)level.Hit(transform.position);if(level.audio)level.audio.Play(level.audio.attack,.7f);}
   if(warningUntil==0&&Time.time>next&&distance<7){warningUntil=Time.time+.8f;level.Show("GUARDIÃO DO ECO\nA onda vem pelo chão. Pule quando a luz roxa piscar!",1.2f);}
   bool warning=warningUntil>0;float t=(Time.time-pulseAt)/.55f;ring.enabled=warning||t<1;if(!ring.enabled)return;float radius=warning?.7f+.1f*Mathf.Sin(Time.time*18):Mathf.Lerp(.3f,4.5f,t);ring.startWidth=ring.endWidth=.08f;ring.startColor=ring.endColor=new Color(.7f,.4f,1,warning?.9f:1-t);Vector3 center=new Vector3(transform.position.x,.25f,0);for(int i=0;i<ring.positionCount;i++){float a=i*Mathf.PI*2/(ring.positionCount-1);ring.SetPosition(i,center+new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius*.16f,0));}
  }
 }
}
