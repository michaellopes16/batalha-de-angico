using UnityEngine;
namespace Anjico.Rpg3D {
 public sealed class Sertao3DCamera:MonoBehaviour {public Transform target;public Vector3 offset=new Vector3(12,17,-12);void LateUpdate(){if(!target)return;transform.position=Vector3.Lerp(transform.position,target.position+offset,1-Mathf.Exp(-Time.deltaTime*6));transform.rotation=Quaternion.LookRotation(-offset);}}

}
