using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Anjico.Caatinga;
public static class CaatingaExpansionValidation
{
 static CaatingaLevel level;static Rigidbody2D body;static int step,charges,pulses,lives;static double next;static List<string> report;
 static CaatingaEnemy a,b;static CaatingaPower power;static bool previousWallInput;
 [InitializeOnLoadMethod]static void Load(){if(SessionState.GetBool("CaatingaExpansionTest",false)){EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;}}
 public static void Arm(){SessionState.SetBool("CaatingaExpansionTest",true);EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;EditorApplication.isPlaying=true;}
 static void Play(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool("CaatingaExpansionTest",false))return;SessionState.SetBool("CaatingaExpansionTest",false);EditorApplication.delayCall+=Run;}
 [MenuItem("Tools/Caatinga/Validar expansão no Play")]
 public static void Run(){if(!EditorApplication.isPlaying)return;level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();body=level.player.GetComponent<Rigidbody2D>();power=level.GetComponent<CaatingaPower>();step=0;report=new List<string>();next=EditorApplication.timeSinceStartup+1;EditorApplication.update-=Tick;EditorApplication.update+=Tick;}
 static void Check(bool ok,string name){report.Add((ok?"PASS ":"FAIL ")+name);}
 static void Wait(float s){next=EditorApplication.timeSinceStartup+s;}
 static void Move(Vector2 p){level.player.transform.position=p;body.velocity=Vector2.zero;Physics2D.SyncTransforms();}
 static CaatingaEnemy Clone(float x,int health)
 {var source=UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).First(e=>e.name.StartsWith("Cobra • guardiã")&&!e.Dead&&!e.name.Contains("(Clone)"));var clone=UnityEngine.Object.Instantiate(source);clone.transform.position=new Vector3(x,.03f,0);clone.speed=0;clone.attackRange=.01f;clone.left=x-1;clone.right=x+1;clone.health=health;Physics2D.SyncTransforms();return clone;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying||!level){EditorApplication.update-=Tick;return;}if(step==1)body.velocity=new Vector2(4,body.velocity.y);if(EditorApplication.timeSinceStartup<next)return;Wait(.25f);
  try
  {
   switch(step++)
   {
    case 0:
     foreach(var c in UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None))
     {var sr=c.GetComponent<SpriteRenderer>();if(sr&&!c.isTrigger&&(c.name.StartsWith("Parede")||c.name.StartsWith("Plataforma")))Check(Vector2.Distance(c.offset,sr.localBounds.center)<.01f&&Vector2.Distance(c.size,sr.localBounds.size)<.01f,"Visible block matches collision: "+c.name);}
     var filter=new ContactFilter2D();filter.useTriggers=false;filter.SetLayerMask(~0);var hits=new RaycastHit2D[30];int count=Physics2D.BoxCast(new Vector2(106,.85f),new Vector2(.7f,1.55f),0,Vector2.right,filter,hits,14);
     Check(!hits.Take(count).Any(h=>h.collider&&!h.collider.GetComponent<PlatformEffector2D>()&&h.collider.bounds.max.y>.1f),"No invisible barrier along lower wall-course route");
     Check(UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).Count(e=>e.name.StartsWith("Cobra • guardiã"))==3,"Snake nest has three animated guardians");
     Check(level.totalRelics==40,"Expanded route contains 40 stars");
     Check(UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Finish).transform.position.x>274,"Finish moved to expanded village");
     level.player.enabled=false;Move(new Vector2(106,.03f));body.velocity=new Vector2(4,0);Wait(3.25f);break;
    case 1:
     Check(level.player.transform.position.x>118,"Physics traversal passes beneath both walls");body.velocity=Vector2.zero;level.player.enabled=true;
     previousWallInput=level.player.requireInputTowardWall;level.player.requireInputTowardWall=false;Move(new Vector2(112.2f,4.5f));Wait(.4f);break;
    case 2:Check(level.player.IsWallSliding,"Aligned left wall still supports wall sliding");level.player.Pular();Wait(.05f);break;
    case 3:Check(body.velocity.y>0&&body.velocity.x<0,"Aligned left wall supports wall jump");level.player.requireInputTowardWall=previousWallInput;Move(new Vector2(119.5f,8.78f));Wait(.8f);break;
    case 4:
     Check(level.player.IsGrounded,"Player lands at top reward ledge");var camera=Camera.main;var top=camera.transform.position.y+camera.orthographicSize;var bottom=camera.transform.position.y-camera.orthographicSize;
     foreach(var par in UnityEngine.Object.FindObjectsByType<CaatingaParallax>(FindObjectsSortMode.None)){var bounds=par.GetComponentsInChildren<SpriteRenderer>().First().bounds;Check(bounds.max.y>=top&&bounds.min.y<=bottom,"Background covers elevated camera: "+par.name);}
     Check(camera.WorldToViewportPoint(level.player.transform.position+Vector3.up).y<.9f,"Caju remains inside high camera framing");level.hud.noticePanel.SetActive(false);ScreenCapture.CaptureScreenshot("C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Ruinas-Caatinga-Corrigidas.png");Wait(.25f);break;
    case 5:Move(new Vector2(5,.03f));charges=level.powerUps;level.player.AtivarSuperpoder();Wait(2.5f);break;
    case 6:Check(level.player.IsSuperpowerActive&&level.powerUps==charges-1,"Activation consumes a charge and starts power");Check(power.Pulses>0,"Activation creates initial shockwave");a=Clone(level.player.transform.position.x+2.2f,3);b=Clone(level.player.transform.position.x+3.4f,3);pulses=power.Pulses;level.player.AtivarSuperpoder();Wait(.1f);break;
    case 7:Check(power.Pulses==pulses+1&&a.Dead&&b.Dead,"U while powered damages multiple enemies with shockwave");Check(level.powerUps==charges-1,"Repeat shockwave does not consume another charge");Check(power.shockwave.enabled&&power.aura.enabled,"Shockwave and active aura are visible");ScreenCapture.CaptureScreenshot("C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Poder-Caju.png");a=Clone(level.player.transform.position.x+(level.player.spriteRenderer.flipX?-.85f:.85f),5);level.player.onAttackImpact.Invoke();Wait(.2f);break;
    case 8:Check(a.health==3,"Powered melee deals two damage instead of one");UnityEngine.Object.Destroy(a.gameObject);Move(new Vector2(214,.03f));Wait(.6f);break;
    case 9:level.hud.noticePanel.SetActive(false);ScreenCapture.CaptureScreenshot("C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Ninho-de-Cobras.png");Wait(.25f);break;
    case 10:Move(new Vector2(3,.03f));lives=level.lives;level.Respawn();Wait(.15f);break;
    case 11:Check(level.Dying&&level.player.IsDead&&level.player.animator.GetCurrentAnimatorStateInfo(0).IsName("morte"),"Caju enters dedicated death animation");Check(level.lives==lives,"Life remains until death animation ends");Check(!level.player.GetComponent<BoxCollider2D>().enabled,"Death disables player collision and further hits");Wait(.6f);break;
    case 12:Check(Mathf.Abs(Mathf.DeltaAngle(0,level.player.spriteRenderer.transform.localEulerAngles.z))>70,"Caju falls into a prone death pose");level.hud.noticePanel.SetActive(false);ScreenCapture.CaptureScreenshot("C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Caju-Morte.png");Wait(1);break;
    case 13:Check(!level.player.IsDead&&!level.Dying&&level.lives==lives-1&&level.health==5,"Death completes before respawn and consumes exactly one life");Check(level.player.GetComponent<BoxCollider2D>().enabled&&Mathf.Abs(Mathf.DeltaAngle(0,level.player.spriteRenderer.transform.localEulerAngles.z))<1,"Respawn restores collider and upright pose");Move(new Vector2(269,.03f));Wait(.5f);break;
    case 14:Check(level.player.IsGrounded,"Expanded village has solid reachable ground");Move(new Vector2(274.5f,.03f));Wait(.3f);break;
    case 15:Check(level.Finished,"Expanded arrival trigger completes the level");Finish();break;
   }
  }
  catch(Exception e){report.Add("FAIL Exception: "+e);Finish();}
 }
 static void Finish(){EditorApplication.update-=Tick;File.WriteAllLines("Assets/CaatingaLevel/Generated/ExpansionValidation.txt",report);Debug.Log("CAATINGA_EXPANSION_VALIDATION: "+string.Join(" | ",report));EditorApplication.isPlaying=false;}
}
