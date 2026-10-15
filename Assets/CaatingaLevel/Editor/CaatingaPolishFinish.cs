using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using Anjico.Caatinga;
public static class CaatingaPolishFinish
{
 const string Marker="Assets/CaatingaLevel/Editor/PolishFinishRequested.txt";
 static double next;static int step,charges;static List<string> report;static CaatingaLevel level;
 [InitializeOnLoadMethod]static void Load()
 {
  if(File.Exists(Marker))EditorApplication.delayCall+=Apply;
  if(SessionState.GetBool("CaatingaPolishFinish",false)){EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;}
 }
 static void Apply()
 {
  if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}
  if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;EditorApplication.delayCall+=Apply;return;}
  level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();
  foreach(var t in level.hud.GetComponentsInChildren<TMP_Text>(true))t.overflowMode=TextOverflowModes.Overflow;
  foreach(var t in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))t.overflowMode=TextOverflowModes.Overflow;
  var main=level.player.GetComponent<CaatingaDust>().dust.main;main.loop=true;
  var portrait=GameObject.Find("Caju • sangue e vidas/Retrato/Caju");
  EditorSceneManager.MarkSceneDirty(level.gameObject.scene);EditorSceneManager.SaveScene(level.gameObject.scene);AssetDatabase.SaveAssets();File.Delete(Marker);
  SessionState.SetBool("CaatingaPolishFinish",true);EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;EditorApplication.isPlaying=true;
 }
 static void Play(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool("CaatingaPolishFinish",false))return;SessionState.SetBool("CaatingaPolishFinish",false);level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();next=EditorApplication.timeSinceStartup+1;step=0;report=new List<string>();EditorApplication.update+=Tick;}
 static void Check(bool ok,string name){report.Add((ok?"PASS ":"FAIL ")+name);}
 static void Tick()
 {
  if(!EditorApplication.isPlaying){EditorApplication.update-=Tick;return;}if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.7;
  var fx=level.player.GetComponent<CaatingaDust>();
  switch(step++)
  {
   case 0:
    level.hud.coinsLabel.ForceMeshUpdate();Check(level.hud.coinsLabel.textInfo.meshInfo[0].vertexCount>0,"Coin count has visible text geometry");
    foreach(var t in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))if(t.name=="Nome"){t.ForceMeshUpdate();Check(t.textInfo.meshInfo[0].vertexCount>0,"Caju name has visible text geometry");}
    fx.Puff(15);next=EditorApplication.timeSinceStartup+.12;break;
   case 1:Check(fx.dust.particleCount>0,"Dust particles render and simulate");break;
   case 2:Check(fx.dust.particleCount==0,"Dust fades without accumulating particles");charges=level.powerUps;level.player.AtivarSuperpoder();next=EditorApplication.timeSinceStartup+2;break;
   case 3:Check(level.player.IsSuperpowerActive&&level.powerUps==charges-1&&level.player.superpowerCharges==level.powerUps,"Power activation consumes exactly one charge");
    level.hud.noticePanel.SetActive(false);break;
   case 4:ScreenCapture.CaptureScreenshot("C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Interface-Caatinga.png");break;
   default:File.WriteAllLines("Assets/CaatingaLevel/Generated/PolishFinishValidation.txt",report);Debug.Log("CAATINGA_POLISH_FINISH: "+string.Join(" | ",report));EditorApplication.update-=Tick;EditorApplication.isPlaying=false;break;
  }
 }
}
