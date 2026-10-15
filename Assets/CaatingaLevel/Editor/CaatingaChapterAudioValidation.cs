using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEditor;
using UnityEditor.SceneManagement;
using Anjico.Caatinga;
public static class CaatingaChapterAudioValidation {
 const string Marker="Assets/CaatingaLevel/Editor/ChapterAudioValidationRequested.txt",Out="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 static int step;static float next,x;static Gamepad pad;static Keyboard keyboard;static bool ownKeyboard;static CaatingaLevel l;static CaatingaDialogue d;static CaatingaAudio a;static int fx;static string report=Out+"Validacao-Trilhas-Dialogos-Controle.txt";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Arm;EditorApplication.update+=Arm;EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;}
 static void Arm(){if(!File.Exists(Marker)||EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(Marker);File.WriteAllText(report,"Testes no Editor, com joystick virtual do Input System; não substituem teste com hardware físico.\n");SessionState.SetBool("ChapterAudioTest",true);EditorApplication.isPlaying=true;}
 static void Changed(PlayModeStateChange s){if(!SessionState.GetBool("ChapterAudioTest",false))return;if(s==PlayModeStateChange.EnteredPlayMode){Application.runInBackground=true;step=0;next=Time.unscaledTime+1;EditorApplication.update+=Tick;}if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("ChapterAudioTest",false);EditorApplication.update-=Tick;EditorSceneManager.OpenScene(CaatingaNightChapter.Day);}}
 static void Check(bool ok,string text){File.AppendAllText(report,(ok?"PASS ":"FAIL ")+text+"\n");Debug.Log("CHAPTER_AUDIO_TEST: "+(ok?"PASS ":"FAIL ")+text);}
 static void Bind(){l=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();a=l.audio;d=l.GetComponent<CaatingaDialogue>();}
 static void Music(string name){Bind();Check(a.music&&a.music.name==name&&a.musicSource.isPlaying&&a.musicSource.loop,"Trilha em loop na cena "+l.gameObject.scene.name+": "+name);Check(a.attack.name=="Ataque_ArcoSeco"&&a.damage.name=="Dano_Impacto","Efeitos de combate distintos de falas");Check(d&&d.continueButton&&d.speaker&&d.body,"Painel de diálogo nativo, nome e botão configurados");}
 static void Pad(GamepadState state){InputSystem.QueueStateEvent(pad,state);}
 static void Button(GamepadButton button){Pad(new GamepadState().WithButton(button));}
 static void Move(float pos){l.player.transform.position=new Vector3(pos,.03f,0);l.player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;Physics2D.SyncTransforms();}
 static void Tick(){if(!EditorApplication.isPlaying||Time.unscaledTime<next)return;next=Time.unscaledTime+.4f;try{switch(step++){
 case 0:Music("Dia_CaminhosDoSertao");pad=InputSystem.AddDevice<Gamepad>("AnjicoValidationGamepad");keyboard=Keyboard.current;if(keyboard==null){keyboard=InputSystem.AddDevice<Keyboard>();ownKeyboard=true;}fx=a.EffectCount;l.player.onAttackImpact.Invoke();Check(a.EffectCount>fx,"Impacto do ataque reproduz novo efeito");x=l.player.transform.position.x;Pad(new GamepadState{leftStick=new Vector2(1,0)});break;
 case 1:Check(l.player.transform.position.x>x+.1f,"Movimento por analógico do joystick");Pad(new GamepadState());d.Begin(new[]{"CAJU"},new[]{"Teste de conversa."});break;
 case 2:ScreenCapture.CaptureScreenshot(Out+"Dialogo-Teclado-Joystick.png");Check(d.IsOpen&&Time.timeScale==0&&!l.player.enabled&&d.hint.text.Contains("B"),"Diálogo pausa combate e mostra B no controle");Check(l.GetComponent<CaatingaInputHints>().keyLabels[0].text=="ANALÓGICO","HUD muda para comandos de controle");Button(GamepadButton.Start);break;
 case 3:Check(!l.endScreen.IsOpen&&d.IsOpen,"Start não abre pausa sobre uma conversa");Pad(new GamepadState());break;
 case 4:Button(GamepadButton.B);break;
 case 5:Check(!d.IsOpen&&Time.timeScale==1&&l.player.enabled,"B continua diálogo e restaura personagem");InputSystem.RemoveDevice(pad);pad=null;d.Begin(new[]{"CAJU"},new[]{"Teste de teclado."});break;
 case 6:Check(d.hint.text.Contains("F / ENTER"),"Dica de teclado retorna ao desconectar joystick");InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F));break;
 case 7:Check(!d.IsOpen&&Time.timeScale==1,"F continua diálogo no teclado");InputSystem.QueueStateEvent(keyboard,new KeyboardState());SceneManager.LoadScene("Caatinga_NoiteDosEncantos");next=Time.unscaledTime+1;break;
 case 8:Music("Noite_SombrasDaCaatinga");SceneManager.LoadScene("Caatinga_CavernaDoEco");next=Time.unscaledTime+1;break;
 case 9:Music("Caverna_EcosDePedra");SceneManager.LoadScene("Caatinga_FortalezaDoMandacaru");next=Time.unscaledTime+1;break;
 case 10:Music("Fortaleza_MuralhasDoMandacaru");pad=InputSystem.AddDevice<Gamepad>("AnjicoValidationGamepad");Move(8);break;
 case 11:Check(d.IsOpen&&d.speaker.text=="CAJU","Conversa de entrada da fortaleza dispara na fase real");d.Close();Move(113);break;
 case 12:Check(d.IsOpen&&d.speaker.text=="CORONEL DO MANDACARU","Encontro com chefe inicia diálogo identificado");Button(GamepadButton.B);break;
 case 13:Check(d.IsOpen&&d.speaker.text=="CAJU","Diálogo alterna Coronel e Caju");Pad(new GamepadState());break;
 case 14:Button(GamepadButton.B);break;
 case 15:Check(d.IsOpen&&d.speaker.text=="CORONEL DO MANDACARU","Réplica do Coronel visível");Pad(new GamepadState());break;
 case 16:Button(GamepadButton.B);break;
 case 17:Check(!d.IsOpen,"Controle encerra conversa de três falas");Pad(new GamepadState());next=Time.unscaledTime+2;break;
 case 18:Check(a.CurrentTrack=="Boss_DesafioDoCoronel"&&a.musicSource.clip.name=="Boss_DesafioDoCoronel"&&a.musicSource.isPlaying,"Trilha de batalha entra com crossfade na arena real");Check(UnityEngine.Object.FindFirstObjectByType<CaatingaBoss>().hud.activeSelf,"Chefe inicia combate após diálogo");Button(GamepadButton.Start);break;
 case 19:Check(l.endScreen.IsOpen&&Time.timeScale==0,"Start pausa combate com joystick");Pad(new GamepadState());break;
 case 20:Button(GamepadButton.Start);break;
 case 21:Check(!l.endScreen.IsOpen&&Time.timeScale==1&&l.player.enabled&&l.hud.healthFill.GetComponentInParent<Canvas>(true).gameObject.activeSelf,"Start retoma combate com joystick");Pad(new GamepadState());var boss=UnityEngine.Object.FindFirstObjectByType<CaatingaBoss>();boss.enemy.ReceberDanoEspiritual(100,Vector2.right);next=Time.unscaledTime+2;break;
 case 22:Check(a.CurrentTrack=="Fortaleza_MuralhasDoMandacaru"&&a.musicSource.isPlaying,"Derrotar chefe restaura música de exploração");InputSystem.RemoveDevice(pad);if(ownKeyboard)InputSystem.RemoveDevice(keyboard);Debug.Log("CHAPTER_AUDIO_VALIDATION_COMPLETE");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;break;
 }}catch(Exception e){Check(false,"Exceção: "+e);EditorApplication.update-=Tick;if(pad!=null)InputSystem.RemoveDevice(pad);Time.timeScale=1;EditorApplication.isPlaying=false;}}
}


