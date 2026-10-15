using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Anjico.Caatinga;
public static class CaatingaPolishValidation
{
 static CaatingaLevel level;static CaatingaEnemy[] enemies;static CaatingaEnemy enemy;static int step,index,hp,coins,powers,lives,emitted;static double next;
 static List<string> report;static Rigidbody2D body;static CaatingaMovingPlatform platform;static Vector2 platformStart,playerStart;static bool oldWallInput;
 [InitializeOnLoadMethod]static void Load(){if(SessionState.GetBool("CaatingaPolishTest",false)){EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;}}
 public static void Arm(){SessionState.SetBool("CaatingaPolishTest",true);EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;EditorApplication.isPlaying=true;}
 static void Play(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool("CaatingaPolishTest",false))return;SessionState.SetBool("CaatingaPolishTest",false);EditorApplication.delayCall+=Run;}
 [MenuItem("Tools/Caatinga/Validar melhoria no Play")]
 public static void Run()
 {
  if(!EditorApplication.isPlaying)return;level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();body=level.player.GetComponent<Rigidbody2D>();enemies=UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None);report=new List<string>();step=0;index=0;
  next=EditorApplication.timeSinceStartup+1;EditorApplication.update-=Tick;EditorApplication.update+=Tick;
 }
 static void Check(bool ok,string name){report.Add((ok?"PASS ":"FAIL ")+name);}
 static void Wait(float seconds){next=EditorApplication.timeSinceStartup+seconds;}
 static void Move(Vector2 p){level.player.transform.position=p;body.velocity=Vector2.zero;Physics2D.SyncTransforms();}
 static float Length(CaatingaEnemy e,string state){return e.GetComponentInChildren<Animator>().runtimeAnimatorController.animationClips.First(c=>c.name==state).length;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying||!level){EditorApplication.update-=Tick;return;}if(EditorApplication.timeSinceStartup<next)return;Wait(.2f);
  try
  {
   switch(step++)
   {
    case 0:
     Check(level.hud&&level.hud.hearts.Length==3&&level.hud.healthFill,"HUD has screen health and three life hearts");
     Check(UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).Count(t=>t.kind==CaatingaTrigger.Kind.Coin)==24,"24 independent coin pickups");
     Check(UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).Count(t=>t.kind==CaatingaTrigger.Kind.Power)==3,"Three collectible power-ups");
     level.player.enabled=false;body.bodyType=RigidbodyType2D.Kinematic;Move(new Vector2(10.5f,.03f));
     enemy=UnityEngine.Object.Instantiate(enemies[index]);enemy.transform.position=new Vector2(9,.03f);enemy.left=8;enemy.right=10;enemy.health=3;hp=level.health;Wait(.12f);break;
    case 1:
     Check(enemy.Attacking&&enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("atacando"),enemies[index].name+" proximity attack animation");
     Check(level.health==hp,"Attack telegraph precedes damage • "+index);Wait(Length(enemy,"atacando")*.65f);break;
    case 2:
     Check(level.health<hp,"Attack applies damage at impact • "+index);enemy.ReceberDano(1,Vector2.right);Wait(.08f);break;
    case 3:
     Check(enemy.AnimationState=="dano"&&enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("dano"),"Hurt animation • "+index);Wait(Mathf.Max(.35f,Length(enemy,"dano"))+.05f);break;
    case 4:
     enemy.ReceberDano(10,Vector2.right);Wait(.07f);break;
    case 5:
     Check(enemy.Dead&&enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("morte"),"Death animation • "+index);Check(!enemy.GetComponent<Collider2D>().enabled,"Dead enemy cannot hit • "+index);Wait(Length(enemy,"morte")+.2f);break;
    case 6:
     Check(!enemy,"Corpse removed after complete death clip • "+index);index++;level.health=5;
     if(index<enemies.Length){step=0;Wait(1.4f);}else{body.bodyType=RigidbodyType2D.Dynamic;level.player.enabled=true;Move(new Vector2(5,.03f));Wait(.5f);}break;
    case 7:
     emitted=level.player.GetComponent<CaatingaDust>().Emitted;level.player.FazerDash();Wait(.12f);break;
    case 8:
     Check(level.player.GetComponent<CaatingaDust>().Emitted>=emitted+15,"Dash emits foot dust burst");
     platform=UnityEngine.Object.FindObjectsByType<CaatingaMovingPlatform>(FindObjectsSortMode.None).First(p=>p.travel.x>0);
     var box=platform.GetComponent<Collider2D>().bounds;Move(new Vector2(box.center.x,box.max.y+.025f));Wait(.5f);break;
    case 9:
     Check(level.player.IsGrounded,"Player lands on moving platform");platformStart=platform.transform.position;playerStart=level.player.transform.position;Wait(.7f);break;
    case 10:
     Check(Vector2.Distance(platform.transform.position,platformStart)>.05f,"Moving platform changes position");
     Check(Mathf.Abs((level.player.transform.position.x-playerStart.x)-(platform.transform.position.x-platformStart.x))<.25f&&level.player.IsGrounded,"Moving platform carries rider");
     oldWallInput=level.player.requireInputTowardWall;level.player.requireInputTowardWall=false;Move(new Vector2(112.2f,4.5f));Wait(.4f);break;
    case 11:
     Check(level.player.IsWallSliding,"Course wall triggers wall slide");level.player.Pular();Wait(.05f);break;
    case 12:
     Check(body.velocity.y>0&&body.velocity.x<0,"Course wall jump pushes away and up");level.player.requireInputTowardWall=oldWallInput;
     coins=level.coins;var c=UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Coin);Move(c.transform.position-Vector3.up*.7f);Wait(.15f);break;
    case 13:
     Check(level.coins>coins,"Coin collision updates count");powers=level.powerUps;var p=UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Power);Move(p.transform.position-Vector3.up*.7f);Wait(.15f);break;
    case 14:
     Check(level.powerUps>powers&&level.player.superpowerCharges==level.powerUps,"Power pickup replenishes charges");lives=level.lives;level.Respawn();Wait(.3f);break;
    case 15:
     Check(level.lives==lives-1&&level.health==5,"Respawn consumes one heart and restores blood");Check(level.hud.coinsLabel.text==level.coins.ToString("000"),"HUD coin counter follows gameplay");
     Check(level.hud.hearts[level.lives].color.a<1,"Lost life dims a heart");Move(new Vector2(3,.03f));level.hud.noticePanel.SetActive(false);Wait(1);break;
    case 16:
     ScreenCapture.CaptureScreenshot("C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Interface-Caatinga.png");Wait(.5f);break;
    default:Finish();break;
   }
  }
  catch(Exception e){report.Add("FAIL Exception: "+e);Finish();}
 }
 static void Finish(){EditorApplication.update-=Tick;File.WriteAllLines("Assets/CaatingaLevel/Generated/PolishValidation.txt",report);Debug.Log("CAATINGA_POLISH_VALIDATION: "+string.Join(" | ",report));EditorApplication.isPlaying=false;}
}
