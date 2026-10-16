using UnityEngine;
namespace Anjico.Caatinga {
 [DefaultExecutionOrder(-500)]public sealed class CaatingaAvatarBinding:MonoBehaviour {
  public CaatingaLevel level;public UnityEngine.UI.Image hudPortrait;public TMPro.TMP_Text hudName;
  void Awake(){
   // Legacy segmented gait hides the full-body animation sprites.
   foreach(var gait in FindObjectsByType<CajaContinuousGait>(FindObjectsInactive.Include,FindObjectsSortMode.None)){gait.enabled=false;if(gait.rig)gait.rig.gameObject.SetActive(false);if(gait.level&&gait.level.player&&gait.level.player.spriteRenderer)gait.level.player.spriteRenderer.forceRenderingOff=false;}
   var a=CaatingaAvatar.Catalog;if(!a)return;
   if(hudPortrait){hudPortrait.sprite=CaatingaAvatar.Female?a.femalePortrait:a.malePortrait;hudPortrait.preserveAspect=true;}
   if(hudName)hudName.text=CaatingaAvatar.Name.ToUpperInvariant();
   if(level&&CaatingaAvatar.Female){var p=level.player;if(!p.animator)p.animator=p.GetComponentInChildren<Animator>(true);if(!p.spriteRenderer)p.spriteRenderer=p.GetComponentInChildren<SpriteRenderer>(true);p.animator.runtimeAnimatorController=a.femaleController;p.spriteRenderer.sprite=a.femaleStanding;var box=p.GetComponent<BoxCollider2D>();var t=p.spriteRenderer.transform;t.localPosition=new Vector3(t.localPosition.x,box.offset.y-box.size.y*.5f,t.localPosition.z);var donkey=FindFirstObjectByType<CaatingaDonkey>();if(donkey){donkey.ridingAnimator.runtimeAnimatorController=a.femaleMountedController;}}
   var j=FindFirstObjectByType<CaatingaJourney>();if(j&&!j.opening&&j.token){var image=j.token.GetComponent<UnityEngine.UI.Image>();if(image){image.sprite=CaatingaAvatar.Female?a.femalePortrait:a.malePortrait;image.preserveAspect=true;}}
  }
 }
}
