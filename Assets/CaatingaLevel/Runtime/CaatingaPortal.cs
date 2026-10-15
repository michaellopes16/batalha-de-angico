using UnityEngine;using UnityEngine.InputSystem;using TMPro;namespace Anjico.Caatinga {
 public sealed class CaatingaPortal:MonoBehaviour {
  public CaatingaLevel level;public CaatingaGauntlet encounter;public TMP_Text text;public Transform ring;public LineRenderer[] spirals,sparks;public AudioClip openingSound;float opened;bool announced;public int OpenAnnouncements{get;private set;}
  void OnEnable(){opened=Time.unscaledTime;announced=false;Announce();}
  void Announce(){if(announced||!encounter||!encounter.Cleared)return;announced=true;OpenAnnouncements++;if(level&&level.audio)level.audio.Play(openingSound,.85f);}
  void Update(){Announce();float pulse=1+Mathf.Sin(Time.time*3)*.025f;if(ring)ring.localScale=new Vector3(pulse,1,1);
   if(spirals!=null)for(int k=0;k<spirals.Length;k++){var line=spirals[k];if(!line)continue;for(int i=0;i<line.positionCount;i++){float t=i/(float)(line.positionCount-1),a=t*Mathf.PI*4+Time.time*(k%2==0?.8f:-.65f)+k*2.1f,rad=.12f+.78f*t;line.SetPosition(i,new Vector3(Mathf.Cos(a)*rad,1.7f+Mathf.Sin(a)*rad*1.65f,0));}}
   if(sparks!=null)for(int k=0;k<sparks.Length;k++){float a=k*Mathf.PI*2/sparks.Length+Time.time*.45f;sparks[k].transform.localPosition=new Vector3(Mathf.Cos(a)*1.12f,1.7f+Mathf.Sin(a)*1.7f,0);float s=.045f+.015f*Mathf.Sin(Time.time*4+k);sparks[k].transform.localScale=Vector3.one*s;}
   if(level.Finished||level.DialogueOpen||!encounter||!encounter.Cleared)return;text.text=CaatingaControls.Hint("PORTAL ABERTO\nF • ATRAVESSAR");bool use=Keyboard.current!=null&&Keyboard.current.fKey.wasPressedThisFrame||CaatingaControls.Interact;if(use&&Time.unscaledTime>opened+.6f&&Vector2.Distance(level.player.transform.position,transform.position)<2.8f){var mount=FindFirstObjectByType<CaatingaDonkey>();if(mount&&(mount.Mounting||!mount.Mounted&&mount.Recoverable&&Vector2.Distance(level.player.transform.position,mount.transform.position)<2.5f))return;if(string.IsNullOrEmpty(level.nextScene))level.Finish();else level.LoadNextLevel();}}
 }
}

