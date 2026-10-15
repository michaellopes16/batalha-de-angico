using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEditor;
using UnityEditor.SceneManagement;
using Anjico.Caatinga;
public static class CaatingaPortraitValidation {
 const string Marker="Assets/CaatingaLevel/Editor/PortraitValidationRequested.txt",Out="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 static string Report=>Out+"Validacao-Retratos-e-Ataques.txt";static int step,states;static float next,deadline;static CaatingaLevel l;static CaatingaDialogue d;static CaatingaBoss b;static CaatingaBossTelegraph fx;static Gamepad pad;static Keyboard keyboard;static bool ownKeyboard,waveCaptured;static bool warningsClean=true,wavesClean=true;
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Arm;EditorApplication.update+=Arm;EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;}
 static void Arm(){if(!File.Exists(Marker)||EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(Marker);File.WriteAllText(Report,"Testes em cena real com joystick virtual.\n");SessionState.SetBool("PortraitTests",true);EditorApplication.isPlaying=true;}
 static void Changed(PlayModeStateChange s){if(!SessionState.GetBool("PortraitTests",false))return;if(s==PlayModeStateChange.EnteredPlayMode){Application.runInBackground=true;step=0;next=Time.unscaledTime+1;EditorApplication.update+=Tick;}if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("PortraitTests",false);EditorApplication.update-=Tick;EditorSceneManager.OpenScene(CaatingaNightChapter.Day);}}
 static void Check(bool ok,string text){File.AppendAllText(Report,(ok?"PASS ":"FAIL ")+text+"\n");Debug.Log("PORTRAIT_TEST: "+(ok?"PASS ":"FAIL ")+text);}
 static void Bind(){l=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();d=l.GetComponent<CaatingaDialogue>();}
 static void Face(){Check(d.caju&&d.coronel&&d.caju.name=="RetratoCaju"&&d.coronel.name=="RetratoCoronel","Retratos novos atribuídos em "+l.gameObject.scene.name);Check(d.portrait.rectTransform.sizeDelta.x>=240&&d.portrait.preserveAspect,"Rosto destacado e sem distorção");}
 static void B(){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.B));}
 static void Release(){InputSystem.QueueStateEvent(pad,new GamepadState());}
 static void Tick(){if(!EditorApplication.isPlaying||Time.unscaledTime<next)return;next=Time.unscaledTime+.35f;try{switch(step++){
 case 0:Bind();Face();keyboard=Keyboard.current;if(keyboard==null){keyboard=InputSystem.AddDevice<Keyboard>();ownKeyboard=true;}d.Begin(new[]{"CAJU"},new[]{"As estrelas mostram o caminho. Vou seguir até a fortaleza!"});ScreenCapture.CaptureScreenshot(Out+"Retrato-Caju-no-Jogo.png");break;
 case 1:Check(d.portrait.sprite==d.caju&&d.hint.text.Contains("ENTER"),"Caju tem retrato próprio e dica de teclado");InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F));break;
 case 2:Check(!d.IsOpen&&l.player.enabled&&Time.timeScale==1,"F continua conversa e devolve os controles");InputSystem.QueueStateEvent(keyboard,new KeyboardState());SceneManager.LoadScene("Caatinga_NoiteDosEncantos");next=Time.unscaledTime+1;break;
 case 3:Bind();Face();SceneManager.LoadScene("Caatinga_CavernaDoEco");next=Time.unscaledTime+1;break;
 case 4:Bind();Face();SceneManager.LoadScene("Caatinga_FortalezaDoMandacaru");next=Time.unscaledTime+1;break;
 case 5:Bind();Face();b=UnityEngine.Object.FindFirstObjectByType<CaatingaBoss>();fx=b.GetComponent<CaatingaBossTelegraph>();Check(fx&&fx.marks.Length==12&&fx.attackLabel&&fx.dust,"Avisos discretos, texto de ataque e partículas nativos");pad=InputSystem.AddDevice<Gamepad>("AnjicoPortraitGamepad");l.player.transform.position=new Vector3(8,.03f,0);break;
 case 6:d.Close();l.player.transform.position=new Vector3(113,.03f,0);l.player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;break;
 case 7:Check(d.IsOpen&&d.portrait.sprite==d.coronel&&d.speaker.text.Contains("CORONEL"),"Retrato do Coronel na conversa real da arena");Check(d.hint.text.Contains("B"),"Dica B para continuar com joystick");B();break;
 case 8:Check(d.portrait.sprite==d.caju&&d.speaker.text=="CAJU","Retrato alterna para Caju na resposta");Release();break;
 case 9:B();break;
 case 10:Check(d.portrait.sprite==d.coronel,"Retrato volta ao Coronel na réplica");Release();ScreenCapture.CaptureScreenshot(Out+"Retrato-Coronel-no-Jogo.png");break;
 case 11:B();break;
 case 12:Check(!d.IsOpen&&l.player.enabled,"Joystick encerra diálogo e inicia combate");Release();var nc=new Vector3[4];var bc=new Vector3[4];l.hud.noticePanel.GetComponent<RectTransform>().GetWorldCorners(nc);b.hud.GetComponent<RectTransform>().GetWorldCorners(bc);Check(nc[2].y<bc[0].y,"Avisos não sobrepõem a barra do Coronel");typeof(CaatingaLevel).GetField("invulnerableUntil",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(l,Time.time+60);deadline=Time.unscaledTime+24;states=0;waveCaptured=false;break;
 case 13:
  warningsClean&=!b.warning.enabled&&!b.wave.enabled;
  if(b.Current==CaatingaBoss.State.Warning){wavesClean&=fx.VisibleMarks>0&&fx.attackLabel.text.Length>0;foreach(var m in fx.marks)if(m.enabled)wavesClean&=m.transform.localScale.y<.2f;}
  if(b.Current==CaatingaBoss.State.Wave){if(!waveCaptured&&b.WaveRadius>2){ScreenCapture.CaptureScreenshot(Out+"Coronel-Onda-de-Poeira.png");waveCaptured=true;}states|=1;wavesClean&=fx.leftDust.enabled&&fx.rightDust.enabled;}
  if(b.Current==CaatingaBoss.State.Volley)states|=2;if(b.Current==CaatingaBoss.State.Charge)states|=4;
  if(Time.unscaledTime<deadline){step--;next=Time.unscaledTime+.08f;break;}
  Check(warningsClean,"Faixas antigas ficam desativadas durante todo o confronto");Check(wavesClean,"Avisos no chão, poeira e instruções correspondem ao ataque");Check(states==7,"Onda, disparos e investida mantêm seus efeitos visuais");Check(l.audio.CurrentTrack=="Boss_DesafioDoCoronel","Trilha própria do chefão preservada");b.enemy.ReceberDanoEspiritual(100,Vector2.right);break;
 case 14:Check(!b||b.enemy.Dead,"Derrota do Coronel continua funcionando");if(b)Check(!b.warning.enabled&&!b.wave.enabled&&fx.VisibleMarks==0,"Avisos somem após derrota");InputSystem.RemoveDevice(pad);if(ownKeyboard)InputSystem.RemoveDevice(keyboard);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;Debug.Log("PORTRAIT_TEST_COMPLETE");break;
 }}catch(Exception e){Check(false,e.ToString());if(pad!=null)InputSystem.RemoveDevice(pad);if(ownKeyboard)InputSystem.RemoveDevice(keyboard);EditorApplication.update-=Tick;Time.timeScale=1;EditorApplication.isPlaying=false;}}
}
