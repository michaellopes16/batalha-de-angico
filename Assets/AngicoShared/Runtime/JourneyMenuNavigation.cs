using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
namespace Angico.PixelWorld {
[DefaultExecutionOrder(1100)] public sealed class JourneyMenuNavigation:MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Install(){SceneManager.sceneLoaded-=Loaded;SceneManager.sceneLoaded+=Loaded;}
 static void Loaded(Scene scene,LoadSceneMode mode){new GameObject("Navegação • controle e teclado").AddComponent<JourneyMenuNavigation>();}
 float repeatAt,scanAt;Button[] buttons=new Button[0];
 public Button Selected {
  get {var es=EventSystem.current;if(!es)return null;var selected=es.currentSelectedGameObject;return selected?selected.GetComponent<Button>():null;}
 }
 void Update(){
  var es=EventSystem.current;if(!es)return;es.sendNavigationEvents=false;
  if(Time.unscaledTime>=scanAt){scanAt=Time.unscaledTime+.12f;buttons=FindObjectsByType<Button>(FindObjectsSortMode.None).Where(Available).ToArray();
   foreach(var b in buttons)if(!b.GetComponent<JourneyButtonFocus>())b.gameObject.AddComponent<JourneyButtonFocus>();
  }
  var usable=buttons.Where(Available).ToArray();if(usable.Length==0)return;
  var pad=Gamepad.current;var k=Keyboard.current;Vector2 direction=pad!=null?pad.dpad.ReadValue()+pad.leftStick.ReadValue():Vector2.zero;
  if(k!=null){direction.x+=(k.rightArrowKey.isPressed?1:0)-(k.leftArrowKey.isPressed?1:0);direction.y+=(k.upArrowKey.isPressed?1:0)-(k.downArrowKey.isPressed?1:0);}
  var current=Selected;
  if(!current||!usable.Contains(current)){var first=usable.OrderByDescending(Priority).ThenByDescending(b=>b.transform.position.y).ThenBy(b=>b.transform.position.x).First();es.SetSelectedGameObject(first.gameObject);current=Selected;}
  if(!current)return;
  if(direction.sqrMagnitude<.25f)repeatAt=0;
  else if(Time.unscaledTime>=repeatAt){Vector2 from=current.transform.position;var axis=Mathf.Abs(direction.x)>Mathf.Abs(direction.y)?new Vector2(Mathf.Sign(direction.x),0):new Vector2(0,Mathf.Sign(direction.y));
   var next=usable.Where(b=>b!=current).Select(b=>new{button=b,delta=(Vector2)b.transform.position-from}).Where(n=>Vector2.Dot(n.delta,axis)>8).OrderBy(n=>n.delta.magnitude*(1+3*(1-Vector2.Dot(n.delta.normalized,axis)))).FirstOrDefault();
   if(next!=null)es.SetSelectedGameObject(next.button.gameObject);repeatAt=Time.unscaledTime+(repeatAt==0?.32f:.18f);
  }
  var submit=Selected;
  if((pad?.buttonSouth.wasPressedThisFrame==true||k?.enterKey.wasPressedThisFrame==true)&&submit&&submit.IsInteractable())submit.onClick.Invoke();
 }
 static int Priority(Button b)=>(b.GetComponentInParent<Canvas>()?.sortingOrder??0)*100+(b.name=="Continuar"?10:0);
 static bool Available(Button b){if(!b||!b.gameObject.activeInHierarchy||!b.IsInteractable())return false;
  foreach(var group in b.GetComponentsInParent<CanvasGroup>())if(!group.interactable||group.alpha<.01f)return false;
  if(JourneyMetamorphosis.Active)return b.GetComponentInParent<JourneyMetamorphosis>()!=null;
  if(JourneyInterface.Blocked)return b.transform.parent&&b.transform.parent.name=="Conversa";
  var pixel=FindFirstObjectByType<SertaoPixelWorld>();if(pixel&&pixel.Playing&&!pixel.IsPaused&&!pixel.Won)return false;
  var echo=FindFirstObjectByType<SertaoExploravelV2.Ecos.EchoWorld>();if(echo&&echo.Started&&!echo.Finished)return false;
  var platform=FindFirstObjectByType<Anjico.Caatinga.CaatingaLevel>();if(platform&&!platform.Finished&&!platform.DialogueOpen&&!(platform.endScreen&&platform.endScreen.IsOpen))return false;
  for(var p=b.transform;p;p=p.parent)if(p.name=="Ações da jornada"||p.name=="Indicadores • F1")return false;
  return true;
 }
}
public sealed class JourneyButtonFocus:MonoBehaviour {
 Button button;Vector3 rest;Outline ring;TMP_Text[] labels;Color[] labelColors;bool wasSelected;
 void Awake(){button=GetComponent<Button>();rest=transform.localScale;ring=gameObject.AddComponent<Outline>();ring.effectDistance=new Vector2(2,-2);ring.effectColor=JourneyInterface.Gold;ring.enabled=false;labels=GetComponentsInChildren<TMP_Text>();labelColors=labels.Select(t=>t.color).ToArray();var c=button.colors;c.selectedColor=new Color(1,.85f,.47f);c.highlightedColor=c.selectedColor;button.colors=c;}
 void LateUpdate(){bool selected=EventSystem.current&&EventSystem.current.currentSelectedGameObject==gameObject;transform.localScale=Vector3.Lerp(transform.localScale,rest*(selected?1.045f:1),1-Mathf.Exp(-18*Time.unscaledDeltaTime));ring.enabled=selected;
  if(selected!=wasSelected){for(int i=0;i<labels.Length;i++)if(labels[i])labels[i].color=selected?new Color(1,.87f,.52f):labelColors[i];wasSelected=selected;}
 }
 void OnDisable(){transform.localScale=rest;if(ring)ring.enabled=false;}
}
}
