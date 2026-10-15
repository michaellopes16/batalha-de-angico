using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Anjico.Caatinga;
public static class CaatingaDeathScaleFix {
 const string Marker="Assets/CaatingaLevel/Editor/DeathScaleRequested.txt",Out="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 static float next;static int step;static CaatingaLevel level;
 [InitializeOnLoadMethod]static void Init(){EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;if(File.Exists(Marker))EditorApplication.delayCall+=Apply;}
 static void Apply(){if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}if(EditorApplication.isPlaying)return;level=Object.FindFirstObjectByType<CaatingaLevel>();var t=typeof(CaatingaCombatPolish);t.GetField("level",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,level);t.GetMethod("BuildDeath",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);AssetDatabase.SaveAssets();File.Delete(Marker);SessionState.SetBool("DeathScalePreview",true);EditorApplication.isPlaying=true;}
 static void Changed(PlayModeStateChange s){if(!SessionState.GetBool("DeathScalePreview",false))return;if(s==PlayModeStateChange.EnteredPlayMode){step=0;next=Time.time+.5f;EditorApplication.update+=Tick;}if(s==PlayModeStateChange.EnteredEditMode)SessionState.SetBool("DeathScalePreview",false);}
 static void Tick(){if(!EditorApplication.isPlaying){EditorApplication.update-=Tick;return;}if(Time.time<next)return;next=Time.time+.3f;switch(step++){
 case 0:level=Object.FindFirstObjectByType<CaatingaLevel>();level.hud.noticePanel.SetActive(false);level.player.transform.position=new Vector3(10,.03f,0);next=Time.time+.6f;break;
 case 1:var anim=level.player.GetComponentInChildren<Animator>();var idle=anim.runtimeAnimatorController.animationClips.First(c=>c.name=="parado");var s=(Sprite)AnimationUtility.GetObjectReferenceCurve(idle,AnimationUtility.GetObjectReferenceCurveBindings(idle).First(b=>b.type==typeof(SpriteRenderer)))[0].value;var d=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/CaatingaLevel/Generated/CajuMortePose00.asset");File.WriteAllText(Out+"Ajuste-Escala-Morte.txt","Idle visible height: "+CaatingaCombatPolish.VisibleHeight(s)+"\nDeath first pose height: "+d.bounds.size.y+"\nUniform sprite scale applied to all 12 poses\n");ScreenCapture.CaptureScreenshot(Out+"Caju-Escala-Parado.png");next=Time.time+.3f;break;
 case 2:level.Respawn();next=Time.time+.15f;break;
 case 3:ScreenCapture.CaptureScreenshot(Out+"Caju-Escala-Morte-Inicio.png");next=Time.time+1.1f;break;
 case 4:ScreenCapture.CaptureScreenshot(Out+"Caju-Escala-Morte-Fim.png");next=Time.time+.8f;break;
 case 5:EditorApplication.update-=Tick;EditorApplication.isPlaying=false;break;
 }}
}
