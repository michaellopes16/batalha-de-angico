using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Anjico.Caatinga;
public static class CaatingaNightPreview
{
 const string Marker="Assets/CaatingaLevel/Editor/NightPreviewRequested.txt";
 static int step;static double next;static CaatingaLevel level;static CaatingaEnemy bat,ghost;static float batDistance,ghostDistance;
 const string Out="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 [InitializeOnLoadMethod]static void Load(){EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;if(File.Exists(Marker))EditorApplication.delayCall+=Begin;}
 static void Begin(){if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Begin;return;}File.Delete(Marker);EditorSceneManager.OpenScene(CaatingaNightChapter.Night);SessionState.SetBool("NightPreview",true);EditorApplication.isPlaying=true;}
 static void Changed(PlayModeStateChange state)
 {if(!SessionState.GetBool("NightPreview",false))return;if(state==PlayModeStateChange.EnteredPlayMode){step=0;next=EditorApplication.timeSinceStartup+1;EditorApplication.update+=Tick;}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("NightPreview",false);EditorApplication.delayCall+=()=>EditorSceneManager.OpenScene(CaatingaNightChapter.Day);}}
 static CaatingaEnemy Clone(string species,float x,float y)
 {var src=Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).First(e=>e.name.StartsWith(species));var e=Object.Instantiate(src);e.transform.position=new Vector3(x,y,0);e.left=165;e.right=180;e.attackRange=.1f;e.chaseRadius=8;return e;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying){EditorApplication.update-=Tick;return;}if(EditorApplication.timeSinceStartup<next)return;
  switch(step++){
   case 0:
    level=Object.FindFirstObjectByType<CaatingaLevel>();foreach(var enemy in Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None))enemy.enabled=false;
    level.player.transform.position=new Vector3(170,2.34f,0);level.player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;level.player.enabled=false;Camera.main.transform.position=new Vector3(172,4.2f,-10);
    bat=Clone("Morcego",174,4.1f);ghost=Clone("Fantasma",173.5f,4);bat.enabled=ghost.enabled=true;batDistance=Vector3.Distance(bat.transform.position,level.player.transform.position);ghostDistance=Vector3.Distance(ghost.transform.position,level.player.transform.position);next=EditorApplication.timeSinceStartup+1;break;
   case 1:
    string a=(Vector3.Distance(bat.transform.position,level.player.transform.position)<batDistance&&bat.transform.position.y<4.1f?"PASS ":"FAIL ")+"Bat pursuit approaches player and changes flight height";
    string b=(Vector3.Distance(ghost.transform.position,level.player.transform.position)<ghostDistance&&ghost.transform.position.y<4?"PASS ":"FAIL ")+"Ghost pursuit approaches player and changes flight height";
    File.AppendAllLines(Out+"Validacao-Municao-e-Noite.txt",new[]{a,b});Debug.Log("CAATINGA_NIGHT_PURSUIT: "+a+" | "+b);Object.Destroy(bat.gameObject);Object.Destroy(ghost.gameObject);level.hud.noticePanel.SetActive(false);next=EditorApplication.timeSinceStartup+1;break;
   case 2:ScreenCapture.CaptureScreenshot(Out+"Noite-dos-Encantos.png");next=EditorApplication.timeSinceStartup+.4f;break;
   case 3:EditorApplication.update-=Tick;EditorApplication.isPlaying=false;break;
  }
 }
}
