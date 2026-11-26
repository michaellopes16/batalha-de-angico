using UnityEngine;
namespace SertaoExploravelV2 {
[RequireComponent(typeof(ParticleSystem))]
public sealed class SertaoDustVortex : MonoBehaviour {
 const int Count=56;
 readonly ParticleSystem.Particle[] dust=new ParticleSystem.Particle[Count];
 ParticleSystem ps;
 void Awake(){ps=GetComponent<ParticleSystem>();ps.Play();}
 void LateUpdate(){
  float t=Time.time;
  for(int i=0;i<Count;i++){
   float h=Mathf.Repeat(i*.381966f+t*(.52f+(i%3)*.1f),1);
   float a=i*2.399963f+t*(7.5f+h*3)+h*4;
   float radius=.29f+h*.54f+.12f*Mathf.Sin(i*4.3f+t*5);
   dust[i].position=new Vector3(Mathf.Cos(a)*radius,h*1.65f,Mathf.Sin(a)*radius);
   dust[i].startSize=.11f+h*.24f;
   dust[i].startColor=new Color(1,.69f,.34f,Mathf.Sin(h*Mathf.PI)*.55f);
   dust[i].rotation=i*39+t*45;
   dust[i].remainingLifetime=dust[i].startLifetime=1;
  }
  ps.SetParticles(dust,Count);
 }
}
}
