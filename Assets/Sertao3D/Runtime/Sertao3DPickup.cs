using UnityEngine;
namespace Anjico.Rpg3D {
 public sealed class Sertao3DPickup:MonoBehaviour {public int kind;public bool taken;Vector3 basePosition;void Start(){basePosition=transform.position;}void Update(){transform.Rotate(0,Time.deltaTime*65,0);transform.position=basePosition+Vector3.up*Mathf.Sin(Time.time*2.5f)*.08f;var w=Sertao3DWorld.Current;if(w&&w.player&&!w.player.Dead&&!w.Paused&&Vector3.Distance(w.player.transform.position,basePosition)<1.3f)w.Collect(this);}}

}
