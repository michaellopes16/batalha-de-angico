using UnityEngine;
namespace SertaoExploravelV2.Ecos {
public sealed class EchoPulse:MonoBehaviour {
 LineRenderer line;float age;
 public static void Create(Vector3 at,Material material){var g=new GameObject("Pulso de Tareco");g.transform.position=at+Vector3.up*.15f;var p=g.AddComponent<EchoPulse>();p.line=g.AddComponent<LineRenderer>();p.line.sharedMaterial=material;p.line.positionCount=48;p.line.loop=true;p.line.useWorldSpace=false;p.line.startWidth=p.line.endWidth=.08f;}
 void Update(){age+=Time.deltaTime;float radius=Mathf.Lerp(.4f,3.2f,age/.4f);for(int i=0;i<48;i++){float a=i*Mathf.PI*2/48;line.SetPosition(i,new Vector3(Mathf.Sin(a)*radius,0,Mathf.Cos(a)*radius));}line.startWidth=line.endWidth=Mathf.Max(0,.1f*(1-age/.4f));if(age>.4f)Destroy(gameObject);}
}
}
