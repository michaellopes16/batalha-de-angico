using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using Anjico.Caatinga;
public static class CaatingaResultsValidation {
 const string Marker="Assets/CaatingaLevel/Editor/ResultsValidationRequested.txt",Out="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 static int step,damages,carry;static double next;static CaatingaLevel level;static CaatingaTatu tatu;
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Arm;EditorApplication.update+=Arm;EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;}
 static void Arm(){if(!File.Exists(Marker)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlaying)return;File.Delete(Marker);SessionState.SetBool("ResultsTest",true);File.WriteAllText(Out+"Validacao-Tatu-e-Telas.txt","");EditorApplication.isPlaying=true;}
 static void Changed(PlayModeStateChange s){if(!SessionState.GetBool("ResultsTest",false))return;if(s==PlayModeStateChange.EnteredPlayMode){Application.runInBackground=true;step=0;next=Time.unscaledTime+.5;EditorApplication.update+=Tick;}if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("ResultsTest",false);Time.timeScale=1;}}
 static void Check(bool ok,string text){File.AppendAllLines(Out+"Validacao-Tatu-e-Telas.txt",new[]{(ok?"PASS ":"FAIL ")+text});Debug.Log("RESULTS_VALIDATION: "+(ok?"PASS ":"FAIL ")+text);}
 static void Prepare(){level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();level.hud.noticePanel.SetActive(false);foreach(var e in UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None))e.enabled=false;foreach(var e in UnityEngine.Object.FindObjectsByType<CaatingaSonic>(FindObjectsSortMode.None))e.enabled=false;foreach(var e in UnityEngine.Object.FindObjectsByType<CaatingaRockTrap>(FindObjectsSortMode.None))e.enabled=false;tatu=UnityEngine.Object.FindObjectsByType<CaatingaTatu>(FindObjectsSortMode.None).OrderBy(e=>e.transform.position.x).First();Check(tatu.level==level&&tatu.enabled&&tatu.GetComponent<Collider2D>().enabled,"Actual scene Tatu has active collision and correct level reference: "+SceneManager.GetActiveScene().name);level.player.onDamage.AddListener(()=>damages++);}
 static void Move(float x){level.player.transform.position=new Vector3(x,.03f,0);level.player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;Physics2D.SyncTransforms();}
 static void Vulnerable(){typeof(CaatingaLevel).GetField("invulnerableUntil",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(level,-1f);typeof(CajuController2D).GetField("invulnerableUntil",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(level.player,-1f);}
 static void Arrival(){var a=UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Finish);Move(a.transform.position.x);}
 static void Click(){var b=level.endScreen.primary;UnityEngine.EventSystems.ExecuteEvents.Execute(b.gameObject,new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){button=UnityEngine.EventSystems.PointerEventData.InputButton.Left},UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);}
 static void Tick(){if(!EditorApplication.isPlaying){EditorApplication.update-=Tick;return;}if(Time.unscaledTime<next)return;next=Time.unscaledTime+.3;switch(step++){
 case 0:Prepare();Vulnerable();Move(tatu.transform.position.x);next=Time.unscaledTime+.18;break;
 case 1:Check(level.health==4&&damages>0&&tatu.DamageHits>0,"Existing Day Tatu contact damages moving, enabled Caju");Check(level.player.enabled&&level.player.GetComponent<Rigidbody2D>().bodyType==RigidbodyType2D.Dynamic,"Damage verified with normal player physics");Check(level.hud.healthLabel.text=="80 / 100","Contact damage is visible in HUD");typeof(CaatingaTatu).GetMethod("StateTo",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(tatu,new object[]{CaatingaTatu.State.Walking,0f});Vulnerable();Move(tatu.transform.position.x-3.2f);next=Time.unscaledTime+1.25;break;
 case 2:Check(tatu.Rolls>0&&level.health<4&&tatu.DamageHits>=2,"Existing Day Tatu rolling path hits Caju and triggers another damage reaction");Check(level.health>=2,"Contact respects invulnerability instead of removing health every physics frame");level.lives=1;level.Respawn();next=Time.unscaledTime+2.15;break;
 case 3:Check(level.endScreen.IsOpen&&level.endScreen.Current==CaatingaEndScreen.Mode.GameOver,"Last life completes death animation and opens Game Over");Check(Time.timeScale==0&&level.endScreen.primary.interactable,"Game Over pauses gameplay while buttons remain usable");ScreenCapture.CaptureScreenshot(Out+"Tela-Game-Over.png");next=Time.unscaledTime+.35;break;
 case 4:Click();next=Time.unscaledTime+.8;break;
 case 5:Prepare();Check(level.health==5&&level.lives==3&&!level.endScreen.IsOpen&&Time.timeScale==1,"Game Over button restarts current chapter with health and lives restored");level.coins=77;level.GetComponent<CaatingaSpirit>().charges=2;Arrival();next=Time.unscaledTime+.2;break;
 case 6:Check(level.Finished&&!level.endScreen.IsOpen,"Arrival celebrates before displaying Next Level");next=Time.unscaledTime+level.player.CelebrationDuration+1.4;break;
 case 7:Check(level.endScreen.IsOpen&&level.endScreen.Current==CaatingaEndScreen.Mode.NextLevel&&SceneManager.GetActiveScene().name.Contains("Trilha"),"Day completion waits on Next Level screen without automatic scene skip");Check(level.endScreen.nextTitle.text.Contains("NOITE"),"Next Level names the following night chapter");carry=level.coins;ScreenCapture.CaptureScreenshot(Out+"Tela-Proximo-Nivel.png");next=Time.unscaledTime+.35;break;
 case 8:UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current,new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.Enter));next=Time.unscaledTime+.8;break;
 case 9:UnityEngine.InputSystem.InputSystem.QueueStateEvent(UnityEngine.InputSystem.Keyboard.current,new UnityEngine.InputSystem.LowLevel.KeyboardState());Prepare();Check(SceneManager.GetActiveScene().name.Contains("Noite")&&level.coins==carry&&level.GetComponent<CaatingaSpirit>().charges==2&&Time.timeScale==1,"Next Level button loads night and preserves campaign inventory");Vulnerable();Move(tatu.transform.position.x);next=Time.unscaledTime+.18;break;
 case 10:Check(level.health==4&&tatu.DamageHits>0,"Existing Night Tatu contact damages Caju");Arrival();next=Time.unscaledTime+level.player.CelebrationDuration+1.8;break;
 case 11:Check(level.endScreen.IsOpen&&level.endScreen.nextTitle.text.Contains("CAVERNA"),"Night completion offers cave on Next Level screen");Click();next=Time.unscaledTime+.8;break;
 case 12:Prepare();Check(SceneManager.GetActiveScene().name.Contains("Caverna"),"Next Level button loads cave");Vulnerable();Move(tatu.transform.position.x);next=Time.unscaledTime+.18;break;
 case 13:Check(level.health==4&&tatu.DamageHits>0,"Existing Cave Tatu contact damages Caju");level.finalGuardian.ReceberDanoEspiritual(99,Vector2.right);Arrival();next=Time.unscaledTime+level.player.CelebrationDuration+1.8;break;
 case 14:Check(level.endScreen.IsOpen&&level.endScreen.Current==CaatingaEndScreen.Mode.Victory,"Defeated guardian and cave arrival open Victory screen");Check(level.endScreen.title.text=="VITÓRIA!"&&Time.timeScale==0,"Victory presents final campaign result and pauses the scene");ScreenCapture.CaptureScreenshot(Out+"Tela-Vitoria.png");next=Time.unscaledTime+.35;break;
 case 15:level.endScreen.secondary.onClick.Invoke();next=Time.unscaledTime+.8;break;
 case 16:Prepare();Check(SceneManager.GetActiveScene().name.Contains("Caverna")&&Time.timeScale==1&&!level.endScreen.IsOpen,"Victory secondary button repeats cave with gameplay resumed");level.finalGuardian.ReceberDanoEspiritual(99,Vector2.right);level.Finish();next=Time.unscaledTime+level.player.CelebrationDuration+1.8;break;
 case 17:Click();next=Time.unscaledTime+.8;break;
 case 18:level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();Check(SceneManager.GetActiveScene().name.Contains("Trilha")&&Time.timeScale==1&&!level.endScreen.IsOpen,"Victory replay button returns to first chapter");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;break;
 }}
}


