using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using Anjico.Caatinga;
public static class CaatingaNightValidation
{
 static CaatingaLevel level;static Rigidbody2D body;static int step,shots,empty;static double next;static List<string> report;static CaatingaEnemy enemy;static int coins,lives,charges,stones;static bool drive;static double transitionDeadline;
 const string Out="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 [InitializeOnLoadMethod]static void Load(){if(File.Exists("Assets/CaatingaLevel/Editor/NightTestRequested.txt")){File.Delete("Assets/CaatingaLevel/Editor/NightTestRequested.txt");EditorApplication.delayCall+=Arm;}if(SessionState.GetBool("NightTest",false)){EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;}}
 public static void Arm(){SessionState.SetBool("NightTest",true);EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;EditorApplication.isPlaying=true;}
 static void Play(PlayModeStateChange s){if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("NightTest",false)){SessionState.SetBool("NightTest",false);EditorApplication.delayCall+=Run;}}
 [MenuItem("Tools/Caatinga/Validar munição e capítulo noturno")]
 static void Run(){if(!EditorApplication.isPlaying)return;level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();body=level.player.GetComponent<Rigidbody2D>();step=0;shots=empty=0;report=new List<string>();Wait(1);EditorApplication.update-=Tick;EditorApplication.update+=Tick;level.player.onRangedShot.AddListener(()=>shots++);level.player.onEmptyShot.AddListener(()=>empty++);}
 static void Wait(float secs){next=EditorApplication.timeSinceStartup+secs;}
 static void Check(bool ok,string text){report.Add((ok?"PASS ":"FAIL ")+text);}
 static void Move(float x,float y=.03f){level.player.transform.position=new Vector3(x,y,0);body.velocity=Vector2.zero;Physics2D.SyncTransforms();}
 static void Touch(CaatingaTrigger t){var b=t.GetComponent<Collider2D>().bounds;Move(b.center.x,b.center.y-.65f);}
 static CaatingaTrigger Trigger(CaatingaTrigger.Kind k){return UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).Where(t=>t.kind==k).OrderBy(t=>t.transform.position.x).First();}
 static CaatingaEnemy Clone(string species)
 {var src=UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).First(e=>e.name.StartsWith(species)&&!e.name.Contains("Clone")&&!e.Dead);var e=UnityEngine.Object.Instantiate(src);e.name=species+" Test Clone";e.transform.position=new Vector3(8,.3f,0);e.left=6;e.right=10;e.speed=0;e.attackCooldown=1;e.health=3;e.attackRange=1.5f;Physics2D.SyncTransforms();return e;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying){EditorApplication.update-=Tick;return;}
  if(drive&&body)body.velocity=new Vector2(4,body.velocity.y);
  if(EditorApplication.timeSinceStartup<next)return;Wait(.25f);
  try{switch(step++){
   case 0:
    Check(level.player.stones==12&&level.player.maxStones==12,"Day starts with 12 / 12 stones");Check(level.hud.ammoLabel&&level.hud.ammoLabel.text.Contains("12 / 12"),"HUD displays ammunition");Check(UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).Count(t=>t.kind==CaatingaTrigger.Kind.Ammo)==10,"Ten day stone bags placed");
    Move(5);level.player.stones=2;level.player.DispararBaladeira();Wait(2);break;
   case 1:Check(shots==1&&level.player.stones==1,"One released shot consumes exactly one stone");level.player.DispararBaladeira();Wait(2);break;
   case 2:Check(shots==2&&level.player.stones==0,"Last stone can be fired");level.player.DispararBaladeira();Wait(1);break;
   case 3:Check(shots==2&&empty==1&&level.player.stones==0,"Empty bag prevents projectile and reports reload hint");Touch(Trigger(CaatingaTrigger.Kind.Ammo));Wait(.3f);break;
   case 4:Check(level.player.stones==6,"Stone pickup replenishes six stones");Check(UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).Count(t=>t.kind==CaatingaTrigger.Kind.Ammo)==9,"Collected stone bag is consumed once");Move(5);level.player.stones=11;Touch(Trigger(CaatingaTrigger.Kind.Ammo));Wait(.3f);break;
   case 5:Check(level.player.stones==12,"Refill clamps to capacity");Move(5);Touch(Trigger(CaatingaTrigger.Kind.Ammo));Wait(.3f);break;
   case 6:Check(UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).Count(t=>t.kind==CaatingaTrigger.Kind.Ammo)==8,"Full ammunition does not waste another bag");level.player.stones=0;Touch(Trigger(CaatingaTrigger.Kind.Checkpoint));Wait(.3f);break;
   case 7:Check(level.player.stones==12&&level.health==5,"Checkpoint restores health and all ammunition");level.coins=37;level.lives=2;level.powerUps=3;level.player.stones=7;coins=37;lives=2;charges=3;stones=7;Camera.main.transform.position=new Vector3(270,3.4f,-10);Touch(Trigger(CaatingaTrigger.Kind.Finish));Wait(.5f);break;
   case 8:Check(level.Finished&&!level.player.enabled&&level.player.animator.GetCurrentAnimatorStateInfo(0).IsName("celebrando"),"Actual finish trigger plays Caju celebration");Check(SceneManager.GetActiveScene().name=="Caatinga_TrilhaDoAnjico","Celebration happens before scene transition");ScreenCapture.CaptureScreenshot(Out+"Caju-Celebracao.png");transitionDeadline=EditorApplication.timeSinceStartup+30;Wait(.5f);break;
   case 9:
    if(SceneManager.GetActiveScene().name!="Caatinga_NoiteDosEncantos"&&EditorApplication.timeSinceStartup<transitionDeadline){step--;Wait(.3f);break;}
    level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();body=level.player.GetComponent<Rigidbody2D>();Check(SceneManager.GetActiveScene().name=="Caatinga_NoiteDosEncantos","Celebration automatically loads night chapter");Check(level.coins==coins&&level.lives==lives&&level.powerUps==charges&&level.player.stones==stones,"Coins lives powers and stones carry into night");Check(level.health==5&&!level.Finished&&level.player.enabled,"Night starts healthy with active controls");Check(level.totalRelics==24,"Night has its own 24-star objective");Check(UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).Count(e=>e.name.StartsWith("Fantasma"))==3,"Night contains three ghosts");Check(UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).Count(e=>e.name.StartsWith("Morcego"))==4,"Night contains four flying bats");Check(UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).Count(e=>e.flying)==7,"Ghosts and bats use aerial pursuit");Check(UnityEngine.Object.FindObjectsByType<CaatingaParallax>(FindObjectsSortMode.None).Length==3,"Three night parallax layers");
    foreach(var par in UnityEngine.Object.FindObjectsByType<CaatingaParallax>(FindObjectsSortMode.None))Check(UnityEditor.AssetDatabase.GetAssetPath(par.GetComponentInChildren<SpriteRenderer>().sprite).Contains("Noturna"),"Night artwork bound: "+par.name);
    Move(7);Wait(.5f);break;
   case 10:Check(level.player.IsGrounded,"Night start has solid reachable ground");Move(17,1.84f);Wait(.6f);break;
   case 11:Check(level.player.IsGrounded,"First night reward platform supports landing");Move(128.5f,8.3f);Wait(.8f);break;
   case 12:
    Check(level.player.IsGrounded,"Optional night tower reward platform supports landing");var cam=Camera.main;float top=cam.transform.position.y+cam.orthographicSize,bottom=cam.transform.position.y-cam.orthographicSize;foreach(var par in UnityEngine.Object.FindObjectsByType<CaatingaParallax>(FindObjectsSortMode.None)){var b=par.GetComponentInChildren<SpriteRenderer>().bounds;Check(b.max.y>=top&&b.min.y<=bottom,"Night sky covers high camera: "+par.name);}
    level.hud.noticePanel.SetActive(false);ScreenCapture.CaptureScreenshot(Out+"Noite-Torre-Lunar.png");Wait(.3f);break;
   case 13:Move(119,.03f);level.player.enabled=false;drive=true;Wait(2.8f);break;
   case 14:Check(level.player.transform.position.x>129,"Lower night route passes beneath both walls without invisible barrier");drive=false;level.player.enabled=true;Move(7);enemy=Clone("Morcego");Wait(.15f);break;
   case 15:Check(enemy.AttackCount>0&&enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("atacando"),"Bat plays attack animation near Caju");enemy.ReceberDano(1,Vector2.right);Wait(.1f);break;
   case 16:Check(enemy.health==2&&enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("dano"),"Bat plays damage animation");Wait(.5f);break;
   case 17:enemy.ReceberDano(10,Vector2.right);Wait(.1f);break;
   case 18:Check(enemy.Dead&&!enemy.GetComponent<Collider2D>().enabled&&enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("morte"),"Bat plays death animation and stops collision");Wait(2);break;
   case 19:Check(!enemy,"Bat is removed after death animation");Move(7);enemy=Clone("Fantasma");Wait(.15f);break;
   case 20:Check(enemy.AttackCount>0&&enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("atacando"),"Ghost plays attack animation near Caju");enemy.ReceberDano(1,Vector2.right);Wait(.1f);break;
   case 21:Check(enemy.health==2&&enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("dano"),"Ghost plays damage animation");Wait(.5f);break;
   case 22:enemy.ReceberDano(10,Vector2.right);Wait(.1f);break;
   case 23:Check(enemy.Dead&&!enemy.GetComponent<Collider2D>().enabled&&enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("morte"),"Ghost plays death animation and stops collision");Wait(2);break;
   case 24:Check(!enemy,"Ghost is removed after death animation");Move(24,2.5f);level.player.enabled=false;body.bodyType=RigidbodyType2D.Kinematic;level.hud.noticePanel.SetActive(false);Wait(.6f);break;
   case 25:ScreenCapture.CaptureScreenshot(Out+"Noite-dos-Encantos.png");Wait(.3f);break;
   case 26:level.player.enabled=true;body.bodyType=RigidbodyType2D.Dynamic;Touch(Trigger(CaatingaTrigger.Kind.Finish));Wait(.2f);break;
   case 27:Check(level.Finished&&level.player.animator.GetCurrentAnimatorStateInfo(0).IsName("celebrando"),"Night arrival also plays celebration");Wait(level.player.CelebrationDuration+1.7f);break;
   case 28:Check(SceneManager.GetActiveScene().name=="Caatinga_NoiteDosEncantos"&&level.Finished&&level.hud.notice.text.Contains("AVENTURA CONCLUÍDA"),"Second chapter ends campaign without looping or reloading");Finish();break;
  }}catch(Exception e){report.Add("FAIL Exception "+e);Finish();}
 }
 static void Finish(){EditorApplication.update-=Tick;File.WriteAllLines(Out+"Validacao-Municao-e-Noite.txt",report);File.WriteAllLines("Assets/CaatingaLevel/Generated/NightValidation.txt",report);Debug.Log("CAATINGA_NIGHT_VALIDATION: "+string.Join(" | ",report));EditorApplication.isPlaying=false;}
}
