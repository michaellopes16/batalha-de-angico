using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace Anjico.Caatinga
{
 public sealed class CaatingaRuneNode:MonoBehaviour
 {
  public CaatingaSequence puzzle;public int symbol;public SpriteRenderer glow;
  public void Light(bool on){glow.color=on?new Color(.25f,1,.8f):new Color(.9f,.8f,.5f);}
  void Update(){if(!puzzle||puzzle.Solved||puzzle.level.Finished||puzzle.level.DialogueOpen||(puzzle.level.endScreen&&puzzle.level.endScreen.IsOpen))return;var p=puzzle.level.player.transform.position;bool nearby=Mathf.Abs(p.x-transform.position.x)<1.7f&&Mathf.Abs(p.y-transform.position.y)<2;
#if ENABLE_INPUT_SYSTEM
   if(nearby&&(CaatingaControls.Interact||(Keyboard.current!=null&&Keyboard.current.fKey.wasPressedThisFrame)))puzzle.Press(symbol);
#else
   if(nearby&&Input.GetKeyDown(KeyCode.F))puzzle.Press(symbol);
#endif
  }
 }
}


