using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace SertaoExploravelV2 {
[Serializable] public class V2Point {public string name;public float x,y,z;public Vector3 Position=>new Vector3(x,y,z);}
[Serializable] public class V2NPC {public string name,kind,dialog;public float x,y,z,patrol;public bool flying;}
[Serializable] public class V2Light {public float x,y,z,range,intensity;public bool blue;}
[Serializable] public class V2World {public string id;public int width,depth,triangles,meshes;public bool rain;public V2Point spawn;public V2Point[] landmarks;public V2NPC[] npcs;public V2Light[] lights;}
public static class SertaoV2Builder {
 const string Root="Assets/SertaoExploravelV2/";
 static readonly string[] Names={"TrilhasDoSertao","CavernaDoEco","NoiteDosEncantos","ChuvaNoSertao"};
 [MenuItem("Tools/Sertao Exploravel V2/Criar as quatro cenas")]
 public static void BuildAll(){
  if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  string[] existing=Names.Select(n=>"Assets/Angico/Scenes/3D/"+n+".unity").Where(File.Exists).ToArray();
  if(!Application.isBatchMode&&existing.Length>0&&!EditorUtility.DisplayDialog("Recriar cenas V2","O comando reconstrói apenas as quatro cenas V2. Salve copias das cenas que voce editou antes de continuar.","Recriar","Cancelar"))return;
  Directory.CreateDirectory("Assets/Angico/Scenes/3D");Directory.CreateDirectory(Root+"Materials");AssetDatabase.Refresh();var audit=new List<string>();
  foreach(string id in Names)Build(id,audit);
  var ours=Names.Select(n=>"Assets/Angico/Scenes/3D/"+n+".unity").ToArray();EditorBuildSettings.scenes=EditorBuildSettings.scenes.Where(s=>!ours.Contains(s.path)).Concat(ours.Select(p=>new EditorBuildSettingsScene(p,true))).ToArray();
  AssetDatabase.SaveAssets();File.WriteAllLines(Root+"UnityValidation.txt",audit);EditorSceneManager.OpenScene(ours[0]);Debug.Log("SERTAO_V2_READY: "+string.Join("; ",audit));
 }
 static void Build(string id,List<string> audit){
  string folder=Root+"Models/"+id+"/";var data=JsonUtility.FromJson<V2World>(File.ReadAllText(folder+id+".json"));string model=folder+id+".fbx";
  var importer=(ModelImporter)AssetImporter.GetAtPath(model);if(importer==null)throw new Exception("Importador ausente: "+model);
  importer.isReadable=true;importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;importer.SaveAndReimport();
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var source=AssetDatabase.LoadAssetAtPath<GameObject>(model);if(!source)throw new Exception("Modelo ausente: "+model);
  var world=(GameObject)PrefabUtility.InstantiatePrefab(source);PrefabUtility.UnpackPrefabInstance(world,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);world.name=id+" • Mundo editavel";
  var materials=new Dictionary<string,Material>();var renderers=world.GetComponentsInChildren<MeshRenderer>();
  foreach(var r in renderers){var slots=r.sharedMaterials;
   for(int i=0;i<slots.Length;i++){var old=slots[i];if(!old)continue;string n=old.name;
    if(!materials.TryGetValue(n,out var material)){
     string p=Root+"Materials/"+id+"_"+n+".mat";material=AssetDatabase.LoadAssetAtPath<Material>(p);
     if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(material,p);}
     material.color=old.HasProperty("_Color")?old.color:Color.gray;material.SetFloat("_Smoothness",id=="ChuvaNoSertao"?.38f:.06f);material.SetFloat("_Cull",0);
     if(n.StartsWith("Luz")||n.StartsWith("Lua")){material.EnableKeyword("_EMISSION");material.SetColor("_EmissionColor",material.color*2);}
     materials[n]=material;
    }slots[i]=material;
   }r.sharedMaterials=slots;
   if(r.name.StartsWith("COL_")){var collider=r.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=r.GetComponent<MeshFilter>().sharedMesh;}
   if(!r.name.StartsWith("NPC_"))GameObjectUtility.SetStaticEditorFlags(r.gameObject,StaticEditorFlags.BatchingStatic|StaticEditorFlags.OccluderStatic|StaticEditorFlags.OccludeeStatic);
  }
  var residents=new GameObject("Moradores e fauna");int found=0;
  foreach(var def in data.npcs){var visual=renderers.FirstOrDefault(r=>r.name==def.name);if(!visual)throw new Exception("NPC ausente "+def.name);
   var actor=new GameObject(def.name);actor.transform.SetParent(residents.transform);actor.transform.position=visual.transform.position;visual.transform.SetParent(actor.transform,true);
   actor.layer=2;foreach(var t in actor.GetComponentsInChildren<Transform>())t.gameObject.layer=2;
   var behavior=actor.AddComponent<SertaoV2NPC>();behavior.species=def.kind;behavior.speech=def.dialog;behavior.patrol=def.patrol;behavior.flying=def.flying;
   if(!def.flying){var col=actor.AddComponent<CapsuleCollider>();col.height=def.kind=="Morador"?1.9f:1;col.radius=.32f;col.center=Vector3.up*col.height/2;}
   found++;
  }
  bool cave=id=="CavernaDoEco",night=id=="NoiteDosEncantos",rain=data.rain;
  if(!cave){var sun=new GameObject(night?"Luar":"Sol").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=night?.45f:rain?1.1f:2.2f;sun.color=night?new Color(.38f,.51f,1):rain?new Color(.78f,.86f,1):new Color(1,.87f,.70f);sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(42,-35,0);RenderSettings.sun=sun;}
  RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=cave?new Color(.09f,.06f,.12f):night?new Color(.10f,.15f,.28f):rain?new Color(.33f,.38f,.43f):new Color(.61f,.70f,.78f);RenderSettings.ambientEquatorColor=RenderSettings.ambientSkyColor*.6f;RenderSettings.ambientGroundColor=RenderSettings.ambientSkyColor*.3f;
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=cave?new Color(.07f,.045f,.09f):night?new Color(.035f,.065f,.14f):rain?new Color(.33f,.38f,.43f):new Color(.7f,.67f,.56f);RenderSettings.fogStartDistance=cave?35:night?50:rain?65:140;RenderSettings.fogEndDistance=cave?95:night?170:rain?190:340;
  var lights=new GameObject("Luzes do ambiente");foreach(var def in data.lights){var l=new GameObject(def.blue?"Luz espiritual":"Lampiao").AddComponent<Light>();l.transform.SetParent(lights.transform);l.transform.position=new Vector3(def.x,def.y,def.z);l.type=LightType.Point;l.range=def.range;l.intensity=def.intensity;l.color=def.blue?new Color(.25f,.6f,1):new Color(1,.48f,.15f);l.shadows=LightShadows.None;}
  var player=new GameObject("Explorador de teste");player.transform.position=data.spawn.Position;player.transform.rotation=Quaternion.Euler(0,180,0);var cc=player.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.3f;cc.center=Vector3.up*.9f;cc.stepOffset=.4f;cc.slopeLimit=48;
  var cam=new GameObject("Main Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.SetParent(player.transform,false);cam.transform.localPosition=Vector3.up*1.6f;cam.fieldOfView=68;cam.farClipPlane=500;cam.backgroundColor=RenderSettings.fogColor;cam.clearFlags=CameraClearFlags.SolidColor;cam.gameObject.AddComponent<AudioListener>();
  cam.GetUniversalAdditionalCameraData().SetRenderer(RendererIndex());
  var explorer=player.AddComponent<SertaoV2Explorer>();explorer.view=cam;explorer.title=id;explorer.spawn=data.spawn.Position;explorer.worldWidth=data.width;explorer.worldDepth=data.depth;
  if(cave||night){var lamp=new GameObject("Lampiao do explorador").AddComponent<Light>();lamp.transform.SetParent(cam.transform,false);lamp.type=LightType.Point;lamp.intensity=1.5f;lamp.range=12;lamp.color=new Color(1,.70f,.38f);}
  if(rain)CreateRain(player.transform);
  string ambience=cave?"Caverna_EcosDePedra":night?"Noite_SombrasDaCaatinga":rain?"Ambiente_Chuva":"Dia_CaminhosDoSertao";
  var clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/CaatingaLevel/Audio/"+ambience+".wav");if(clip){var audio=player.AddComponent<AudioSource>();audio.clip=clip;audio.loop=true;audio.volume=.25f;audio.playOnAwake=true;}
  var markers=new GameObject("Pontos de exploracao");foreach(var point in data.landmarks){var g=new GameObject(point.name);g.transform.SetParent(markers.transform);g.transform.position=point.Position;}
  if(cave)SertaoCaveRepair.Apply(scene);
  Physics.SyncTransforms();if(!Physics.Raycast(data.spawn.Position+Vector3.up*2,Vector3.down,20,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))throw new Exception("Sem solo no inicio de "+id);
  EditorSceneManager.SaveScene(scene,"Assets/Angico/Scenes/3D/"+id+".unity");audit.Add("PASS "+id+": "+data.width+"x"+data.depth+"m; "+found+" NPCs; "+world.GetComponentsInChildren<MeshCollider>().Length+" colisores; solo no inicio validado. Play Mode ainda nao validado por este comando.");
 }
 static int RendererIndex(){
  var rp=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;if(!rp)throw new Exception("Este projeto precisa de URP para as cenas de teste.");
  var serialized=new SerializedObject(rp);var list=serialized.FindProperty("m_RendererDataList");for(int i=0;i<list.arraySize;i++){var renderer=list.GetArrayElementAtIndex(i).objectReferenceValue;if(renderer is UniversalRendererData)return i;}
  throw new Exception("Adicione um Universal Renderer 3D a lista de renderers URP antes de criar as cenas.");
 }
 static void CreateRain(Transform target){
  var g=new GameObject("Chuva em movimento");g.transform.position=target.position+Vector3.up*17;var follow=g.AddComponent<SertaoV2Rain>();follow.target=target;var ps=g.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
  var main=ps.main;main.loop=true;main.startLifetime=1.8f;main.startSpeed=0;main.startSize=.025f;main.maxParticles=2600;main.startColor=new Color(.65f,.78f,.9f,.55f);main.simulationSpace=ParticleSystemSimulationSpace.World;
  var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(40,.2f,40);var emission=ps.emission;emission.rateOverTime=1200;
  var velocity=ps.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;velocity.x=-2.5f;velocity.y=-19;velocity.z=0;
  var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Stretch;renderer.lengthScale=2;renderer.velocityScale=.035f;
  string p=Root+"Materials/ChuvaParticulas.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(p);if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));mat.SetFloat("_Surface",1);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);mat.SetFloat("_ZWrite",0);mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;AssetDatabase.CreateAsset(mat,p);}renderer.sharedMaterial=mat;ps.Play();
 }
}
}
