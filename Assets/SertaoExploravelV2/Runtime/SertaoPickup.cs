using UnityEngine;
namespace SertaoExploravelV2 {
public sealed class SertaoPickup : MonoBehaviour {
 public SertaoV2Explorer player;
 public int points=10;
 Vector3 origin;
 void Start(){origin=transform.position;}
 void Update(){
  transform.position=origin+Vector3.up*(.13f*Mathf.Sin(Time.time*3+origin.x));
  transform.Rotate(0,100*Time.deltaTime,0);
  if(player&&(player.transform.position+Vector3.up*.7f-transform.position).sqrMagnitude<.95f&&player.Collect(points))gameObject.SetActive(false);
 }
}
}
