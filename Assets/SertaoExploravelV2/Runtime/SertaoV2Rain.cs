using UnityEngine;
namespace SertaoExploravelV2 {
public class SertaoV2Rain : MonoBehaviour {
 public Transform target;
 void LateUpdate(){if(target)transform.position=new Vector3(target.position.x,target.position.y+17,target.position.z);}
}
}
