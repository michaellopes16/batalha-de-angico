using UnityEngine;using UnityEngine.InputSystem;using TMPro;
namespace Anjico.Caatinga {
 public sealed class CaatingaHudOptions:MonoBehaviour {
  public const string HintsKey="Anjico.ShowHints",MuteKey="Anjico.Muted";
  public CaatingaLevel level;public GameObject controls;public UnityEngine.UI.Button pauseButton,hintsButton,soundButton;public TMP_Text pauseText,hintsText,soundText;
  public bool HintsVisible{get;private set;}public bool Muted{get;private set;}
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void SoundPreference(){AudioListener.volume=PlayerPrefs.GetInt(MuteKey,0)==1?0:1;}
  void Awake(){HintsVisible=PlayerPrefs.GetInt(HintsKey,1)!=0;Muted=PlayerPrefs.GetInt(MuteKey,0)!=0;pauseButton.onClick.AddListener(TogglePause);hintsButton.onClick.AddListener(ToggleHints);soundButton.onClick.AddListener(ToggleSound);Apply();}
  void Update(){var k=Keyboard.current;var p=CaatingaControls.Pad;if(!FindFirstObjectByType<Angico.PixelWorld.JourneyInterface>()&&k!=null&&k.f1Key.wasPressedThisFrame||p!=null&&p.selectButton.wasPressedThisFrame)ToggleHints();if(k!=null&&k.f2Key.wasPressedThisFrame||p!=null&&p.rightStickButton.wasPressedThisFrame)ToggleSound();Refresh();}
  public void TogglePause(){if(!level||level.DialogueOpen||level.Finished||level.Dying)return;var e=level.endScreen;if(e.IsOpen){if(e.Current==CaatingaEndScreen.Mode.Pause)e.Resume();}else e.Show(CaatingaEndScreen.Mode.Pause);Refresh();}
  public void ToggleHints(){HintsVisible=!HintsVisible;PlayerPrefs.SetInt(HintsKey,HintsVisible?1:0);PlayerPrefs.Save();Apply();}
  public void ToggleSound(){Muted=!Muted;PlayerPrefs.SetInt(MuteKey,Muted?1:0);PlayerPrefs.Save();Apply();}
  void Apply(){if(controls)controls.SetActive(false);AudioListener.volume=Muted?0:1;Refresh();}
  void Refresh(){bool shared=FindFirstObjectByType<Angico.PixelWorld.JourneyInterface>();if(controls)controls.SetActive(false);hintsButton.gameObject.SetActive(!shared);soundButton.gameObject.SetActive(!shared);bool pad=CaatingaControls.Connected;bool paused=level&&level.endScreen.IsOpen&&level.endScreen.Current==CaatingaEndScreen.Mode.Pause;pauseButton.gameObject.SetActive(level&&!shared);pauseButton.interactable=level&&!level.DialogueOpen&&!level.Finished&&!level.Dying&&(!level.endScreen.IsOpen||paused);pauseText.text=(paused?"VOLTAR":"PAUSA")+"\n"+(pad?"START":"ESC");hintsText.text=(HintsVisible?"ESCONDER DICAS":"MOSTRAR DICAS")+"\n"+(pad?(CaatingaControls.Playstation?"SHARE":"SELECT / VIEW"):"F1");soundText.text=(Muted?"LIGAR SOM":"SILENCIAR SOM")+"\n"+(pad?"R3":"F2");}
 }
}
