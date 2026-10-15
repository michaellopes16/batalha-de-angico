using UnityEngine;
namespace Anjico.Caatinga {
 // Sprite poses carry the mounting motion. Alpha blending duplicates the silhouettes
 // and reduces their coverage, so the mounted actor always has one opaque renderer.
 [DefaultExecutionOrder(300)] public sealed class CaatingaMountBlend:MonoBehaviour {
  public CaatingaDonkey donkey;public SpriteRenderer visual;
  void OnEnable(){var ghost=transform.parent?transform.parent.Find("Transição suave • montaria"):null;if(ghost)ghost.gameObject.SetActive(false);}
  void LateUpdate(){if(donkey&&donkey.Mounted&&visual)visual.color=Color.white;}
 }
}
