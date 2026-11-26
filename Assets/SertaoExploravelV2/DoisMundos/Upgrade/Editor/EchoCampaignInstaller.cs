using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace SertaoExploravelV2.Ecos {
[InitializeOnLoad] static class EchoCampaignInstaller {
 const string Root="Assets/SertaoExploravelV2/";
 const string Upgrade=Root+"DoisMundos/Upgrade/";
 static readonly string[] Files={"TrilhasDoSertao","CavernaDoEco","ChuvaNoSertao","NoiteDosEncantos"};
 static readonly string[] Names={"Trilhas do Sertão","Caverna do Eco","Chuva no Sertão","Noite dos Encantos"};
 static readonly Color[] Colors={new Color(.65f,.4f,.18f),new Color(.3f,.24f,.66f),new Color(.14f,.53f,.57f),new Color(.24f,.38f,.65f)};
 static EchoCampaignInstaller(){EditorApplication.update+=Poll;}
 static void Poll(){
  if(!File.Exists(Upgrade+"CampaignInstall.txt")||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
  File.Delete(Upgrade+"CampaignInstall.txt");
  try{Install();}catch(Exception e){File.WriteAllText(Upgrade+"CampaignReport.txt",e.ToString());Debug.LogException(e);}
 }
 [MenuItem("Angico/Dois mundos/Integrar campanha original")]
 static void Install(){
  var previous=SceneManager.GetActiveScene();
  string templatePath="Assets/Angico/Scenes/3D/Prototipos/EcosDoUmbuzeiro.unity";
  var template=SceneManager.GetSceneByPath(templatePath);
  bool openedTemplate=!template.isLoaded;
  if(openedTemplate)template=EditorSceneManager.OpenScene(templatePath,OpenSceneMode.Additive);
  var source=All<EchoWorld>(template).Single();
  var results=new List<string>();
  try{
   for(int i=0;i<Files.Length;i++){
    string path="Assets/Angico/Scenes/3D/"+Files[i]+".unity";
    var scene=SceneManager.GetSceneByPath(path);
    bool opened=!scene.isLoaded;
    if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
    try{
     if(scene.isDirty)throw new InvalidOperationException("Salve as alterações abertas em "+path);
     SceneManager.SetActiveScene(scene);
     if(!All<EchoWorld>(scene).Any()){
      string backup=Upgrade+"Backup "+Files[i]+".unity";
      if(!File.Exists(backup))EditorSceneManager.SaveScene(scene,backup,true);
      Apply(scene,source,i);
      if(!EditorSceneManager.SaveScene(scene))throw new IOException(path);
     }
     results.Add("PASS "+Names[i]+" · "+All<EchoLogicPuzzle>(scene).Count()+" puzzles · "+All<EchoPickup>(scene).Count()+" itens");
    }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
   }
   File.WriteAllLines(Upgrade+"CampaignReport.txt",results);
  }finally{if(previous.isLoaded)SceneManager.SetActiveScene(previous);if(openedTemplate)EditorSceneManager.CloseScene(template,true);}
 }
 static IEnumerable<T> All<T>(Scene scene) where T:Component =>
  scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true));
 static void Map(Transform original,Transform clone,Dictionary<Object,Object> refs){
  refs[original.gameObject]=clone.gameObject;
  var from=original.GetComponents<Component>();var to=clone.GetComponents<Component>();
  for(int i=0;i<from.Length;i++)if(from[i]&&to[i])refs[from[i]]=to[i];
  for(int i=0;i<original.childCount;i++)Map(original.GetChild(i),clone.GetChild(i),refs);
 }
 static GameObject Copy(GameObject original,Scene scene,Dictionary<Object,Object> refs){
  var clone=Object.Instantiate(original);
  clone.name=original.name;
  SceneManager.MoveGameObjectToScene(clone,scene);
  Map(original.transform,clone.transform,refs);
  return clone;
 }
 static void Apply(Scene scene,EchoWorld source,int region){
  var player=All<SertaoV2Explorer>(scene).Single();
  var reference=source.player;
  var refs=new Dictionary<Object,Object>{{reference,player},{reference.gameObject,player.gameObject},{reference.transform,player.transform},{reference.view,player.view}};
  var world=Copy(source.gameObject,scene,refs).GetComponent<EchoWorld>();
  var art=Copy(reference.characters.gameObject,scene,refs);
  art.transform.SetParent(player.transform,false);
  art.transform.localPosition=reference.characters.transform.localPosition;
  if(!refs.ContainsKey(source.fantasyScenery))Copy(source.fantasyScenery,scene,refs);
  foreach(var pair in refs.ToArray()){
   if(pair.Key==reference||!(pair.Value is MonoBehaviour target))continue;
   var serialized=new SerializedObject(target);
   var properties=serialized.GetIterator();
   while(properties.Next(true)){
    if(properties.propertyType==SerializedPropertyType.ObjectReference&&properties.objectReferenceValue&&refs.TryGetValue(properties.objectReferenceValue,out var replacement))
     properties.objectReferenceValue=replacement;
   }
   serialized.ApplyModifiedPropertiesWithoutUndo();
  }
  var oldArt=player.characters;
  player.characters=art.GetComponent<ComparacaoLowPoly.PlayerTrial>();
  if(oldArt)oldArt.gameObject.SetActive(false);
  player.externalRealmSelection=true;
  world.player=player;
  world.regionName=Names[region];
  world.nextRegion=region+1<Files.Length?"Assets/Angico/Scenes/3D/"+Files[region+1]+".unity":null;
  world.realmColor=Colors[region];
  world.fantasyScenery.name=new[]{"Sertão de Âmbar","Gruta das Ressonâncias","Sertão das Águas","Sertão Lunar"}[region];
  var protectedRoots=new HashSet<Transform>(world.seals.Concat(world.enemies.Select(e=>e.transform)));
  foreach(var child in world.fantasyScenery.transform.Cast<Transform>().ToArray())
   if(!protectedRoots.Any(t=>t==child||t.IsChildOf(child)))Object.DestroyImmediate(child.gameObject);
  world.sun=All<Light>(scene).FirstOrDefault(l=>l.type==LightType.Directional);
  world.dreamGlow=null;
  var glow=new GameObject("Luz dos Ecos");
  glow.transform.SetParent(player.transform,false);glow.transform.localPosition=Vector3.up*2;
  world.dreamGlow=glow.AddComponent<Light>();world.dreamGlow.color=Colors[region];world.dreamGlow.range=12;world.dreamGlow.intensity=3;world.dreamGlow.enabled=false;
  foreach(var old in All<SertaoPassage>(scene))old.enabled=false;
  foreach(var old in All<SertaoMission>(scene))old.enabled=false;
  Vector3 spawn=FindSite(scene,player.spawn,1);
  player.spawn=spawn+Vector3.up*.15f;player.transform.position=player.spawn;
  Vector3 delta=spawn-reference.spawn;
  world.transform.position+=delta;
  if(!world.fantasyScenery.transform.IsChildOf(world.transform))world.fantasyScenery.transform.position+=delta;
  var puzzles=world.GetComponentsInChildren<EchoLogicPuzzle>(true).OrderBy(p=>p.kind).ToArray();
  for(int i=0;i<3;i++){
   float angle=(i*120+region*29)*Mathf.Deg2Rad;
   var direction=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
   var site=FindSite(scene,spawn+direction*(region==1?12:23),5);
   puzzles[i].transform.position=site;
   world.seals[i].position=site;
   world.water[i].position=FindSite(scene,site+direction*5,1);
   int guardIndex=0;
   foreach(var guard in world.enemies.Where(e=>e.camp==i)){

    var side=Vector3.Cross(Vector3.up,direction);
    guard.transform.position=FindSite(scene,world.water[i].position+side*(guardIndex++%2==0?-2.6f:2.6f)+direction*(guard.enchanted?2:0),.55f);
   }
   Landmark(scene,world,site,region,i);
  }
  world.well.position=spawn;
  foreach(var item in world.GetComponentsInChildren<EchoPickup>(true))
   item.transform.position=FindSite(scene,item.transform.position,.35f)+Vector3.up*.25f;
  world.GetComponent<EchoUpgradeHUD>().mapCenter=new Vector2(spawn.x,spawn.z);
  Validate(scene,world);
  EditorSceneManager.MarkSceneDirty(scene);
 }
 static void Validate(Scene scene,EchoWorld world){
  var hud=world.GetComponent<EchoUpgradeHUD>();
  var lessons=world.GetComponent<EchoWorldLessons>();
  var avatar=world.GetComponent<EchoAvatarVariants>();
  if(!hud||!lessons||!avatar||avatar.world!=world||lessons.world!=world||
     !avatar.femaleHuman.transform.IsChildOf(world.player.transform)||
     hud.puzzles.Length!=3||hud.puzzles.Any(p=>!p||p.world!=world)||
     world.enemies.Any(e=>!e||e.world!=world)||
     world.seals.Any(p=>!p||p.gameObject.scene!=scene)||
     world.water.Any(p=>!p||p.gameObject.scene!=scene)||
     world.GetComponentsInChildren<EchoPickup>(true).Any(p=>p.world!=world))
   throw new InvalidOperationException("Referências incompletas em "+scene.name);
 }
 static Vector3 FindSite(Scene scene,Vector3 desired,float clearance){
  Physics.SyncTransforms();
  for(int ring=0;ring<13;ring++)for(int n=0;n<(ring==0?1:16);n++){
   float a=n*Mathf.PI/8;
   var sample=desired+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*ring*2;
   foreach(var hit in Physics.RaycastAll(sample+Vector3.up*10,Vector3.down,25,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).OrderBy(h=>h.distance)){
    if(hit.collider.gameObject.scene!=scene||!(hit.collider is MeshCollider)||hit.normal.y<.76f||Mathf.Abs(hit.point.y-desired.y)>3.6f)continue;
    if(!hit.collider.name.Contains("Terreno")&&!hit.collider.name.Contains("Solo")&&!hit.collider.name.Contains("solo")&&!hit.collider.name.Contains("Piso"))continue;
    if(Physics.OverlapSphere(hit.point+Vector3.up*1.05f,clearance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
      .Any(c=>c.gameObject.scene==scene&&c!=hit.collider&&!c.name.Contains("SoloSeguro") &&
        c.bounds.max.y>hit.point.y+.32f&&c.bounds.min.y<hit.point.y+2.3f))continue;
    return hit.point;
   }
  }
  throw new InvalidOperationException("Sem área livre em "+scene.name+" ao redor de "+desired);
 }
 static void Landmark(Scene scene,EchoWorld world,Vector3 site,int region,int index){
  var anchor=new GameObject(new[]{"Mandacarus de âmbar","Cristais da gruta","Poças suspensas","Arco lunar"}[region]);
  anchor.transform.SetParent(world.fantasyScenery.transform,false);anchor.transform.position=site;
  string path=Upgrade+"Models/EcosRegiao"+region+".mat";
  var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.color=Colors[region]*1.5f;AssetDatabase.CreateAsset(mat,path);}
  for(int i=0;i<7;i++){
   float a=i*Mathf.PI*2/7;
   var piece=GameObject.CreatePrimitive(region==0?PrimitiveType.Capsule:region==1?PrimitiveType.Cube:region==2?PrimitiveType.Cylinder:PrimitiveType.Sphere);
   Object.DestroyImmediate(piece.GetComponent<Collider>());
   piece.transform.SetParent(anchor.transform,false);
   piece.transform.localPosition=new Vector3(Mathf.Cos(a)*4,region==2?.12f:region==3?1.55f+Mathf.Sin(a)*.55f:.8f,Mathf.Sin(a)*4);
   piece.transform.localScale=region==2?new Vector3(1.5f,.04f,.9f):region==3?Vector3.one*.32f:new Vector3(.32f,1.15f+(i%3)*.32f,.32f);
   if(region==1)piece.transform.localRotation=Quaternion.Euler(17,i*41,22);
   piece.GetComponent<Renderer>().sharedMaterial=mat;
  }
 }
}
}

