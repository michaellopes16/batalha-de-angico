using UnityEngine;
namespace Anjico.Caatinga {
 // Animator write-defaults can restore the old centered-sprite height.
 // Cajá's trimmed sprites use a foot pivot; anchor after animation evaluation.
 [DefaultExecutionOrder(450)]public sealed class CaatingaAvatarFootAnchor:MonoBehaviour {
  public CaatingaLevel level;
  void LateUpdate(){if(!level||!CaatingaAvatar.Female)return;var p=level.player;var s=p.spriteRenderer;if(!s||!s.sprite||!s.enabled)return;var box=p.GetComponent<BoxCollider2D>();var foot=box.transform.TransformPoint(new Vector3(box.offset.x,box.offset.y-box.size.y*.5f,0));var t=s.transform;var position=t.position;position.y=foot.y-t.TransformVector(Vector3.up*s.sprite.bounds.min.y).y;t.position=position;}
 }
}
