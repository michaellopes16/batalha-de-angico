using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace SertaoExploravelV2.Ecos {
[InitializeOnLoad] public static class EchoWorldSetup {
 const string Root="Assets/SertaoExploravelV2/DoisMundos/";public const string ScenePath="Assets/Angico/Scenes/3D/Prototipos/EcosDoUmbuzeiro.unity";
 static EchoWorldSetup(){EditorApplication.update+=Poll;}
 [MenuItem("Angico/Dois mundos/Criar ou abrir teste")]
 public static void Open(){if(File.Exists(ScenePath)){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);return;}Build();}
 static void Poll(){if(!File.Exists(Root+"Editor/Criar.txt")||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(Root+"Editor/Criar.txt");try{Build();}catch(Exception e){File.WriteAllText(Root+"SetupReport.txt","FAIL "+e);Debug.LogException(e);}}
 static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static void Build(){
  if(File.Exists(ScenePath)&&File.Exists(Root+"SetupReport.txt")&&File.ReadAllText(Root+"SetupReport.txt").StartsWith("PASS")){return;}
  var failed=SceneManager.GetSceneByPath(ScenePath);if(failed.isLoaded)EditorSceneManager.CloseScene(failed,true);
  const string source="Assets/Angico/Scenes/3D/TrilhasDoSertao.unity";
  var previous=SceneManager.GetActiveScene();var day=SceneManager.GetSceneByPath(source);bool opened=!day.isLoaded;
  if(opened)day=EditorSceneManager.OpenScene(source,OpenSceneMode.Additive);
  // Save a native copy: never save or discard the user's original scene edits.
  EditorSceneManager.SaveScene(day,ScenePath,true);if(opened)EditorSceneManager.CloseScene(day,true);
  var scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);
  var player=All<SertaoV2Explorer>(scene).Single();
  foreach(var mission in All<SertaoMission>(scene)){foreach(var marker in mission.markers)if(marker)marker.gameObject.SetActive(false);mission.enabled=false;}
  foreach(var passage in All<SertaoPassage>(scene))passage.gameObject.SetActive(false);
  foreach(var foe in All<SertaoLowPolyEnemy>(scene))foe.gameObject.SetActive(false);
  foreach(var resident in All<SertaoV2NPC>(scene))resident.enabled=false;
  var world=new GameObject("Os Ecos do Umbuzeiro • missão cooperativa entre mundos").AddComponent<EchoWorld>();world.player=player;player.externalRealmSelection=true;
  world.leather=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/CaatingaLevel/Generated/CouroCosturado.png");world.heading=AssetDatabase.LoadAssetAtPath<Font>("Assets/CaatingaLevel/Generated/Sertao.ttf");
  world.sun=All<Light>(scene).FirstOrDefault(l=>l.type==LightType.Directional);
  var clips=AssetDatabase.LoadAllAssetsAtPath("Assets/ComparacaoLowPoly/Models/Starhat.glb").OfType<AnimationClip>().ToArray();
  File.WriteAllLines(Root+"ClipInventory.txt",clips.Select(c=>c.name+" | "+c.length));
  world.knifeClip=CopyClip(clips.First(c=>c.name.StartsWith("_01a1b806")),"Caja_Faca_Original");
  world.slingClip=CopyClip(clips.First(c=>c.name.StartsWith("_01a1b7f2")),"Caja_Baladeira_Original");
  world.deathClip=CopyClip(clips.First(c=>c.name=="Stand_To_Side_Lying"),"Caja_Morte_Original");
  world.stoneMaterial=Mat("Pedra",new Color(.36f,.25f,.15f));world.spiritMaterial=Mat("Luar",new Color(.15f,.85f,1),true);
  var knife=new GameObject("Faca • lâmina e cabo").transform;knife.SetParent(world.transform);world.knife=knife;
  Shape("Lâmina",PrimitiveType.Cube,knife,new Vector3(0,.23f,0),new Vector3(.065f,.33f,.025f),Mat("Aço",new Color(.7f,.77f,.82f)));
  Shape("Cabo",PrimitiveType.Cylinder,knife,Vector3.zero,new Vector3(.06f,.085f,.06f),Mat("Couro",new Color(.22f,.09f,.035f)));
  world.slingshot=SertaoLowPolySetup.Place(scene,world.transform,"Golden_Slingshot",player.spawn,.42f);world.slingshot.name="Baladeira • mão de Cajá";
  var fantasy=new GameObject("Sertão dos ecos • cristais, cogumelos e luzes");world.fantasyScenery=fantasy;
  var realGroup=new GameObject("Acampamentos da Estrela").transform;realGroup.SetParent(world.transform);
  world.water=new Transform[3];world.seals=new Transform[3];var foes=new System.Collections.Generic.List<EchoBandit>();
  var positions=new[]{new Vector3(43,0,38),new Vector3(18,0,9),new Vector3(60,0,11)};var names=new[]{"Raiz","Sol","Lua"};
  Physics.SyncTransforms();
  var banditPath=Directory.GetFiles(Root+"Models","*.fbx").Single().Replace('\\','/');var banditAsset=AssetDatabase.LoadAssetAtPath<GameObject>(banditPath);
  var banditMat=Mat("Bandoleiro",Color.white);banditMat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Path.ChangeExtension(banditPath,".png"));EditorUtility.SetDirty(banditMat);
  var echoMat=Mat("Bandoleiro_Eco",new Color(.5f,.3f,.9f));echoMat.mainTexture=banditMat.mainTexture;EditorUtility.SetDirty(echoMat);
  for(int i=0;i<3;i++){
   var at=Floor(scene,positions[i]);var crate=new GameObject("Carga de água • "+names[i]).transform;crate.SetParent(realGroup);crate.position=at;world.water[i]=crate;
   
   for(int b=0;b<3;b++)Shape("Recipiente de água",PrimitiveType.Cylinder,crate,new Vector3((b-1)*.43f,.42f,0),new Vector3(.35f,.4f,.35f),Mat("Cantil",new Color(.18f,.43f,.55f)));
   Label(crate,"ÁGUA • "+names[i],new Color(1,.83f,.35f));
   var sealPos=Floor(scene,at+new Vector3(3,0,7));var seal=new GameObject("Selo • "+names[i]).transform;seal.SetParent(fantasy.transform);seal.position=sealPos;world.seals[i]=seal;
   var crystal=Shape("Cristal de memória",PrimitiveType.Cube,seal,new Vector3(0,1,0),new Vector3(.65f,1.2f,.65f),world.spiritMaterial);crystal.localRotation=Quaternion.Euler(0,45,30);
   var lamp=seal.gameObject.AddComponent<Light>();lamp.type=LightType.Point;lamp.color=Color.cyan;lamp.range=8;lamp.intensity=3;Label(seal,names[i].ToUpperInvariant(),Color.cyan);
   for(int j=0;j<2;j++)foes.Add(Bandit(scene,realGroup,world,banditAsset,banditMat,Floor(scene,at+new Vector3(j==0?-4:4,0,2)),i,false));
   foes.Add(Bandit(scene,fantasy.transform,world,banditAsset,echoMat,Floor(scene,sealPos+new Vector3(4,0,3)),i,true));
  }
  for(int i=0;i<28;i++){
   var at=Floor(scene,new Vector3(10+(i*17)%65,0,2+(i*13)%53));var stalk=Shape("Cogumelo do sonho",PrimitiveType.Cylinder,fantasy.transform,at+Vector3.up*.6f,new Vector3(.3f,.6f,.3f),Mat("Caule",new Color(.23f,.22f,.48f)));
   Shape("Chapéu luminoso",PrimitiveType.Sphere,stalk,new Vector3(0,1,0),new Vector3(5,.7f,5),Mat("Cogumelo",new Color(.52f,.12f,.69f),true));
  }
  world.well=new GameObject("Poço da vila • entrega e recarga").transform;world.well.SetParent(realGroup);world.well.position=Floor(scene,player.spawn+new Vector3(-3,0,0));Label(world.well,"POÇO • ENTREGA / PEDRAS",Color.white);
  world.enemies=foes.ToArray();world.fantasyScenery.SetActive(false);world.knife.gameObject.SetActive(false);world.slingshot.gameObject.SetActive(false);
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  var settings=EditorBuildSettings.scenes.ToList();if(!settings.Any(s=>s.path==ScenePath)){settings.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=settings.ToArray();}
  File.WriteAllText(Root+"SetupReport.txt","PASS: cena nova salva; 6 bandoleiros reais + 3 ecos; 3 selos, 3 cargas, poço, faca, baladeira, clipes originais e entrada de missão. Cena original preservada.");
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
 }
 static Vector3 Floor(Scene scene,Vector3 at){if(SertaoLowPolySetup.Ground(scene,at,out var p))return p;throw new Exception("Sem piso em "+at);}
 static Material Mat(string name,Color c,bool glow=false){var path=Root+"Models/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=c;m.SetFloat("_Smoothness",.16f);if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*2);}AssetDatabase.CreateAsset(m,path);return m;}
 static Transform Shape(string name,PrimitiveType type,Transform parent,Vector3 p,Vector3 scale,Material m){var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());return g.transform;}
 static void Label(Transform parent,string value,Color color){var g=new GameObject("Placa • "+value);g.transform.SetParent(parent,false);g.transform.localPosition=Vector3.up*2.4f;g.transform.rotation=Quaternion.Euler(35,180,0);var t=g.AddComponent<TextMesh>();t.text=value;t.fontSize=40;t.characterSize=.05f;t.anchor=TextAnchor.MiddleCenter;t.color=color;}
 static EchoBandit Bandit(Scene scene,Transform parent,EchoWorld world,GameObject asset,Material material,Vector3 at,int camp,bool dream){
  var root=new GameObject(dream?"Bandoleiro dos Ecos":"Bandoleiro da Estrela");root.transform.SetParent(parent,false);root.transform.position=at;
  var pivot=new GameObject("Visual").transform;pivot.SetParent(root.transform,false);var model=(GameObject)PrefabUtility.InstantiatePrefab(asset,scene);model.transform.SetParent(pivot,false);
  var rs=model.GetComponentsInChildren<Renderer>();var bounds=rs[0].bounds;foreach(var r in rs)bounds.Encapsulate(r.bounds);float size=1.2f/bounds.size.y;model.transform.localScale*=size;model.transform.position=at-(new Vector3(bounds.center.x,bounds.min.y,bounds.center.z)-at)*size;
  foreach(var r in rs)r.sharedMaterials=r.sharedMaterials.Select(_=>material).ToArray();foreach(var c in model.GetComponentsInChildren<Collider>())c.enabled=false;
  var e=root.AddComponent<EchoBandit>();e.world=world;e.art=pivot;e.camp=camp;e.enchanted=dream;e.maxHealth=dream?2:3;return e;
 }
 static AnimationClip CopyClip(AnimationClip source,string name){var path=Root+"Models/"+name+".anim";var old=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);if(old)return old;var c=Object.Instantiate(source);c.name=name;
  foreach(var b in AnimationUtility.GetCurveBindings(c))if(b.type==typeof(Transform)&&(b.path.EndsWith("/Hips")||b.path=="Hips")&&(b.propertyName.EndsWith("LocalPosition.x")||b.propertyName.EndsWith("LocalPosition.z"))){var curve=AnimationUtility.GetEditorCurve(c,b);AnimationUtility.SetEditorCurve(c,b,AnimationCurve.Constant(0,c.length,curve.keys[0].value));}
  AssetDatabase.CreateAsset(c,path);return c;
 }
}
}
