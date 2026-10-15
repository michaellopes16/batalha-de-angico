using UnityEngine;namespace Anjico.Caatinga {
 [DefaultExecutionOrder(400)]public sealed class CaatingaRewardHat:MonoBehaviour {
  public CaatingaLevel level;public CaatingaHatMasks masks;public Material golden;Material original,originalMounted;SpriteRenderer mounted;MaterialPropertyBlock block;System.Collections.Generic.Dictionary<Sprite,Vector4> lookup;
  void Start(){original=level.player.spriteRenderer.sharedMaterial;block=new MaterialPropertyBlock();lookup=new System.Collections.Generic.Dictionary<Sprite,Vector4>();for(int i=0;i<masks.sprites.Length;i++)lookup[masks.sprites[i]]=masks.bounds[i];var donkey=FindFirstObjectByType<CaatingaDonkey>();if(donkey){mounted=donkey.rider.GetComponentInChildren<SpriteRenderer>(true);originalMounted=mounted.sharedMaterial;}}
  void LateUpdate(){Apply(level.player.spriteRenderer,original);if(mounted)Apply(mounted,originalMounted);}
  void Apply(SpriteRenderer s,Material normal){bool yes=CaatingaAdventureMemory.HatEquipped;s.sharedMaterial=yes?golden:normal;if(!yes||!s.sprite)return;Vector4 rect;if(!lookup.TryGetValue(s.sprite,out rect))rect=Vector4.zero;s.GetPropertyBlock(block);block.SetVector("_HatRect",rect);s.SetPropertyBlock(block);}
 }
}
