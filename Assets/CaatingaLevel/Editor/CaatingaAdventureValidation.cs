using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEditor;
using Anjico.Caatinga;
public static class CaatingaAdventureValidation
{
 const string Out="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 static List<string> report;static CaatingaLevel level;static Rigidbody2D body;static int step;static float next;static double deadline;static bool sceneWait;static CaatingaTatu tatu;static CaatingaEnemy ghost;static CaatingaSequence puzzle;static CaatingaTimedBridge bridge;static CaatingaSpirit spirit;static int shots,health,ammo;static CaatingaRockTrap trap;
 [InitializeOnLoadMethod]static void Load(){EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;if(File.Exists("Assets/CaatingaLevel/Editor/AdventureTestRequested.txt")){File.Delete("Assets/CaatingaLevel/Editor/AdventureTestRequested.txt");EditorApplication.delayCall+=Arm;}}
 public static void Arm(){SessionState.SetBool("AdventureTest",true);EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;EditorApplication.isPlaying=true;}
 static void Play(PlayModeStateChange s){if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("AdventureTest",false)){SessionState.SetBool("AdventureTest",false);EditorApplication.delayCall+=Run;}}
 static void Run(){Bind();report=new List<string>();step=0;sceneWait=false;Wait(.5f);EditorApplication.update-=Tick;EditorApplication.update+=Tick;}
 static void Bind(){level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();body=level.player.GetComponent<Rigidbody2D>();spirit=level.GetComponent<CaatingaSpirit>();}
 static void Wait(float seconds){next=Time.time+seconds;}
 static void Check(bool ok,string text){report.Add((ok?"PASS ":"FAIL ")+text);}
 static void Move(float x,float y=.03f){level.player.transform.position=new Vector3(x,y,0);body.velocity=Vector2.zero;Physics2D.SyncTransforms();}
 static CaatingaTrigger Find(CaatingaTrigger.Kind k){return UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==k);}
 static void Touch(CaatingaTrigger t){var b=t.GetComponent<Collider2D>().bounds;Move(b.center.x,b.center.y-.65f);}
 static void FreezeEnemies(){foreach(var e in UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None))e.enabled=false;foreach(var e in UnityEngine.Object.FindObjectsByType<CaatingaTatu>(FindObjectsSortMode.None))e.enabled=false;}
 static void Transition(){sceneWait=true;deadline=EditorApplication.timeSinceStartup+35;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying){EditorApplication.update-=Tick;return;}if(!sceneWait&&Time.time<next)return;
  try{switch(step++){
   case 0:
    Check(UnityEngine.Object.FindObjectsByType<CaatingaTatu>(FindObjectsSortMode.None).Length==2,"Day contains two new tatu-bola enemies");Check(level.hud.spiritLabel&&level.GetComponent<CaatingaSpirit>(),"Potion ability and HUD are bound");Check(GameObject.Find("Ninho • ovos e galhos").GetComponent<SpriteRenderer>().sprite.name=="NinhoOvosMenores","Snake nest uses smaller egg artwork");
    var src=UnityEngine.Object.FindObjectsByType<CaatingaTatu>(FindObjectsSortMode.None).First();tatu=UnityEngine.Object.Instantiate(src);tatu.name="Tatu Test";tatu.transform.position=new Vector3(10,.03f,0);tatu.left=-10;tatu.right=20;Move(5);Wait(.1f);break;
   case 1:Check(tatu.Current==CaatingaTatu.State.Preparing&&tatu.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("preparando"),"Tatu sees Caju and plays curl preparation");health=tatu.health;tatu.ReceberDano(1,Vector2.right);Check(tatu.health==health&&tatu.BlockedHits==1,"Tatu armor blocks attacks while curling");Wait(.75f);break;
   case 2:Check(tatu.Current==CaatingaTatu.State.Rolling&&tatu.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("rolando"),"Tatu switches to rolling attack animation");float initial=tatu.transform.position.x;Check(tatu.Rolls==1&&initial<10,"Rolling attack moves toward Caju");Wait(1.1f);break;
   case 3:Check(tatu.Current==CaatingaTatu.State.Recovering,"Tatu has vulnerable recovery after attack");Move(25);tatu.ReceberDano(1,Vector2.right);Wait(.05f);break;
   case 4:Check(tatu.health==health-1&&tatu.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("dano"),"Tatu damage animation plays in recovery window");Wait(.4f);break;
   case 5:tatu.ReceberDano(99,Vector2.right);Wait(.05f);break;
   case 6:Check(tatu.Current==CaatingaTatu.State.Dead&&!tatu.GetComponent<Collider2D>().enabled&&tatu.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("morte"),"Tatu plays death and disables damage collision");Wait(1.3f);break;
   case 7:Check(!tatu,"Defeated tatu is removed after animation");Touch(Find(CaatingaTrigger.Kind.Finish));Wait(.2f);break;
   case 8:Check(level.Finished&&level.player.animator.GetCurrentAnimatorStateInfo(0).IsName("celebrando"),"Day still celebrates before next chapter");Transition();break;
   case 9:if(SceneManager.GetActiveScene().name!="Caatinga_NoiteDosEncantos"&&EditorApplication.timeSinceStartup<deadline){step--;break;}sceneWait=false;Bind();Wait(.5f);break;
   case 10:
    Check(SceneManager.GetActiveScene().name=="Caatinga_NoiteDosEncantos"&&level.nextScene=="Caatinga_CavernaDoEco","Night leads to new cave chapter");FreezeEnemies();
    foreach(var m in UnityEngine.Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))if(m.GetComponent<TilemapRenderer>().enabled){var tiles=new TileBase[m.GetUsedTilesCount()];m.GetUsedTilesNonAlloc(tiles);Check(tiles.All(t=>t.name.Contains("Caverna")),"Night uses authored dark terrain: "+m.transform.parent.name);}
    Check(UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).Where(e=>e.name.StartsWith("Fantasma")).All(e=>e.spiritualOnly),"All night ghosts require spiritual power");Touch(Find(CaatingaTrigger.Kind.Spirit));Wait(.2f);break;
   case 11:Check(spirit.charges==1,"Blue potion collision adds one spiritual charge");Move(5);var source=UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).First(e=>e.spiritualOnly);ghost=UnityEngine.Object.Instantiate(source);ghost.name="Fantasma Test";ghost.transform.position=new Vector3(8,.2f,0);ghost.left=6;ghost.right=10;ghost.speed=0;ghost.attackRange=.01f;ghost.health=4;ghost.enabled=true;Physics2D.SyncTransforms();ghost.ReceberDano(1,Vector2.right);Check(ghost.health==4&&ghost.BlockedHits==1,"Ordinary damage passes through unblessed ghost");ammo=level.player.stones;spirit.Use();Wait(.5f);break;
   case 12:Check(spirit.Active&&spirit.charges==0&&spirit.Shots==1,"T potion activation consumes one charge and fires special light");Check(ghost.health==2,"Spiritual projectile physically damages ghost");Check(level.player.stones==ammo,"Special weapon consumes no slingshot stones");Check(spirit.aura.enabled&&level.hud.spiritLabel.text.Contains("LUZ ESPIRITUAL"),"Spiritual power has distinct cyan aura and timed HUD");Wait(.4f);break;
   case 13:spirit.Use();Wait(.5f);break;
   case 14:Check(ghost.Dead&&spirit.Shots==2,"Second spiritual ray kills ghost");spirit.End();Check(!spirit.Active,"Spiritual effect can end independently of normal power");puzzle=UnityEngine.Object.FindFirstObjectByType<CaatingaSequence>();puzzle.Press(1);Check(puzzle.Progress==0&&!puzzle.Solved&&puzzle.gate.GetComponent<Collider2D>().enabled,"Incorrect rune keeps gate closed and resets order");puzzle.Press(0);puzzle.Press(2);Check(puzzle.Progress==0,"Wrong second rune resets partial sequence");puzzle.Press(0);puzzle.Press(1);puzzle.Press(2);Wait(.3f);break;
   case 15:Check(puzzle.Solved&&!puzzle.gate.GetComponent<Collider2D>().enabled&&puzzle.gate.position.y>4,"Correct rune order disables solid gate and animates opening");Move(17,.03f);Wait(.7f);break;
   case 16:Check(level.player.IsGrounded,"Night terrain keeps ground collision aligned");Move(17,2.5f);Wait(.6f);break;
   case 17:Check(level.player.IsGrounded,"Authored night thin platform supports landing");level.hud.noticePanel.SetActive(false);ScreenCapture.CaptureScreenshot(Out+"Noite-Terrenos-e-Pocao.png");Wait(.3f);break;
   case 18:spirit.charges=2;Touch(Find(CaatingaTrigger.Kind.Finish));Wait(.2f);break;
   case 19:Check(level.Finished&&level.player.animator.GetCurrentAnimatorStateInfo(0).IsName("celebrando"),"Night celebrates before cave transition");Transition();break;
   case 20:if(SceneManager.GetActiveScene().name!="Caatinga_CavernaDoEco"&&EditorApplication.timeSinceStartup<deadline){step--;break;}sceneWait=false;Bind();Wait(.5f);break;
   case 21:
    Check(SceneManager.GetActiveScene().name=="Caatinga_CavernaDoEco","Campaign automatically loads cave chapter");Check(spirit.charges==2,"Unused spiritual potions carry into cave");Check(level.totalRelics==25&&level.finalGuardian&&level.finalGuardian.GetComponent<CaatingaSonic>(),"Cave has its own stars and sonic guardian");Check(UnityEngine.Object.FindObjectsByType<CaatingaTatu>(FindObjectsSortMode.None).Length==4,"Cave contains four tatu-bola patrols");Check(UnityEngine.Object.FindObjectsByType<CaatingaRockTrap>(FindObjectsSortMode.None).Length==2,"Cave contains two announced rock traps");
    foreach(var par in UnityEngine.Object.FindObjectsByType<CaatingaParallax>(FindObjectsSortMode.None))Check(AssetDatabase.GetAssetPath(par.GetComponentInChildren<SpriteRenderer>().sprite).Contains("Backgrounds/Caverna"),"Cave uses authored parallax layer "+par.name);
    FreezeEnemies();Move(7);Wait(.5f);break;
   case 22:Check(level.player.IsGrounded,"Cave floor supports Caju");Move(17,2.04f);Wait(.6f);break;
   case 23:Check(level.player.IsGrounded,"Cave thin ledge supports Caju");Move(61);Wait(.2f);break;
   case 24:bridge=UnityEngine.Object.FindFirstObjectByType<CaatingaTimedBridge>();Check(bridge.Open&&bridge.planks.All(p=>p.activeSelf),"Stepping on blue plate materializes timed bridge");Move(65,1.32f);Wait(.5f);break;
   case 25:Check(level.player.IsGrounded&&bridge.Open,"Timed bridge carries Caju above spikes");Move(57);Wait(5.4f);break;
   case 26:Check(!bridge.Open&&bridge.planks.All(p=>!p.activeSelf),"Unoccupied bridge retracts after timer");puzzle=UnityEngine.Object.FindFirstObjectByType<CaatingaSequence>();Check(puzzle.order.SequenceEqual(new[]{1,2,0}),"Cave rune order differs from night");puzzle.Press(1);puzzle.Press(2);puzzle.Press(0);Check(puzzle.Solved&&!puzzle.gate.GetComponent<Collider2D>().enabled,"Cave logic gate opens after its own correct order");trap=UnityEngine.Object.FindFirstObjectByType<CaatingaRockTrap>();Move(90);deadline=EditorApplication.timeSinceStartup+8;Wait(.1f);break;
   case 27:if(!trap.warning.enabled&&EditorApplication.timeSinceStartup<deadline){step--;Wait(.1f);break;}Check(trap.warning.enabled&&!trap.rock.GetComponent<Collider2D>().enabled,"Rock trap displays warning before enabling damage");deadline=EditorApplication.timeSinceStartup+8;Wait(.1f);break;
   case 28:if(!trap.Dropping&&EditorApplication.timeSinceStartup<deadline){step--;Wait(.1f);break;}Check(trap.Dropping&&trap.rock.GetComponent<SpriteRenderer>().enabled&&trap.rock.GetComponent<Collider2D>().enabled,"Falling rock is visible whenever its hazard collider is active");Move(197);level.health=5;deadline=EditorApplication.timeSinceStartup+12;Wait(.1f);break;
   case 29:var sonic=level.finalGuardian.GetComponent<CaatingaSonic>();if(sonic.Pulses==0&&EditorApplication.timeSinceStartup<deadline){step--;Wait(.1f);break;}Check(sonic.Pulses>0,"Cave guardian executes announced sonic attack");Move(187,2.55f);Wait(.6f);break;
   case 30:level.hud.noticePanel.SetActive(false);ScreenCapture.CaptureScreenshot(Out+"Caverna-do-Eco.png");Wait(.3f);break;
   case 31:Touch(Find(CaatingaTrigger.Kind.Finish));Wait(.2f);break;
   case 32:Check(!level.Finished&&!level.CanFinish,"Cave exit requires defeating its guardian");Move(208);level.finalGuardian.ReceberDano(99,Vector2.right);Wait(.2f);break;
   case 33:Check(level.CanFinish&&level.finalGuardian.Dead,"Guardian death unlocks cave exit");Touch(Find(CaatingaTrigger.Kind.Finish));Wait(.2f);break;
   case 34:Check(level.Finished&&level.player.animator.GetCurrentAnimatorStateInfo(0).IsName("celebrando"),"Unlocked cave arrival celebrates and ends campaign");Finish();break;
  }}catch(Exception e){report.Add("FAIL Exception: "+e);Finish();}
 }
 static void Finish(){EditorApplication.update-=Tick;File.WriteAllLines(Out+"Validacao-Pocao-Tatu-e-Caverna.txt",report);File.WriteAllLines("Assets/CaatingaLevel/Generated/AdventureValidation.txt",report);Debug.Log("CAATINGA_ADVENTURE_VALIDATION: "+string.Join(" | ",report));EditorApplication.isPlaying=false;}
}
