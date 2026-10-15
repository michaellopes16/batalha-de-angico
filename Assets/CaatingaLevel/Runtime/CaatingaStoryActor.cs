using UnityEngine;
namespace Anjico.Caatinga {
 [System.Serializable]public sealed class CaatingaStoryClip {public string state;public Sprite[] frames;public float fps=8;public float[] times;public float duration;public bool loop=true;}
 public sealed class CaatingaStoryActor:MonoBehaviour {
  public bool playerActor,mountedActor;public SpriteRenderer visual;public CaatingaStoryClip[] clips;public string state="parado";float clock;
  public void Play(string value){if(state==value)return;state=value;clock=0;Render();}
  void OnEnable(){clock=0;Render();}
  void Update(){clock+=Time.unscaledDeltaTime;Render();}
  void Render(){if(clips==null||!visual)return;var active=playerActor&&CaatingaAvatar.Female&&CaatingaAvatar.Catalog?(mountedActor?CaatingaAvatar.Catalog.femaleMountedStory:CaatingaAvatar.Catalog.femaleStory):clips;var clip=System.Array.Find(active,c=>c.state==state);if(clip==null||clip.frames.Length==0)return;int index=Mathf.FloorToInt(clock*clip.fps)%clip.frames.Length;if(clip.times!=null&&clip.times.Length==clip.frames.Length&&clip.duration>0){float t=clip.loop?Mathf.Repeat(clock,clip.duration):Mathf.Min(clock,clip.duration);index=0;for(int i=0;i<clip.times.Length;i++)if(t>=clip.times[i])index=i;}visual.sprite=clip.frames[index];}
 }
}
