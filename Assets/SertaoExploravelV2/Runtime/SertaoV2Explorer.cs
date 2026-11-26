using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
namespace SertaoExploravelV2 {
[RequireComponent(typeof(CharacterController))]
public class SertaoV2Explorer : MonoBehaviour {
 public ComparacaoLowPoly.PlayerTrial characters;
 public bool externalRealmSelection;
 public float externalSpeedMultiplier=1;
 public bool tutorialLock;
 public bool externalHumanGrounding;
 public bool MariolaSupported=>cc&&cc.enabled&&cc.isGrounded;
 public float MariolaSupportHeight {get;private set;}
 public float AirSpeed=>vertical;
 public void ResetVisualGrounding(){modelSole[0]=modelSole[1]=float.NaN;}
 public void Heal(int amount){if(!IsDown)Health=Mathf.Min(5,Health+amount);}
 public SertaoMission mission;
 public string DialogueText=>conversation;
 public bool NearResident=>nearest;
 public int Health {get;private set;}=5;
 public bool InDialogue=>conversation!=null;
 static bool pumpkinSelected;
 const float HurtSeconds=.56f;
 float immuneUntil,hurtUntil,respawnAt,poisonUntil,curseUntil;
 Vector3 pull;
 float pullUntil;
 public bool IsPoisoned=>Time.time<poisonUntil;
 public bool IsCursed=>Time.time<curseUntil;
 public void AwardMission(int value){Score+=value;}
 public void Poison(){if(IsDown||InDialogue||Time.time<immuneUntil)return;Hit();poisonUntil=Time.time+3;}
 public void Curse(){if(IsDown||InDialogue)return;curseUntil=Time.time+4;Hit();}
 public void Pull(Vector3 center){if(IsDown||InDialogue)return;pull=Vector3.ClampMagnitude(Vector3.ProjectOnPlane(center-transform.position,Vector3.up)*1.4f,4.2f);pullUntil=Time.time+.12f;}
 public Transform lantern;
 Light lanternLight;float lanternStrength;
 public static int Score {get;private set;}
 public int Collected {get;private set;}
 public bool IsHurt=>Time.time<hurtUntil;
 public bool IsDown => respawnAt>0;
 public bool Collect(int value){if(IsDown)return false;Score+=value;Collected++;return true;}
 readonly float[] modelSole = {float.NaN,float.NaN};
 readonly RaycastHit[] groundHits = new RaycastHit[12];
 Mesh soleMesh;
 void OnDestroy(){if(soleMesh)Destroy(soleMesh);}
 public void Hit(){if(tutorialLock||Time.time<immuneUntil||InDialogue||IsDown)return;immuneUntil=Time.time+1.1f;hurtUntil=Time.time+HurtSeconds;if(--Health==0)respawnAt=Time.time+1.45f;}
 void ResetPlayer(){cc.enabled=false;transform.position=spawn;vertical=0;cc.enabled=true;Health=5;hurtUntil=respawnAt=poisonUntil=curseUntil=pullUntil=0;immuneUntil=Time.time+1.5f;}
 public Camera view; public string title; public Vector3 spawn; public float worldWidth=260,worldDepth=200;
 CharacterController cc;SertaoV2NPC[] residents;float yaw,pitch,vertical;string conversation;bool map;SertaoV2NPC nearest;
 void Start(){if(lantern){lanternLight=lantern.GetComponentInChildren<Light>();if(lanternLight)lanternStrength=lanternLight.intensity;}cc=GetComponent<CharacterController>();yaw=transform.eulerAngles.y;residents=FindObjectsByType<SertaoV2NPC>(FindObjectsSortMode.None);Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;if(characters){characters.Select(pumpkinSelected);pitch=13;}}
 void Update(){
  if(Angico.PixelWorld.JourneyInterface.Blocked||!cc || !cc.enabled || !cc.gameObject.activeInHierarchy)return;
  var k=Keyboard.current;var m=Mouse.current;var pad=Gamepad.current;if(k==null&&pad==null)return;
  if(IsDown&&Time.time>=respawnAt)ResetPlayer();
  if(characters&&!IsDown&&!externalRealmSelection){bool select1=k?.digit1Key.wasPressedThisFrame==true,select2=k?.digit2Key.wasPressedThisFrame==true;
   if(select1||select2||k?.tabKey.wasPressedThisFrame==true||pad?.selectButton.wasPressedThisFrame==true){pumpkinSelected=select2||(!select1&&!pumpkinSelected);characters.Select(pumpkinSelected);}
  }
  if((k?.escapeKey.wasPressedThisFrame==true)){conversation=null;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
  if(m!=null&&m.leftButton.wasPressedThisFrame&&!Angico.PixelWorld.JourneyInterface.TouchEnabled&&(UnityEngine.EventSystems.EventSystem.current==null||!UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
  if((k?.mKey.wasPressedThisFrame==true))map=!map;
  string[] scenes={"TrilhasDoSertao","CavernaDoEco","NoiteDosEncantos","ChuvaNoSertao"};var keys=new[]{k?.f1Key,k?.f2Key,k?.f3Key,k?.f4Key};
  for(int i=0;i<4;i++)if(!externalRealmSelection&&keys[i]?.wasPressedThisFrame==true){
   string path="Assets/Angico/Scenes/3D/"+scenes[i]+".unity";
   if(Application.CanStreamedLevelBeLoaded(path)){SceneManager.LoadScene(path);return;}
#if UNITY_EDITOR
   UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path,new LoadSceneParameters(LoadSceneMode.Single));return;
#endif
  }
  nearest=null;float best=3.5f;foreach(var r in residents){if(!r||string.IsNullOrWhiteSpace(r.speech))continue;float d=Vector3.Distance(transform.position,r.transform.position);if(d<best){best=d;nearest=r;}}
  if(!externalRealmSelection&&(!mission||!mission.passage||!mission.passage.CanEnter)&&(k?.eKey.wasPressedThisFrame==true||k?.fKey.wasPressedThisFrame==true||pad?.buttonNorth.wasPressedThisFrame==true))conversation=conversation==null&&nearest?nearest.speech:null;
  if(conversation==null&&m!=null&&!Angico.PixelWorld.JourneyInterface.TouchEnabled&&Cursor.lockState==CursorLockMode.Locked){var delta=m.delta.ReadValue();yaw+=delta.x*.12f;pitch=Mathf.Clamp(pitch-delta.y*.12f,-80,80);}
  transform.rotation=Quaternion.Euler(0,yaw,0);view.transform.localRotation=Quaternion.Euler(pitch,0,0);
  float x=((k?.dKey.isPressed==true)||(k?.rightArrowKey.isPressed==true)?1:0)-((k?.aKey.isPressed==true)||(k?.leftArrowKey.isPressed==true)?1:0),z=((k?.wKey.isPressed==true)||(k?.upArrowKey.isPressed==true)?1:0)-((k?.sKey.isPressed==true)||(k?.downArrowKey.isPressed==true)?1:0);
  if(pad!=null){var stick=pad.leftStick.ReadValue();x+=stick.x;z+=stick.y;var look=pad.rightStick.ReadValue();if(conversation==null){yaw+=look.x*105*Time.deltaTime;pitch=Mathf.Clamp(pitch-look.y*75*Time.deltaTime,-80,80);}}
  if(conversation!=null||IsDown||tutorialLock){x=0;z=0;}

  bool grounded=cc.isGrounded,fast=k?.leftShiftKey.isPressed==true||pad?.rightShoulder.isPressed==true;
  if(grounded){vertical=-2;if((k?.spaceKey.wasPressedThisFrame==true||pad?.buttonSouth.wasPressedThisFrame==true)&&conversation==null&&!IsDown&&!tutorialLock)vertical=6;}

  vertical-=18*Time.deltaTime;
  var dir=Vector3.ClampMagnitude(transform.right*x+transform.forward*z,1);
  var before=transform.position;
  float slowdown=(IsPoisoned?.62f:1)*(IsCursed?.72f:1);
  cc.Move((dir*(fast?9:4.5f)*slowdown*externalSpeedMultiplier+Vector3.up*vertical+(Time.time<pullUntil&&!IsDown?pull:Vector3.zero))*Time.deltaTime);

  if(characters){
   var moved=Vector3.ProjectOnPlane(transform.position-before,Vector3.up);
   if(dir.sqrMagnitude>.02f){var q=Quaternion.LookRotation(dir);var visual=characters.IsPumpkin?characters.sphere:characters.humanoid;visual.rotation=Quaternion.Slerp(visual.rotation,q,Time.deltaTime*16);}
   float speed=moved.magnitude/Mathf.Max(Time.deltaTime,.0001f);   float hurt=Mathf.Clamp01((hurtUntil-Time.time)/HurtSeconds);
   float death=IsDown?Mathf.Clamp01((Time.time-respawnAt+1.45f)/.62f):0;
   characters.Animate(speed,fast,cc.isGrounded,!grounded&&cc.isGrounded,Time.deltaTime,hurt,death,vertical);
   AlignVisualToFloor(speed,hurt==0&&!IsDown);
  }
  if(transform.position.y< -9||Mathf.Abs(transform.position.x)>worldWidth/2+5||Mathf.Abs(transform.position.z)>worldDepth/2+5||k?.rKey.wasPressedThisFrame==true)ResetPlayer();
 }
 void AlignVisualToFloor(float speed,bool neutral){
  bool pumpkin=characters.IsPumpkin;
  if(!pumpkin && externalHumanGrounding){
   characters.transform.localPosition=Vector3.zero;
   var foot=transform.TransformPoint(cc.center-Vector3.up*(cc.height*.5f));
   MariolaSupportHeight=foot.y;
   if(cc.isGrounded){
    int hits=Physics.RaycastNonAlloc(foot+Vector3.up*.25f,Vector3.down,groundHits,.48f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
    float nearest=float.PositiveInfinity;
    for(int i=0;i<hits;i++){
     var hit=groundHits[i];
     if(hit.collider==cc||hit.transform.IsChildOf(transform)||hit.normal.y<.6f||hit.distance>=nearest)continue;
     nearest=hit.distance;
     MariolaSupportHeight=hit.point.y;
    }
   }
   return;
  }
  int index=pumpkin?1:0;
  // Keep the resting Pumpkin on the surface; locomotion still supplies its hops.
  if(pumpkin&&speed<.15f&&cc.isGrounded)characters.roll.localPosition=Vector3.up*.65f;
  if(neutral&&float.IsNaN(modelSole[index])&&cc.isGrounded&&speed<.15f){
   if(!soleMesh)soleMesh=new Mesh();
   var avatar=pumpkin?characters.sphere:characters.humanoid;
   float bottom=float.PositiveInfinity;
   foreach(var skin in avatar.GetComponentsInChildren<SkinnedMeshRenderer>()){
    if(!skin.enabled||!skin.gameObject.activeInHierarchy)continue;
    skin.BakeMesh(soleMesh);
    foreach(var vertex in soleMesh.vertices)
     bottom=Mathf.Min(bottom,characters.transform.InverseTransformPoint(skin.transform.TransformPoint(vertex)).y);
   }
   foreach(var mesh in avatar.GetComponentsInChildren<MeshRenderer>()){
    if(!mesh.enabled||!mesh.gameObject.activeInHierarchy)continue;
    var b=mesh.bounds;bottom=Mathf.Min(bottom,characters.transform.InverseTransformPoint(new Vector3(b.center.x,b.min.y,b.center.z)).y);
   }
   if(!float.IsInfinity(bottom))modelSole[index]=bottom;
  }
  float sole=float.IsNaN(modelSole[index])?0:modelSole[index];
  float floorOffset=0;
  if(cc.isGrounded){
   var foot=transform.TransformPoint(cc.center-Vector3.up*(cc.height*.5f));
   int count=Physics.RaycastNonAlloc(foot+Vector3.up*.32f,Vector3.down,groundHits,.7f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
   float closest=float.PositiveInfinity;
   for(int i=0;i<count;i++){
    var hit=groundHits[i];
    if(hit.collider==cc||hit.transform.IsChildOf(transform)||hit.normal.y<.6f||hit.distance>=closest)continue;
    closest=hit.distance;floorOffset=Mathf.Clamp(hit.point.y-foot.y,-.22f,.18f);
   }
  }
  characters.transform.localPosition=Vector3.up*(floorOffset-sole);
 }
 void LateUpdate(){
  if(!characters||!view)return;
  if(lantern){
   var hand=characters.LanternHand;
   lantern.gameObject.SetActive(hand&&!IsDown);
   if(lanternLight)lanternLight.intensity=IsCursed?.28f+Mathf.PingPong(Time.time*5,.32f):lanternStrength;
   if(hand)lantern.SetPositionAndRotation(hand.position-Vector3.up*.14f,Quaternion.Euler(0,(characters.IsPumpkin?characters.sphere:characters.humanoid).eulerAngles.y,0));
  }
  var focus=transform.position+Vector3.up*(externalRealmSelection?.95f:1.35f);
  var aim=Quaternion.Euler(Mathf.Clamp(pitch,-12,58),yaw,0);
  var back=-(aim*Vector3.forward);
  float distance=5.3f;
  foreach(var hit in Physics.SphereCastAll(focus,.18f,back,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){
   if(hit.distance>.01f&&hit.collider!=cc&&!hit.transform.IsChildOf(transform))distance=Mathf.Min(distance,Mathf.Max(.4f,hit.distance-.1f));
  }
  view.transform.SetPositionAndRotation(focus+back*distance,aim);
 }
 void OnGUI(){if(Angico.PixelWorld.JourneyMetamorphosis.Active)return;
  if(mission)return;
  GUI.Box(new Rect(14,14,790,72),title+"\nWASD: andar | Mouse: olhar | Shift: correr | Espaco: pular | E/F: conversar | R: inicio\nF1: dia | F2: caverna | F3: noite | F4: chuva | M: localização | Esc: cursor");
  if(characters)GUI.Box(new Rect(14,92,680,28),(characters.IsPumpkin?"Pumpkin":"Starhat")+"  •  Vida "+Health+"/5  •  Pontos "+Score+"  •  Coletados "+Collected+"  |  1/2, Tab ou View: trocar");
  if(IsPoisoned||IsCursed)GUI.Box(new Rect(14,129,335,31),IsCursed?"Amaldiçoado • passos lentos e luz fraca":"Envenenado • passos lentos");
  if(conversation!=null){GUI.Box(new Rect(Screen.width/2-310,Screen.height-130,620,110),"");GUI.Label(new Rect(Screen.width/2-292,Screen.height-114,584,64),conversation,new GUIStyle(GUI.skin.label){wordWrap=true,fontSize=18});GUI.Label(new Rect(Screen.width/2-292,Screen.height-48,584,22),"E / F para encerrar");}
  else if(nearest)GUI.Box(new Rect(Screen.width/2-160,Screen.height-64,320,38),"E / F • conversar com morador");
  if(map)GUI.Box(new Rect(Screen.width-280,270,265,66),"Mapa: "+worldWidth+" x "+worldDepth+" m\nPosicao: "+transform.position.x.ToString("0")+", "+transform.position.z.ToString("0"));
 }
}
}

