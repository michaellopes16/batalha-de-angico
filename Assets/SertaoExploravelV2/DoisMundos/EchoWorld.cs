using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
namespace SertaoExploravelV2.Ecos {
[DefaultExecutionOrder(100)] public sealed partial class EchoWorld : MonoBehaviour {
 public string regionName,nextRegion; public Color realmColor=new Color(.36f,.3f,.55f); public SertaoV2Explorer player;public EchoBandit[] enemies;public Transform[] seals,water;public Transform well;public GameObject fantasyScenery;
 public Texture2D leather;public Font heading;public Material stoneMaterial,spiritMaterial;public AnimationClip knifeClip,slingClip,deathClip;
 public Transform knife,slingshot;public float timeLimit=600;public Light sun;
 public Light dreamGlow;UnityEngine.Rendering.AmbientMode ambientMode;
 public bool AttackIsRanged=>currentAttack==slingClip;public float AttackProgress=>Mathf.Clamp01((Time.time-attackStart)/Mathf.Max(.01f,attackLength));
 public bool IsAttacking=>Time.time<attackAt;public bool IsLearning=>player&&player.tutorialLock;
 public bool Fantasy{get;private set;} public bool Running=>started&&!finished;public bool Victory=>won;public int Seals=>sealCount;public int Water=>waterCount;public float Remaining=>remaining;
 public int Ammo{get;private set;}=18;public string Notice=>notice;
 readonly bool[] opened=new bool[4],collected=new bool[4];readonly int[] order={2,0,1};readonly string[] symbols={"Raiz","Sol","Lua","Nascente"};
 int sealCount,waterCount;bool started,finished,won;float remaining,swapAt,attackAt,attackStart,attackLength,meleeAt,shootAt,deathStart=-1,flashUntil,noticeUntil;bool shotSpirit;public float HumanElapsed{get;private set;}public float FantasyElapsed{get;private set;}public bool Started=>started;public bool Finished=>finished;public string OutcomeText=>notice;public int Points=>score;float speedUntil;
 string notice="";AnimationClip currentAttack;Vector3 origin;Color sunColor,ambient,fog;float sunIntensity,fogDensity;bool fogEnabled;Material sky;
 Dictionary<Material,Color> tints=new Dictionary<Material,Color>();GUIStyle text,title,small,button;int score;Vector3 attackDirection;Quaternion modelRest;TextMesh[] labels;AudioSource cues;AudioClip chime;
 public int WaterTotal=>water.Length;public EchoExpedition Expedition=>GetComponent<EchoExpedition>();
 public bool PortalReady=>Expedition&&Expedition.PortalOpen;
 public Transform Target {
  get {if(Fantasy){for(int i=0;i<WaterTotal;i++)if(!opened[i]&&(!Expedition||Expedition.Visible(i)))return seals[i];return null;}for(int i=0;i<WaterTotal;i++)if(opened[i]&&!collected[i]&&(!Expedition||Expedition.Visible(i)))return water[i];return PortalReady?Expedition.portal:waterCount==WaterTotal?well:null;}
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void IsolateTestScene(){var world=Object.FindFirstObjectByType<EchoWorld>();if(!world)return;for(int i=0;i<SceneManager.sceneCount;i++){var scene=SceneManager.GetSceneAt(i);if(scene==world.gameObject.scene||scene.name=="DontDestroyOnLoad")continue;foreach(var root in scene.GetRootGameObjects())root.SetActive(false);}}
 void Start(){
  IsolateTestScene();SceneManager.SetActiveScene(gameObject.scene);
  labels=GetComponentsInChildren<TextMesh>(true);cues=gameObject.AddComponent<AudioSource>();cues.volume=.22f;cues.spatialBlend=0;
  chime=AudioClip.Create("Eco do umbuzeiro",11025,1,44100,false);var notes=new float[11025];for(int i=0;i<notes.Length;i++){float t=i/44100f;notes[i]=Mathf.Sin(2*Mathf.PI*(660+330*t)*t)*Mathf.Sin(Mathf.PI*i/notes.Length)*.4f;}chime.SetData(notes,0);

  foreach(var old in Object.FindObjectsByType<SertaoMission>(FindObjectsSortMode.None))old.enabled=false;
  foreach(var listener in Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None))listener.enabled=listener.gameObject==player.view.gameObject;
  foreach(var camera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))if(camera!=player.view)camera.enabled=false;

  modelRest=player.characters.animationRoot.transform.parent.localRotation;remaining=timeLimit;EchoArrival.Ensure(this);origin=player.transform.position;player.externalRealmSelection=true;player.characters.Select(false);sunColor=sun?sun.color:Color.white;sunIntensity=sun?sun.intensity:1;
  ambientMode=RenderSettings.ambientMode;ambient=RenderSettings.ambientLight;fog=RenderSettings.fogColor;fogEnabled=RenderSettings.fog;fogDensity=RenderSettings.fogDensity;sky=RenderSettings.skybox;
  foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))if(r.gameObject.scene==gameObject.scene&&((r.bounds.size.x>40&&r.bounds.size.z>40)||r.GetComponent<EchoTerrainPart>()))foreach(var m in r.materials)if(m.HasProperty("_BaseColor"))tints[m]=m.color;
  fantasyScenery.SetActive(false);Cursor.lockState=CursorLockMode.None;Cursor.visible=true;player.enabled=false;ShowWeapons(false,false);
 }
 public void Begin(){if(started)return;started=true;player.enabled=true;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;Feedback("O sertão e os Ecos estão ligados. Restaure os elos e traga a água de volta.",0);}
 public void Feedback(string message,int points=0){notice=message;noticeUntil=Time.time+4;score+=points;}
 public bool SwitchRealm(){
  if(!Running||IsLearning||player.IsDown||Time.time<swapAt||Time.time<attackAt)return false;
  Fantasy=!Fantasy;if(cues)cues.PlayOneShot(chime);player.characters.Select(Fantasy);fantasyScenery.SetActive(Fantasy);swapAt=Time.time+1.2f;flashUntil=Time.time+.35f;
  if(sun){sun.color=Fantasy?new Color(.38f,.53f,1):sunColor;sun.intensity=Fantasy?.65f:sunIntensity;}
  RenderSettings.ambientMode=Fantasy?UnityEngine.Rendering.AmbientMode.Flat:ambientMode;RenderSettings.ambientLight=Fantasy?realmColor:ambient;if(dreamGlow)dreamGlow.enabled=Fantasy;RenderSettings.fog=Fantasy||fogEnabled;RenderSettings.fogColor=Fantasy?realmColor*.42f:fog;RenderSettings.fogDensity=Fantasy?.013f:fogDensity;RenderSettings.skybox=Fantasy?null:sky;
  player.view.backgroundColor=Fantasy?new Color(.055f,.035f,.13f):fog;
  foreach(var p in tints)p.Key.color=Fantasy?Color.Lerp(p.Value,realmColor,.65f):p.Value;
  for(int i=0;i<WaterTotal;i++)water[i].gameObject.SetActive(!Fantasy&&!collected[i]&&(!Expedition||Expedition.Visible(i)));well.gameObject.SetActive(!Fantasy);ShowWeapons(false,false);Feedback(Fantasy?"Nos Ecos, restaure os mecanismos para libertar a água.":"No sertão, explore as reservas e afaste seus guardiões.");return true;
 }
 void Update(){
  if(Angico.PixelWorld.JourneyInterface.Blocked||EchoPortalTransition.Active)return;
  var k=Keyboard.current;var p=Gamepad.current;var m=Angico.PixelWorld.JourneyInterface.TouchEnabled?null:Mouse.current;
  if(!started){if(k?.enterKey.wasPressedThisFrame==true||p?.startButton.wasPressedThisFrame==true)Begin();return;}
  if(finished){if(won&&(k?.enterKey.wasPressedThisFrame==true||p?.buttonSouth.wasPressedThisFrame==true)){ContinueCampaign();return;}if(k?.rKey.wasPressedThisFrame==true||p?.startButton.wasPressedThisFrame==true)Restart();return;}
  if(!IsLearning&&!PortalReady){if(Fantasy)FantasyElapsed+=Time.deltaTime;else HumanElapsed+=Time.deltaTime;}player.externalSpeedMultiplier=Time.time<speedUntil?1.25f:1;
  if(!IsLearning&&!PortalReady)remaining=Mathf.Max(0,remaining-Time.deltaTime);if(remaining<=0){End(false,"O último comboio partiu. Tente outra estratégia.");return;}
  if(player.IsDown){deathStart=Time.time;End(false,"Os bandoleiros romperam o elo. A vila precisa de você.");return;}
  if(k?.tabKey.wasPressedThisFrame==true||p?.selectButton.wasPressedThisFrame==true||p?.leftTrigger.wasPressedThisFrame==true)SwitchRealm();
  if(k?.eKey.wasPressedThisFrame==true||p?.buttonNorth.wasPressedThisFrame==true)Interact();
  if(Angico.PixelWorld.JourneyMouse.Allowed&&m?.rightButton.wasPressedThisFrame==true||k?.jKey.wasPressedThisFrame==true||p?.buttonWest.wasPressedThisFrame==true)Attack(false);
  if(Angico.PixelWorld.JourneyMouse.Allowed&&m?.leftButton.wasPressedThisFrame==true||k?.kKey.wasPressedThisFrame==true||p?.rightTrigger.wasPressedThisFrame==true)Attack(true);
  if(player.IsHurt){meleeAt=shootAt=0;attackAt=0;}
  if(meleeAt>0&&Time.time>=meleeAt){meleeAt=0;if(Fantasy)EchoPulse.Create(player.transform.position,spiritMaterial);foreach(var e in enemies){if(!e||!e.Active)continue;var d=e.transform.position-player.transform.position;d.y=0;if(d.magnitude<(Fantasy?3.2f:2.7f)&&Vector3.Dot(d.normalized,attackDirection)>(Fantasy?-1:.15f))e.Damage(Fantasy?1:2);}}
  if(shootAt>0&&Time.time>=shootAt){shootAt=0;Shoot();}
  if(Fantasy)foreach(var s in seals){s.Rotate(0,Time.deltaTime*24,0);}
 }
 public bool Attack(bool ranged){
  if(!Running||IsLearning||player.IsDown||player.IsHurt||!player.GetComponent<CharacterController>().isGrounded||Time.time<attackAt||Time.time<swapAt-.85f)return false;
  if(ranged&&!Fantasy&&Ammo<=0){Feedback("Sem pedras! Recarregue no poço com E / Y.");return false;}
  attackLength=ranged?.8f:.65f;attackAt=Time.time+attackLength;attackStart=Time.time;currentAttack=ranged?slingClip:knifeClip;
  attackDirection=Vector3.ProjectOnPlane((Fantasy?player.characters.sphere:player.characters.humanoid).forward,Vector3.up).normalized;if(attackDirection.sqrMagnitude<.1f)attackDirection=player.transform.forward;
  var visual=Fantasy?player.characters.sphere:player.characters.humanoid;visual.rotation=Quaternion.LookRotation(attackDirection);
  if(ranged){shootAt=Time.time+.33f;shotSpirit=Fantasy;if(!Fantasy)Ammo--;}else meleeAt=Time.time+.22f;return true;
 }
 void Shoot(){
  var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.name=shotSpirit?"Semente de luar":"Pedra da baladeira";Destroy(g.GetComponent<Collider>());g.transform.localScale=Vector3.one*(shotSpirit?.25f:.16f);
  g.GetComponent<Renderer>().sharedMaterial=shotSpirit?spiritMaterial:stoneMaterial;g.transform.position=player.transform.position+Vector3.up*.95f+attackDirection*1.1f;
  var b=g.AddComponent<EchoStone>();b.world=this;b.spirit=shotSpirit;b.velocity=attackDirection*22;
  if(shotSpirit){var l=g.AddComponent<Light>();l.color=Color.cyan;l.range=3;l.intensity=2;}
 }
 public bool SealOpen(int i)=>i>=0&&i<WaterTotal&&opened[i];
 public bool WaterTaken(int i)=>i>=0&&i<WaterTotal&&collected[i];
 public bool UnlockSeal(int i){if(!Running||i<0||i>=WaterTotal||opened[i])return false;opened[i]=true;sealCount++;if(cues)cues.PlayOneShot(chime);var light=seals[i].GetComponentInChildren<Light>();if(light)light.color=Color.green;Feedback("Mecanismo restaurado! Uma carga de água foi liberada no sertão.",80);return true;}
 public void Pickup(int kind){if(!Running)return;if(kind==0){player.Heal(1);Feedback("Poção de cura • +1 vida");}else if(kind==1){speedUntil=Time.time+10;Feedback("Vigor • passos mais rápidos por 10 s");}else if(kind==2){remaining+=20;Feedback("Cristal do tempo • +20 segundos",20);}else if(kind==3){player.Curse();remaining=Mathf.Max(0,remaining-15);Feedback("Maldição • −15 s e passos lentos por 4 s");}else{Ammo=18;Feedback("Bolsa de pedras • baladeira recarregada");}}
 public bool Interact(){
  if(!Running||IsLearning)return false;if(Fantasy)foreach(var board in GetComponentsInChildren<EchoBarrelBoard>(true))if(board.gameObject.activeInHierarchy&&board.InteractNearby())return true;if(Expedition&&Expedition.TryInteract())return true;var at=player.transform.position;
  if(Fantasy&&GetComponent<EchoUpgradeHUD>()){foreach(var puzzle in GetComponentsInChildren<EchoLogicPuzzle>(true))if(puzzle.gameObject.activeInHierarchy&&puzzle.InteractNearby())return true;Feedback("Aproxime-se dos mecanismos luminosos. E / Y interage; Q / B reinicia o tabuleiro.");return false;}
  if(Fantasy){
   for(int i=0;i<WaterTotal;i++)if(Vector3.Distance(at,seals[i].position)<3.2f&&!opened[i]){
    if(i!=order[sealCount]){remaining=Mathf.Max(0,remaining-8);Feedback("O eco se desfaz: a ordem é Lua, Raiz, Sol. −8 segundos.");return false;}
    opened[i]=true;sealCount++;if(cues)cues.PlayOneShot(chime);seals[i].GetComponentInChildren<Light>().color=Color.green;Feedback("Selo "+symbols[i]+" desperto! Uma carga foi liberada no sertão.",80);return true;
   }
  }else{
   for(int i=0;i<WaterTotal;i++)if(!collected[i]&&(!Expedition||Expedition.Visible(i))&&Vector3.Distance(at,water[i].position)<3.2f){
    if(!opened[i]){Feedback("A reserva espera seu elo nos Ecos: "+symbols[i]+".");return false;}
    foreach(var e in enemies)if(e&&!e.enchanted&&!e.Dead&&e.camp==i){Feedback("Os guardas ainda protegem esta carga. Use faca ou baladeira.");return false;}
    collected[i]=true;waterCount++;water[i].gameObject.SetActive(false);remaining+=30;Feedback("Água recuperada! +30 segundos para salvar a vila.",120);return true;
   }
   if(Vector3.Distance(at,well.position)<3.5f){if(waterCount==WaterTotal&&sealCount==WaterTotal){if(Expedition){Expedition.OpenPortal();return true;}End(true,"A água voltou a correr. O reflexo do poço voltou a ligar os dois mundos.");return true;}Ammo=18;Feedback("Pedras recarregadas. Recupere as quatro reservas para abastecer o poço.");return true;}
  }
  Feedback(Fantasy?"Aproxime-se de um selo e use E / Y.":"Procure as cargas sinalizadas ou recarregue no poço.");return false;
 }
 void End(bool victory,string message){finished=true;won=victory;notice=message;noticeUntil=float.PositiveInfinity;player.enabled=false;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;ShowWeapons(false,false);}
 public void ContinueCampaign(){
  if(Expedition){if(!Expedition.PortalOpen||!Expedition.CanTravel)return;}else if(!won)return;
  if(string.IsNullOrEmpty(nextRegion)){Angico.PixelWorld.UnifiedJourney.Finish();return;}
  int index=SceneUtility.GetBuildIndexByScenePath(nextRegion);
  if(index>=0){SceneManager.LoadSceneAsync(index);return;}
#if UNITY_EDITOR
  UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(nextRegion,new LoadSceneParameters(LoadSceneMode.Single));
#endif
 }
 public void Retry()=>Restart();
 void Restart(){var path=gameObject.scene.path;
  if(Application.CanStreamedLevelBeLoaded(path))SceneManager.LoadScene(path);
 #if UNITY_EDITOR
  else UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path,new LoadSceneParameters(LoadSceneMode.Single));
 #endif
 }
 void ShowWeapons(bool a,bool b){if(knife)knife.gameObject.SetActive(a);if(slingshot)slingshot.gameObject.SetActive(b);}
 void LateUpdate(){
  if(labels!=null)foreach(var label in labels)if(label)label.transform.rotation=Quaternion.LookRotation(label.transform.position-player.view.transform.position);
  var c=player.characters;if(Time.time<attackAt&&!player.IsDown)(Fantasy?c.sphere:c.humanoid).rotation=Quaternion.LookRotation(attackDirection);
  if(deathStart>=0&&Fantasy){c.Animate(0,false,true,false,Time.deltaTime,0,Mathf.Clamp01((Time.time-deathStart)/.8f));return;}

  if(deathStart>=0&&!Fantasy&&deathClip){c.animationRoot.transform.parent.localRotation=modelRest;deathClip.SampleAnimation(c.animationRoot,Mathf.Min(deathClip.length-.01f,(Time.time-deathStart)*2.1f));return;}
  if(!Running||Time.time>=attackAt||player.IsDown){ShowWeapons(false,false);return;}
  if(!Fantasy&&currentAttack){c.humanoid.rotation=Quaternion.LookRotation(attackDirection);var legs=AttackLocomotion.Capture(c.animationRoot);currentAttack.SampleAnimation(c.animationRoot,Mathf.Min(currentAttack.length-.01f,(Time.time-attackStart)/attackLength*currentAttack.length));if(currentAttack==slingClip)legs.Restore();var hand=c.LanternHand;ShowWeapons(currentAttack==knifeClip,currentAttack==slingClip);if(hand){if(knife){knife.position=hand.position;knife.rotation=hand.rotation*Quaternion.Euler(0,90,-25);}if(slingshot){slingshot.position=hand.position;slingshot.rotation=hand.rotation;}}}
  else if(Fantasy)c.roll.localScale=Vector3.one*(1+Mathf.Sin((Time.time-attackStart)/attackLength*Mathf.PI)*.13f);
 }
 void OnDestroy(){if(chime)Destroy(chime);}
 void Panel(Rect r){GUI.color=new Color(.16f,.09f,.05f,.96f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;if(leather){float b=9;GUI.DrawTextureWithTexCoords(new Rect(r.x,r.y,r.width,b),leather,new Rect(0,.9f,1,.1f));GUI.DrawTextureWithTexCoords(new Rect(r.x,r.yMax-b,r.width,b),leather,new Rect(0,0,1,.1f));}GUI.color=new Color(.9f,.65f,.3f);GUI.DrawTexture(new Rect(r.x+8,r.y+9,r.width-16,1),Texture2D.whiteTexture);GUI.color=Color.white;}
 void OnGUI(){if(Angico.PixelWorld.JourneyMetamorphosis.Active)return;
  if(GetComponent<EchoUpgradeHUD>())return;
  if(text==null){text=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};text.normal.textColor=new Color(1,.93f,.8f);title=new GUIStyle(text){fontSize=24,font=heading,fontStyle=FontStyle.Bold};small=new GUIStyle(text){fontSize=15};button=new GUIStyle(GUI.skin.button){fontSize=20,padding=new RectOffset(14,14,10,10)};}
  float scale=Mathf.Min(Screen.width/1100f,Screen.height/680f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1100*scale)/2,(Screen.height-680*scale)/2,0),Quaternion.identity,Vector3.one*scale);
  bool pad=Gamepad.current!=null;Panel(new Rect(18,18,275,118));GUI.Label(new Rect(32,30,245,28),Fantasy?"TARECO":"TARECO • SERTÃO",title);GUI.Label(new Rect(32,65,245,55),"Vida "+new string('♥',Mathf.Max(0,player.Health))+"   Pontos "+score+"\n"+(Fantasy?"Sementes de luar ∞":"Pedras "+Ammo+" / 18"),text);
  Panel(new Rect(795,18,287,118));GUI.Label(new Rect(810,30,255,30),"COMBOIO",title);GUI.Label(new Rect(810,65,255,50),Mathf.FloorToInt(remaining/60).ToString("00")+":"+Mathf.FloorToInt(remaining%60).ToString("00")+"  •  Água "+waterCount+"/3\nEcos despertos "+sealCount+"/3",text);
  Panel(new Rect(310,18,468,118));GUI.Label(new Rect(325,31,435,90),Fantasy?(sealCount<3?"Desperte o selo "+symbols[order[sealCount]]+".\nA ordem guardada: Lua → Raiz → Sol.":"Os três selos despertaram. Volte ao sertão para recuperar a água."):(waterCount<3?"Recupere as três cargas de água.\nAbra os lacres nos Ecos e vença os guardas no sertão.":"Leve a água de volta ao poço da vila."),text);
  var target=Target;if(target&&Running){var delta=target.position-player.transform.position;float angle=Vector3.SignedAngle(player.transform.forward,Vector3.ProjectOnPlane(delta,Vector3.up),Vector3.up);GUIUtility.RotateAroundPivot(angle,new Vector2(550,164));GUI.Label(new Rect(535,144,30,35),"▲",title);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1100*scale)/2,(Screen.height-680*scale)/2,0),Quaternion.identity,Vector3.one*scale);GUI.Label(new Rect(490,181,180,25),Mathf.RoundToInt(delta.magnitude)+" m",small);}
  if(Time.time<noticeUntil&&started){Panel(new Rect(710,493,372,100));GUI.Label(new Rect(726,507,340,76),notice,text);}
  Panel(new Rect(18,605,1064,56));GUI.Label(new Rect(32,619,1040,37),pad?"Mover LS • Câmera RS • A Pular • RB Correr • X Faca/pulso • RT Baladeira/semente • Y Interagir • View Trocar mundo":"WASD Mover • Mouse Câmera • Espaço Pular • Shift Correr • J/Mouse1 Faca • K/Mouse2 Baladeira • E Interagir • Tab Trocar mundo",small);
  if(!started||finished){GUI.color=new Color(0,0,0,.74f);GUI.DrawTexture(new Rect(0,0,1100,680),Texture2D.whiteTexture);GUI.color=Color.white;Panel(new Rect(220,155,660,345));GUI.Label(new Rect(250,180,600,45),!started?"OS ECOS DO UMBUZEIRO":won?"DOIS MUNDOS, UMA ESPERANÇA":"O ELO PRECISA DE VOCÊ",title);
   GUI.Label(new Rect(250,239,600,170),!started?"Os Bandoleiros da Estrela levaram a água da vila e prenderam seus lacres no mundo dos sonhos.\n\nVocê precisa recuperar três cargas antes que o comboio parta. Tareco desperta os selos Lua, Raiz e Sol no sertão encantado. Troque de mundo: o que um resolve abre o caminho do outro.\n\nVocê tem dez minutos. Cada carga devolve 30 segundos.":notice,text);
   if(GUI.Button(new Rect(340,435,420,44),!started?(pad?"Start • Começar":"Enter • Começar"):(pad?"Start • Tentar novamente":"R • Tentar novamente"),button)){if(!started)Begin();else Restart();}
  }
  if(Time.time<flashUntil){GUI.color=new Color(.35f,.7f,1,(flashUntil-Time.time)*1.5f);GUI.DrawTexture(new Rect(0,0,1100,680),Texture2D.whiteTexture);GUI.color=Color.white;}
 }
}
}


