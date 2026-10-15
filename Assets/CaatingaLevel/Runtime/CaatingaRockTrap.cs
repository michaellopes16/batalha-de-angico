using UnityEngine;
namespace Anjico.Caatinga
{
 public sealed class CaatingaRockTrap:MonoBehaviour
 {
  public CaatingaLevel level;public Transform rock;public SpriteRenderer warning;public float offset,period=3.8f,top=7,bottom=-2;
  public bool Dropping{get;private set;}Collider2D hitbox;SpriteRenderer visual;
  void Awake(){hitbox=rock.GetComponent<Collider2D>();visual=rock.GetComponent<SpriteRenderer>();}
  void Update(){if(level.Finished){hitbox.enabled=false;return;}float phase=Mathf.Repeat(Time.time+offset,period);bool warn=phase<.85f;Dropping=phase>=.85f&&phase<1.85f;warning.enabled=warn;warning.color=new Color(1,.35f,.1f,.5f+.5f*Mathf.Sin(Time.time*16));visual.enabled=Dropping;hitbox.enabled=Dropping;if(Dropping)rock.localPosition=new Vector3(0,Mathf.Lerp(top,bottom,(phase-.85f)),0);}
 }
}
