using UnityEngine;
namespace Anjico.Rpg3D {
 public sealed class Sertao3DFx:MonoBehaviour {public float life=.6f,grow;float age;void Update(){age+=Time.deltaTime;transform.localScale=Vector3.one*(.15f+age*grow);if(age>life)Destroy(gameObject);}}

}
