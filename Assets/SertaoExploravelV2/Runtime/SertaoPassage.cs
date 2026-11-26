using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
namespace SertaoExploravelV2 {
public sealed class SertaoPassage : MonoBehaviour {
 public SertaoMission mission;
 public string destination, destinationLabel;
 public Transform gateGlow;
 public Light gateLight;
 public bool CanEnter{
  get{
   if(!mission||!mission.Complete||!mission.player||mission.player.IsDown||mission.player.InDialogue)return false;
   Vector3 d=mission.player.transform.position-transform.position;
   return Mathf.Abs(d.y)<2.1f&&new Vector2(d.x,d.z).sqrMagnitude<5.76f;
  }
 }
 public bool Loading{get;private set;}
 public string Error {get;private set;}
 void Update(){
  bool open=mission&&mission.Complete;
  if(gateGlow&&gateGlow.gameObject.activeSelf!=open)gateGlow.gameObject.SetActive(open);
  if(gateLight)gateLight.intensity=open?1.3f+Mathf.Sin(Time.time*3)*.18f:0;
  if(!CanEnter||Loading)return;
  var key=Keyboard.current;var pad=Gamepad.current;
  if(key?.eKey.wasPressedThisFrame==true||key?.fKey.wasPressedThisFrame==true||pad?.buttonNorth.wasPressedThisFrame==true)Enter();
 }
 public bool Enter(){
  if(!CanEnter||Loading)return false;
  if(string.IsNullOrWhiteSpace(destination)){Error="A passagem não tem um destino.";return false;}
  Loading=true;
  int index=SceneUtility.GetBuildIndexByScenePath(destination);
  if(index>=0){SceneManager.LoadSceneAsync(index);return true;}
#if UNITY_EDITOR
  UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(destination,new LoadSceneParameters(LoadSceneMode.Single));
  return true;
#else
  Loading=false;Error="A próxima fase não está incluída nesta versão.";return false;
#endif
 }
}
}
