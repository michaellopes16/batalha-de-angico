using UnityEngine;
namespace Anjico.Rpg3D {
 public sealed class Sertao3DWater:MonoBehaviour {void OnTriggerEnter(Collider other){var p=other.GetComponent<Sertao3DActor>();if(!p||p.transform.position.y>.3f)return;p.controller.enabled=false;p.transform.position=p.spawn;p.controller.enabled=true;p.Hurt(12,transform.position);Sertao3DWorld.Current.Notice("O riacho é fundo • atravesse pela ponte.");}}

}
