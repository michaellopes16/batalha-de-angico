using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Anjico.Caatinga;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif
public static class CaatingaAdventureFinish
{
 const string Marker="Assets/CaatingaLevel/Editor/AdventureFinishRequested.txt",Out="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 static int step;static float next;static CaatingaLevel level;static CaatingaSequence puzzle;static CaatingaTatu tatu;static GameObject blocker;static float patrolX;
 [InitializeOnLoadMethod]static void Load(){EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;if(File.Exists(Marker))EditorApplication.delayCall+=Apply;}
 static void Apply()
 {
  if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}File.Delete(Marker);EditorSceneManager.OpenScene(CaatingaAdventureChapter.Cave);level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();
  level.finalGuardian.baseTint=new Color(.78f,.53f,1);level.finalGuardian.GetComponentInChildren<SpriteRenderer>().color=level.finalGuardian.baseTint;
  foreach(var trap in UnityEngine.Object.FindObjectsByType<CaatingaRockTrap>(FindObjectsSortMode.None)){var rock=trap.rock;rock.GetComponent<CircleCollider2D>().offset=rock.GetComponent<SpriteRenderer>().sprite.bounds.center;}
  EditorSceneManager.MarkSceneDirty(level.gameObject.scene);EditorSceneManager.SaveScene(level.gameObject.scene);EditorSceneManager.OpenScene(CaatingaNightChapter.Night);SessionState.SetBool("AdventureFinish",true);EditorApplication.isPlaying=true;
 }
 static void Changed(PlayModeStateChange state){if(!SessionState.GetBool("AdventureFinish",false))return;if(state==PlayModeStateChange.EnteredPlayMode){step=0;next=Time.time+.5f;EditorApplication.update+=Tick;}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("AdventureFinish",false);EditorApplication.delayCall+=()=>EditorSceneManager.OpenScene(CaatingaNightChapter.Day);}}
 static void Check(bool ok,string message){string text=(ok?"PASS ":"FAIL ")+message;File.AppendAllLines(Out+"Validacao-Pocao-Tatu-e-Caverna.txt",new[]{text});Debug.Log("CAATINGA_ADVENTURE_FOCUSED: "+text);}
 static void Key(bool down){
#if ENABLE_INPUT_SYSTEM
  InputSystem.QueueStateEvent(Keyboard.current,down?new KeyboardState(UnityEngine.InputSystem.Key.F):new KeyboardState());
#endif
 }
 static void Tick()
 {
  if(!EditorApplication.isPlaying){EditorApplication.update-=Tick;return;}if(Time.time<next)return;next=Time.time+.25f;
  switch(step++){
   case 0:
    level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();foreach(var e in UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None))e.enabled=false;foreach(var e in UnityEngine.Object.FindObjectsByType<CaatingaTatu>(FindObjectsSortMode.None))e.enabled=false;
    puzzle=UnityEngine.Object.FindFirstObjectByType<CaatingaSequence>();var node=puzzle.nodes.First(n=>n.symbol==0);level.player.transform.position=new Vector3(node.transform.position.x,.03f,0);level.player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;Physics2D.SyncTransforms();Key(true);break;
   case 1:Key(false);Check(puzzle.Progress==1,"F keyboard input activates only the nearby correct altar");
    level.player.transform.position=new Vector3(18,1.84f,0);level.player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;level.hud.noticePanel.SetActive(false);next=Time.time+.6f;break;
   case 2:ScreenCapture.CaptureScreenshot(Out+"Noite-Terrenos-e-Pocao.png");next=Time.time+.3f;break;
   case 3:
    level.player.transform.position=new Vector3(5,.03f,0);var src=UnityEngine.Object.FindObjectsByType<CaatingaTatu>(FindObjectsSortMode.None).First();tatu=UnityEngine.Object.Instantiate(src);tatu.name="Tatu • teste visão";tatu.transform.position=new Vector3(10,.03f,0);tatu.left=-10;tatu.right=20;tatu.enabled=true;
    blocker=new GameObject("Parede • teste visão",typeof(BoxCollider2D));blocker.transform.position=new Vector3(7.5f,1.5f,0);blocker.GetComponent<BoxCollider2D>().size=new Vector2(.5f,3);patrolX=tatu.transform.position.x;Physics2D.SyncTransforms();next=Time.time+.5f;break;
   case 4:Check(tatu.Current==CaatingaTatu.State.Walking&&Mathf.Abs(tatu.transform.position.x-patrolX)>.1f,"Tatu patrols without seeing Caju through a solid wall");UnityEngine.Object.Destroy(blocker);next=Time.time+.15f;break;
   case 5:Check(tatu.Current==CaatingaTatu.State.Preparing,"Tatu begins attack once the sight obstruction is removed");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;break;
  }
 }
}

