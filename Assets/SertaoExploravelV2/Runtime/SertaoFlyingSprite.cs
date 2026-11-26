using UnityEngine;
namespace SertaoExploravelV2 {
public sealed class SertaoFlyingSprite : MonoBehaviour {
 public Camera view;
 public SpriteRenderer art;
 public Sprite[] frames;
 void LateUpdate(){
  if(!view||!art||frames==null||frames.Length==0)return;
  transform.rotation=Quaternion.LookRotation(view.transform.forward,Vector3.up);
  art.sprite=frames[(int)(Time.time*10)%frames.Length];
 }
}
}
