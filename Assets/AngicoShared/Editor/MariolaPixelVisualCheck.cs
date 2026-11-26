using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SertaoExploravelV2.Ecos;
using Angico.PixelWorld;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class MariolaPixelVisualCheck {
 const string Key="Angico.MariolaPixelTest", Marker="Assets/AngicoShared/CheckMariolaPixelVisual.txt", Folder="Documentation/Verification/Mariola/";
 static double until,deadline;static int stage;static Keyboard keyboard;static EchoWorld world;static EchoAvatarVariants avatar;static string report="";static Quaternion leg;static Transform bone;static SertaoPixelWorld pixel;
 static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
 static MariolaPixelVisualCheck(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=s=>{if(s!=PlayModeStateChange.EnteredEditMode||!SessionState.GetBool(Key,false))return;SessionState.SetBool(Key,false);Application.runInBackground=SessionState.GetBool(Key+"Background",false);EditorSceneManager.RestoreSceneManagerSetup(JsonUtility.FromJson<Saved>(SessionState.GetString(Key+"Setup","{}")).scenes);};}
 [Serializable]class Saved{public SceneSetup[] scenes;}
 static void Next(float seconds=1){stage++;until=EditorApplication.timeSinceStartup+seconds;}
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);report+="PASS "+message+"\n";File.WriteAllText(Folder+"Visual.txt",report);}
 static void Shot(Camera camera,string name){var old=camera.targetTexture;var rt=RenderTexture.GetTemporary(960,640,24);camera.targetTexture=rt;camera.Render();var active=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(960,640,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,960,640),0,0);tex.Apply();File.WriteAllBytes(Folder+name+".png",tex.EncodeToPNG());Object.DestroyImmediate(tex);RenderTexture.active=active;camera.targetTexture=old;RenderTexture.ReleaseTemporary(rt);}
 static void Stop(string error=null){if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);File.WriteAllText(Folder+"Visual.txt",report+(error==null?"PASS verificação encerrada":"FAIL "+error));EditorApplication.isPlaying=false;}
 static void Tick(){
  if(!SessionState.GetBool(Key,false)){if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(Marker);Directory.CreateDirectory(Folder);if(Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty)){File.WriteAllText(Folder+"Visual.txt","WAIT salve a cena");return;}SessionState.SetString(Key+"Setup",JsonUtility.ToJson(new Saved{scenes=EditorSceneManager.GetSceneManagerSetup()}));SessionState.SetBool(Key+"Background",Application.runInBackground);SessionState.SetBool(Key,true);stage=0;deadline=0;report="";EditorSceneManager.OpenScene("Assets/Angico/Scenes/3D/TrilhasDoSertao.unity");EditorApplication.isPlaying=true;return;}
  if(!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
  double now=EditorApplication.timeSinceStartup;if(deadline==0){deadline=now+90;until=now+4;}if(now<until)return;
  try{if(now>deadline)throw new Exception("Timeout");switch(stage){
   case 0: Application.runInBackground=true;world=Object.FindFirstObjectByType<EchoWorld>();var ui=Object.FindFirstObjectByType<JourneyInterface>();if(ui)ui.SkipDialogue();if(!world.Running)world.Begin();avatar=world.GetComponent<EchoAvatarVariants>();avatar.Choose(true);if(world.Fantasy)world.SwitchRealm();var lessons=world.GetComponent<EchoWorldLessons>();if(lessons){lessons.StopLesson();lessons.enabled=false;}foreach(var e in world.enemies)e.CeaseCombat();Time.timeScale=1;world.player.tutorialLock=false;keyboard=InputSystem.AddDevice<Keyboard>("MariolaVerification");bone=avatar.femaleHuman.GetComponentsInChildren<Transform>().First(t=>t.name.EndsWith("LeftUpLeg"));Next();break;
   case 1:Check(avatar.LocomotionState==avatar.femaleIdle.name,"Mariola parada usa idle");Check(Mathf.Abs(avatar.VisualSole-avatar.SupportFloor)<.04f,"pés apoiados no chão em idle");Shot(world.player.view,"Idle_InGame");InputSystem.QueueStateEvent(keyboard,new KeyboardState(KeyCodeToKey()));leg=bone.localRotation;Next(.45f);break;
   case 2:Check(avatar.LocomotionState==avatar.femaleWalk.name,"movimento seleciona caminhada própria");Check(Quaternion.Angle(leg,bone.localRotation)>1,"pernas mudam de pose ao caminhar");Shot(world.player.view,"Walk_InGame");InputSystem.QueueStateEvent(keyboard,new KeyboardState(UnityEngine.InputSystem.Key.W,UnityEngine.InputSystem.Key.LeftShift));Next(.5f);break;
   case 3:Check(avatar.LocomotionState==avatar.femaleRun.name,"corrida seleciona clipe próprio");Shot(world.player.view,"Run_InGame");InputSystem.QueueStateEvent(keyboard,new KeyboardState());Next(.5f);break;
   case 4:Check(avatar.LocomotionState==avatar.femaleIdle.name,"parar retorna ao idle");world.player.Hit();Next(.2f);break;
   case 5:Check(avatar.LocomotionState==avatar.femaleOwnHurt.name,"dano seleciona animação própria");Shot(world.player.view,"Hurt_InGame");Next(.6f);break;
   case 6:world.SwitchRealm();Next(.3f);break;
   case 7:world.SwitchRealm();Next(.3f);break;
   case 8:Check(avatar.femaleHuman.GetComponent<Animator>().enabled,"Animator continua ativo após alternar mundos");CampaignHub.EnterWorld(0,1);Next(4);break;
   case 9:pixel=Object.FindFirstObjectByType<SertaoPixelWorld>();var pixelUi=Object.FindFirstObjectByType<JourneyInterface>();if(pixelUi)pixelUi.SkipDialogue();while(pixel.IntroActive)pixel.AdvanceIntro(true);Time.timeScale=1;var elder=pixel.GetComponentsInChildren<SpriteRenderer>().First(r=>r.name=="Seu Zé • conversar");Check(elder.sprite==pixel.props[19],"Seu Zé preserva sprite de morador");foreach(var sprite in pixel.props){Check(sprite.bounds.size.x<30&&sprite.bounds.size.y<30,"recorte com limites válidos: "+sprite.name);}pixel.Player.position=elder.transform.position+Vector3.down*2;pixel.view.orthographicSize=5;pixel.view.transform.position=elder.transform.position+new Vector3(0,0,-10);Shot(pixel.view,"Pixel_SeuZe");typeof(SertaoPixelWorld).GetMethod("TalkToSeuZe",Private).Invoke(pixel,null);Next(.3f);break;
   case 10:var portrait=Object.FindObjectsByType<UnityEngine.UI.Image>(FindObjectsSortMode.None).First(i=>i.name=="Retrato de Seu Zé");Check(portrait.sprite&&portrait.sprite.texture.name=="SeuZe","conversa no povoado contém retrato correto");ScreenCapture.CaptureScreenshot(Folder+"Pixel_Dialogue.png");Next(.5f);break;
   case 11:Stop();break;
  }}catch(Exception e){Stop(e.ToString());Debug.LogException(e);}
 }
 static UnityEngine.InputSystem.Key KeyCodeToKey()=>UnityEngine.InputSystem.Key.W;
}

