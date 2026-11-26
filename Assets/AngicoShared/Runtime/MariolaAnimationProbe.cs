using System;
using System.IO;
using System.Linq;
using UnityEngine;
using SertaoExploravelV2.Ecos;
public sealed class MariolaAnimationProbe:MonoBehaviour {
 public GameObject model;
 public AnimationClip[] clips;
 MariolaPosePlayer player;
 int index,frame;
 float time;
 string report="";
 string Folder=>Path.Combine(Application.dataPath,"../../MariolaVerification");
 void Start(){Directory.CreateDirectory(Folder);player=new MariolaPosePlayer(model,clips);Application.runInBackground=true;}
 void Update(){
  try {
   if(index>=clips.Length){File.WriteAllText(Path.Combine(Folder,"Runtime.txt"),report);Application.Quit();return;}
   var clip=clips[index];if(!clip)throw new Exception("Missing clip "+index);
   if(frame==0){
    var bones=model.GetComponentsInChildren<Transform>();
    player.Sample(clip,clip.length*.1f);var before=bones.Select(b=>b.localRotation).ToArray();
    player.Sample(clip,clip.length*.6f);
    float delta=bones.Select((b,i)=>Quaternion.Angle(before[i],b.localRotation)).Max();
    if(index!=0&&delta<1)throw new Exception(clip.name+" frozen; max angle="+delta);
    report+="PASS "+clip.name+" bone motion="+delta.ToString("F2")+" degrees\n";
   }
   time+=Time.deltaTime; player.Sample(clip,Mathf.Repeat(time,clip.length));
   if(frame==20)ScreenCapture.CaptureScreenshot(Path.Combine(Folder,clip.name+".png"));
   if(time>2){index++;frame=0;time=0;}else frame++;
  }catch(Exception e){File.WriteAllText(Path.Combine(Folder,"Runtime.txt"),report+"FAIL "+e);Application.Quit();}
 }
 void OnDestroy(){player?.Dispose();}
}
