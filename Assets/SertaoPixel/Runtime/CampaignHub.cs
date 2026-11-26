using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using TMPro;
using Anjico.Caatinga;
namespace Angico.PixelWorld {
public sealed class CampaignHub : MonoBehaviour {
 public const string OpeningScene="Angico_Abertura";public static bool PendingLaunch,ResumePending;public static bool CompleteJourney; public static int Hero; public const string PixelScene="Angico_Mundo1_PixelRPG"; public const string EchoScene="TrilhasDoSertao";
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Install(){SceneManager.sceneLoaded-=Loaded;SceneManager.sceneLoaded+=Loaded;}
 static void Loaded(Scene scene,LoadSceneMode mode){if(scene.name==CaatingaProgress.Opening||scene.name==CaatingaAvatar.SelectionScene){SceneManager.LoadScene(OpeningScene);return;}if(scene.name.StartsWith("Caatinga_") || scene.name==EchoScene || scene.name=="CavernaDoEco" || scene.name=="ChuvaNoSertao" || scene.name=="NoiteDosEncantos")new GameObject("Menu unificado • Angico").AddComponent<CampaignHub>();}
 public static void EnterWorld(int world,int hero,bool resume=false){Hero=hero;CaatingaAvatar.Choose(hero);PlayerPrefs.SetInt("Angico.LastWorld",Mathf.Clamp(world,0,2));PlayerPrefs.SetInt("Angico.JourneyFull",CompleteJourney?1:0);PlayerPrefs.Save();Time.timeScale=1;UnifiedJourney.Enter(world,!resume);if(world==2){var saved=resume?PlayerPrefs.GetString("Angico.EchoScene",EchoScene):EchoScene;SceneManager.LoadScene(saved);return;}if(world==1){if(CompleteJourney&&!resume)CaatingaProgress.ResetAndStart();else SceneManager.LoadScene(CaatingaProgress.Map);}else{PendingLaunch=true;ResumePending=resume;SceneManager.LoadScene(PixelScene);}}

 void Start(){enabled=false;return;}
 void LegacyMenu(){if(!EventSystem.current)new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));var canvas=new GameObject("Mundos • interface",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas.transform.SetParent(transform);canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;canvas.GetComponent<Canvas>().sortingOrder=100;var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);MakeButton(canvas.transform,"Menu principal • F10",new Vector2(0,-12),()=>Return());}

 void Update(){if(Keyboard.current!=null&&Keyboard.current.f10Key.wasPressedThisFrame||Gamepad.current!=null&&Gamepad.current.selectButton.isPressed&&Gamepad.current.startButton.wasPressedThisFrame)Return();}
 public static void Return(){UnifiedJourney.Leave();Time.timeScale=1;SceneManager.LoadScene(OpeningScene);}
 void MakeButton(Transform parent,string label,Vector2 pos,UnityEngine.Events.UnityAction action){var go=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(parent,false);var rt=go.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,1);rt.anchoredPosition=pos;rt.sizeDelta=new Vector2(240,42);go.GetComponent<Image>().color=new Color(.13f,.15f,.12f,.96f);go.GetComponent<Button>().onClick.AddListener(action);var text=new GameObject("Rótulo",typeof(RectTransform),typeof(TextMeshProUGUI));text.transform.SetParent(go.transform,false);var tr=text.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=tr.offsetMax=Vector2.zero;var t=text.GetComponent<TextMeshProUGUI>();t.text=label;t.font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");t.fontSize=19;t.alignment=TextAlignmentOptions.Center;t.color=new Color(1,.86f,.56f);t.raycastTarget=false;}
}
}
