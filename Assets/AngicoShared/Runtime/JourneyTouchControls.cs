using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using TMPro;
using Anjico.Caatinga;
using SertaoExploravelV2.Ecos;
namespace Angico.PixelWorld {
// A private virtual device uses the same actions as a physical controller.
// It is created only for touch and removed when the scene or controls close.
[DefaultExecutionOrder(-500)] public sealed class JourneyTouchControls:MonoBehaviour {
 Gamepad device; GameObject root; bool visible=true; int world; GamepadState previous; Vector2 move,look; readonly HashSet<GamepadButton> held=new HashSet<GamepadButton>();
 public bool Visible=>visible;
 public void Initialize(RectTransform safe,int destination){
  JourneyInterface.TouchEnabled=true;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;world=destination;device=InputSystem.AddDevice<Gamepad>("AngicoTouch");InputSystem.SetDeviceUsage(device,"AngicoTouch");
  root=JourneyInterface.Rect("Controles por toque",safe,Vector2.zero,Vector2.zero).gameObject;var r=(RectTransform)root.transform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
  Stick("Mover",new Vector2(100,98),false,v=>move=v);
  if(world!=1)Stick(world==0?"Mira":"Câmera",new Vector2(-105,100),true,v=>look=v);
  if(world==0){Action("Baladeira",new Vector2(-265,75),GamepadButton.South);Action("Esquiva",new Vector2(-265,135),GamepadButton.East);Action("Interagir",new Vector2(-385,75),GamepadButton.West);Action("Encanto",new Vector2(-385,135),GamepadButton.North);Action("Cura",new Vector2(245,75),GamepadButton.LeftShoulder,false);Action("Correr",new Vector2(245,135),GamepadButton.RightShoulder,false);Action("Mapa",new Vector2(365,75),GamepadButton.Select,false);}
  else if(world==1){Action("Pular",new Vector2(-95,75),GamepadButton.South);Action("Baladeira",new Vector2(-215,75),GamepadButton.RightTrigger);Action("Ataque",new Vector2(-215,135),GamepadButton.West);Action("Poder",new Vector2(-335,135),GamepadButton.North);Action("Interagir",new Vector2(-335,75),GamepadButton.East);Action("Correr",new Vector2(265,75),GamepadButton.LeftShoulder,false);Action("Dash",new Vector2(265,135),GamepadButton.RightShoulder,false);Action("Poção",new Vector2(385,75),GamepadButton.LeftTrigger,false);}
  else {Action("Faca",new Vector2(-265,75),GamepadButton.West);Action("Baladeira",new Vector2(-265,135),GamepadButton.RightTrigger);Action("Interagir",new Vector2(-385,75),GamepadButton.North);Action("Pular",new Vector2(-385,135),GamepadButton.South);Action("Correr",new Vector2(265,75),GamepadButton.RightShoulder,false);Action("Ecos",new Vector2(265,135),GamepadButton.Select,false);Action("Tutorial",new Vector2(385,75),GamepadButton.LeftShoulder,false);Action("Reiniciar",new Vector2(385,135),GamepadButton.East,false);Action("Mapa",new Vector2(-505,75),GamepadButton.DpadUp);}
 }
 void Stick(string label,Vector2 position,bool right,System.Action<Vector2> changed){var p=JourneyInterface.Panel(label,root.transform,position,new Vector2(144,144));Anchor(p,right);p.GetComponent<Image>().color=new Color(.08f,.12f,.12f,.66f);var knob=JourneyInterface.Panel("Analógico",p.transform,Vector2.zero,new Vector2(55,55));knob.GetComponent<Image>().color=new Color(.88f,.68f,.38f,.83f);var handle=p.AddComponent<TouchStick>();handle.knob=(RectTransform)knob.transform;handle.changed=changed;JourneyInterface.Text(p.transform,label,new Vector2(0,-50),new Vector2(110,25),14);}
 void Action(string label,Vector2 position,GamepadButton value,bool right=true){var p=JourneyInterface.Panel(label,root.transform,position,new Vector2(108,50));Anchor(p,right);var theme=JourneyTheme.Current;if(theme&&theme.leather){JourneyTheme.Apply(p.GetComponent<Image>());}else p.GetComponent<Image>().color=new Color(.08f,.17f,.17f,.85f);JourneyInterface.Text(p.transform,label,Vector2.zero,new Vector2(100,46),17);var press=p.AddComponent<TouchPress>();press.changed=down=>{if(down)held.Add(value);else held.Remove(value);};}
 void Anchor(GameObject g,bool right){var r=(RectTransform)g.transform;r.anchorMin=r.anchorMax=new Vector2(right?1:0,0);}
 bool CanPlay(){if(JourneyInterface.Blocked)return false;if(world==0){var p=FindFirstObjectByType<SertaoPixelWorld>();return p&&p.Playing&&!p.IntroActive;}if(world==1){var p=FindFirstObjectByType<CaatingaLevel>();return p&&p.player&&p.player.enabled&&!p.DialogueOpen&&!p.Finished;}var w=FindFirstObjectByType<EchoWorld>();return w&&w.Started&&!w.Finished;}
 void Update(){
 if(!root||device==null)return;
 bool show=visible&&CanPlay();if(root.activeSelf!=show){root.SetActive(show);ClearInput();}
 var state=new GamepadState{leftStick=show?move:Vector2.zero,rightStick=show?look:Vector2.zero};
 if(show)foreach(var b in held)if((int)b<32)state=state.WithButton(b);
 if(held.Contains(GamepadButton.RightTrigger)&&show)state.rightTrigger=1;
 if(held.Contains(GamepadButton.LeftTrigger)&&show)state.leftTrigger=1;
 if(!state.Equals(previous)){previous=state;InputSystem.QueueStateEvent(device,state);}
 }
 public void Toggle(){visible=!visible;JourneyInterface.TouchEnabled=visible;ClearInput();}
 public void ClearInput(){move=look=Vector2.zero;held.Clear();previous=new GamepadState();if(device!=null&&device.added)InputSystem.QueueStateEvent(device,new GamepadState());}
 void OnApplicationFocus(bool focus){if(!focus)ClearInput();}
 void OnApplicationPause(bool pause){if(pause)ClearInput();}
 void OnDestroy(){ClearInput();if(device!=null&&device.added)InputSystem.RemoveDevice(device);if(root)Destroy(root);}
 public static bool IsVirtual(Gamepad pad)=>pad!=null&&pad.name.StartsWith("AngicoTouch");
}
public sealed class TouchPress:MonoBehaviour,IPointerDownHandler,IPointerUpHandler {
 public System.Action<bool> changed; int pointer=int.MinValue;
 public void OnPointerDown(PointerEventData e){if(pointer!=int.MinValue)return;pointer=e.pointerId;changed?.Invoke(true);}
 public void OnPointerUp(PointerEventData e){if(e.pointerId!=pointer)return;pointer=int.MinValue;changed?.Invoke(false);}
 void OnDisable(){pointer=int.MinValue;changed?.Invoke(false);}
}
public sealed class TouchStick:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler {
 public RectTransform knob;public System.Action<Vector2> changed;int pointer=int.MinValue;
 public void OnPointerDown(PointerEventData e){if(pointer!=int.MinValue)return;pointer=e.pointerId;OnDrag(e);}
 public void OnDrag(PointerEventData e){if(pointer!=e.pointerId)return;RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,e.position,e.pressEventCamera,out var p);var v=Vector2.ClampMagnitude(p/55,1);knob.anchoredPosition=v*40;changed?.Invoke(v);}
 public void OnPointerUp(PointerEventData e){if(pointer!=e.pointerId)return;Reset();}
 void OnDisable(){Reset();}
 void Reset(){pointer=int.MinValue;if(knob)knob.anchoredPosition=Vector2.zero;changed?.Invoke(Vector2.zero);}
}
}
