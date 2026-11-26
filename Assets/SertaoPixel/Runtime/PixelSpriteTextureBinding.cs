using UnityEngine;
namespace Angico.PixelWorld {
// Keep each renderer's sheet explicit when WebGL batches sprites sharing a material.
// Animation frames can come from a different sheet than the resting pose.
[DefaultExecutionOrder(900)]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class PixelSpriteTextureBinding:MonoBehaviour {
 SpriteRenderer visual;MaterialPropertyBlock properties;Texture texture;
 void Awake(){visual=GetComponent<SpriteRenderer>();properties=new MaterialPropertyBlock();Bind();}
 void LateUpdate(){Bind();}
 void Bind(){if(!visual||!visual.sprite)return;var next=visual.sprite.texture;if(texture==next)return;
  visual.GetPropertyBlock(properties);properties.SetTexture("_MainTex",next);visual.SetPropertyBlock(properties);texture=next;
 }
}
}
