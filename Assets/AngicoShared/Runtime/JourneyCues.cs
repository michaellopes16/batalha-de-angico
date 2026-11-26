using UnityEngine;
namespace Angico.PixelWorld {
public static class JourneyCues {
 public enum Cue{EnemyDefeated,Success,Failure,Light}
 static readonly AudioClip[] clips=new AudioClip[4];public static int DefeatsPlayed{get;private set;}public static int SuccessesPlayed{get;private set;}
 public static void Play(Cue cue,Vector3 at,float pitch=1){int index=(int)cue;if(!clips[index])clips[index]=Build(cue);var go=new GameObject("Sinal sonoro • "+cue);go.transform.position=at;var source=go.AddComponent<AudioSource>();source.clip=clips[index];source.volume=cue==Cue.Light?.25f:.6f;source.pitch=pitch;source.spatialBlend=0;source.Play();Object.Destroy(go,clips[index].length/Mathf.Max(.1f,pitch)+.1f);if(cue==Cue.EnemyDefeated)DefeatsPlayed++;if(cue==Cue.Success)SuccessesPlayed++;}
 static AudioClip Build(Cue cue){const int rate=22050;float duration=cue==Cue.Success?.85f:cue==Cue.Light?.19f:.38f;var data=new float[Mathf.CeilToInt(duration*rate)];for(int i=0;i<data.Length;i++){float t=i/(float)rate;float value=0;
  if(cue==Cue.Success){float[] notes={523.25f,659.25f,783.99f,1046.5f};for(int n=0;n<notes.Length;n++){float u=t-n*.11f;if(u>=0)value+=Tone(notes[n],u)*Mathf.Exp(-u*6)*.25f;}}
  else if(cue==Cue.EnemyDefeated){value=Tone(520*Mathf.Pow(.42f,t/duration),t)*Mathf.Exp(-t*8)*.65f;if(t>.13f)value+=Tone(784,t-.13f)*Mathf.Exp(-(t-.13f)*18)*.27f;}
  else if(cue==Cue.Failure)value=Tone(t<.15f?220:164.81f,t)*Mathf.Sin(Mathf.PI*t/duration)*.55f;
  else value=Tone(440,t)*Mathf.Sin(Mathf.PI*t/duration)*.55f;
  data[i]=Mathf.Clamp(value,-.8f,.8f)*Mathf.Clamp01(t/.006f)*Mathf.Clamp01((duration-t)/.025f);
 }var clip=AudioClip.Create("Angico • "+cue,data.Length,1,rate,false);clip.SetData(data,0);clip.hideFlags=HideFlags.DontUnloadUnusedAsset;return clip;}
 static float Tone(float hz,float t)=>Mathf.Sin(t*hz*2*Mathf.PI)*.8f+Mathf.Sin(t*hz*4*Mathf.PI)*.2f;
}
}
