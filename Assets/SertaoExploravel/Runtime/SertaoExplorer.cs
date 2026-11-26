using UnityEngine;
using UnityEngine.InputSystem;
namespace SertaoExploravel {
[RequireComponent(typeof(CharacterController))]
public class SertaoExplorer : MonoBehaviour {
 public Camera view; float yaw,pitch,vertical; CharacterController cc;
 void Start(){cc=GetComponent<CharacterController>(); yaw=transform.eulerAngles.y; if(!Application.isBatchMode){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}}
 void Update(){
  var k=Keyboard.current;var m=Mouse.current;if(k==null)return;
  if(k.escapeKey.wasPressedThisFrame){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
  if(m!=null&&m.leftButton.wasPressedThisFrame){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
  if(m!=null&&Cursor.lockState==CursorLockMode.Locked){var d=m.delta.ReadValue();yaw+=d.x*.12f;pitch=Mathf.Clamp(pitch-d.y*.12f,-80,80);}
  transform.rotation=Quaternion.Euler(0,yaw,0);view.transform.localRotation=Quaternion.Euler(pitch,0,0);
  float x=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
  float z=(k.wKey.isPressed||k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed||k.downArrowKey.isPressed?1:0);
  if(cc.isGrounded){vertical=-2;if(k.spaceKey.wasPressedThisFrame)vertical=6;}
  vertical-=18*Time.deltaTime;Vector3 dir=Vector3.ClampMagnitude(transform.right*x+transform.forward*z,1);
  cc.Move((dir*(k.leftShiftKey.isPressed?8:4)+Vector3.up*vertical)*Time.deltaTime);
  if(transform.position.y < -10){cc.enabled=false;transform.position=new Vector3(-4,2,39);cc.enabled=true;}
 }
 void OnGUI(){GUI.Box(new Rect(14,14,630,54),"SERTAO • Exploração 3D\nWASD / setas: andar | Mouse: olhar | Shift: correr | Espaço: pular | Esc: cursor");}
}
}
