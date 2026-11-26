using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ComparacaoLowPoly;
using Object=UnityEngine.Object;

namespace SertaoExploravelV2 {
[InitializeOnLoad] public static class SertaoFaunaSetup {
 const string Root="Assets/SertaoExploravelV2/", Marker=Root+"Editor/FaunaRequested.txt";
 static SertaoFaunaSetup(){EditorApplication.update+=Poll;}
 static void Poll(){
  if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||
     Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
  string action=File.ReadAllText(Marker).Trim();File.Delete(Marker); try{if(action=="ave")UpgradeBirds();else Apply();}catch(Exception e){File.WriteAllText(Root+"FaunaReport.txt","FAIL "+e);Debug.LogException(e);}
 }
 static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static void Apply(){
  var clips=AssetDatabase.LoadAllAssetsAtPath("Assets/ComparacaoLowPoly/Models/Starhat.glb").OfType<AnimationClip>().ToArray();
  var jump=Clip(clips,"_01a1b7ce","Starhat_Pulo_Original",true);
  var hurt=Clip(clips,"_01a1b7f3","Starhat_Dano_Original",false);
  string prefab=Root+"LowPoly/Exploradores.prefab";
  var contents=PrefabUtility.LoadPrefabContents(prefab);
  try{var player=contents.GetComponent<PlayerTrial>();player.starhatJump=jump;player.starhatHurt=hurt;PrefabUtility.SaveAsPrefabAsset(contents,prefab);}
  finally{PrefabUtility.UnloadPrefabContents(contents);}
  var previous=SceneManager.GetActiveScene();var log=new List<string>();
  string backup=Path.Combine("BuildReports","SertaoV2AntesFauna-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
  Directory.CreateDirectory(backup);
  foreach(var world in new[]{"TrilhasDoSertao","CavernaDoEco","NoiteDosEncantos","ChuvaNoSertao"}){
   string path="Assets/Angico/Scenes/3D/"+world+".unity";File.Copy(path,Path.Combine(backup,world+".unity"));
   var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;
   if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
   try{
    SceneManager.SetActiveScene(scene);var player=All<SertaoV2Explorer>(scene).Single();
    if(!player.characters.starhatJump||!player.characters.starhatHurt)throw new Exception(world+": clipes não ligados");
    var old=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Fauna • novos encontros");
    if(old)Object.DestroyImmediate(old);
    var group=new GameObject("Fauna • novos encontros").transform;
    Physics.SyncTransforms();
    bool dark=world=="CavernaDoEco"||world=="NoiteDosEncantos";
    var kinds=dark?new[]{"Ruby_Bat_Mischief","Pirate_Specter","Tatu"}:new[]{"Fangcoil","Urubu","Tatu"};
    var labels=new List<string>();
    for(int i=0;i<kinds.Length;i++){
     var kind=kinds[i];Vector3 point=default;bool found=false;
     for(int attempt=0;attempt<12&&!found;attempt++){
      float distance=15+i*8+(attempt/4)*4;
      var at=player.spawn+player.transform.forward*(attempt%4<2?distance:-distance)+player.transform.right*((i%2==0?1:-1)*(3+attempt%4*2));
      found=SertaoLowPolySetup.Ground(scene,at,out point);
     }
     if(!found)throw new Exception(world+": sem piso para "+kind);
     if(kind=="Urubu")Urubu(group,player,point);
     else if(kind=="Tatu")Tatu(scene,group,player,point);
     else{
      var enemy=SertaoLowPolySetup.Enemy(scene,group,player,kind,point);
      enemy.specter=kind=="Pirate_Specter";
      enemy.name=kind=="Fangcoil"?"Cobra • Fangcoil":kind=="Pirate_Specter"?"Fantasma • Pirate Specter":"Morcego • Ruby Bat";
     }
     labels.Add(kind);
    }
    int vortices=0;
    foreach(var tornado in All<SertaoLowPolyEnemy>(scene).Where(e=>e.name.IndexOf("Sandstorm",StringComparison.OrdinalIgnoreCase)>=0)){
     if(!tornado.GetComponentInChildren<SertaoDustVortex>())Dust(tornado.transform);
     vortices++;
    }
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    log.Add("PASS "+world+": "+string.Join(", ",labels)+", vórtices "+vortices+", clipes originais ligados.");
   }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
  }
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
  AssetDatabase.SaveAssets();File.WriteAllLines(Root+"FaunaReport.txt",log);
 }
 static AnimationClip Clip(AnimationClip[] source,string prefix,string name,bool jump){
  var original=source.Single(c=>c.name.StartsWith(prefix,StringComparison.OrdinalIgnoreCase));
  var path=Root+"LowPoly/"+name+".anim";
  var copy=Object.Instantiate(original);copy.name=name;
  foreach(var b in AnimationUtility.GetCurveBindings(copy)){
   if(b.type!=typeof(Transform)||!(b.path.EndsWith("/Hips")||b.path=="Hips")||!b.propertyName.Contains("LocalPosition"))continue;
   var c=AnimationUtility.GetEditorCurve(copy,b);if(c==null||c.length==0)continue;
   float initial=c.keys[0].value;
   if(b.propertyName.EndsWith(".x")||b.propertyName.EndsWith(".z"))c=AnimationCurve.Constant(0,copy.length,initial);
   else if(jump&&b.propertyName.EndsWith(".y")){
    var keys=c.keys;for(int i=0;i<keys.Length;i++){var key=keys[i];key.value=Mathf.Min(key.value,initial+.045f);key.inTangent=key.outTangent=0;keys[i]=key;}c.keys=keys;
   }
   AnimationUtility.SetEditorCurve(copy,b,c);
  }
  var existing=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
  if(existing){EditorUtility.CopySerialized(copy,existing);Object.DestroyImmediate(copy);return existing;}
  AssetDatabase.CreateAsset(copy,path);return copy;
 }
 static SertaoLowPolyEnemy Actor(Transform group,SertaoV2Explorer player,Vector3 point,string name){
  var g=new GameObject(name);g.transform.SetParent(group,false);g.transform.position=point;
  var e=g.AddComponent<SertaoLowPolyEnemy>();e.player=player;
  var art=new GameObject("Visual").transform;art.SetParent(g.transform,false);e.visual=art;
  var line=g.AddComponent<LineRenderer>();line.positionCount=2;line.startWidth=.15f;line.endWidth=.045f;line.enabled=false;
  line.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Root+"LowPoly/Aviso.mat");e.warning=line;return e;
 }
 static void Tatu(Scene scene,Transform group,SertaoV2Explorer player,Vector3 point){
  var e=Actor(group,player,point,"Tatu • investida");e.armadillo=true;
  var existing=All<SertaoV2NPC>(scene).FirstOrDefault(n=>n.species=="Tatu");
  if(!existing)throw new Exception("Tatu low poly não encontrado");
  var renderer=existing.GetComponentInChildren<MeshRenderer>();
  if(!renderer)throw new Exception("Tatu sem malha");
  var mesh=renderer.GetComponent<MeshFilter>().sharedMesh;
  var g=new GameObject("Malha do tatu");g.transform.SetParent(e.visual,false);
  g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterials=renderer.sharedMaterials;
  var b=mesh.bounds;float scale=.72f/Mathf.Max(.001f,b.size.y);
  g.transform.localScale=Vector3.one*scale;g.transform.localPosition=-new Vector3(b.center.x,b.min.y,b.center.z)*scale;
 }
 static void Urubu(Transform group,SertaoV2Explorer player,Vector3 point){
  var e=Actor(group,player,point,"Urubu • rasante");e.airborne=true;
  InstallBird(e.gameObject.scene,e);
 }
 static void InstallBird(Scene scene,SertaoLowPolyEnemy e){
  var old=e.visual;
  e.visual=SertaoLowPolySetup.Place(scene,e.transform,"Suncrest_Owl",e.transform.position,.84f);
  e.visual.name="Ave 3D • Suncrest";
  if(old)Object.DestroyImmediate(old.gameObject);
  if(e.visual.GetComponentsInChildren<MeshRenderer>().Length+e.visual.GetComponentsInChildren<SkinnedMeshRenderer>().Length==0)
   throw new Exception("Ave importada sem malha 3D");
 }
 static void UpgradeBirds(){
  var previous=SceneManager.GetActiveScene();var report=new List<string>();
  foreach(var id in new[]{"TrilhasDoSertao","ChuvaNoSertao"}){
   var path="Assets/Angico/Scenes/3D/"+id+".unity";
   var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;
   if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
   try{
    SceneManager.SetActiveScene(scene);
    var birds=All<SertaoLowPolyEnemy>(scene).Where(e=>e.name.StartsWith("Urubu")).ToArray();
    if(birds.Length==0)throw new Exception(id+": encontro do urubu não encontrado");
    foreach(var bird in birds){if(!bird.visual||!bird.visual.name.StartsWith("Ave 3D"))InstallBird(scene,bird);
     if(bird.GetComponentInChildren<SpriteRenderer>()||!bird.airborne)throw new Exception("O urubu ainda é sprite ou perdeu o voo");}
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    report.Add("PASS "+id+": "+birds.Length+" ave(s) com malha 3D texturizada, voo e rasante; sem SpriteRenderer.");
   }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
  }
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
  AssetDatabase.SaveAssets();File.WriteAllLines(Root+"Urubu3DReport.txt",report);
 }
 static void Dust(Transform parent){
  var g=new GameObject("Redemoinho de poeira");g.transform.SetParent(parent,false);
  var ps=g.AddComponent<ParticleSystem>();var main=ps.main;main.maxParticles=64;main.simulationSpace=ParticleSystemSimulationSpace.Local;
  main.startSpeed=0;var emission=ps.emission;emission.enabled=false;var shape=ps.shape;shape.enabled=false;
  var mat=AssetDatabase.LoadAssetAtPath<Material>(Root+"LowPoly/PoeiraTornado.mat");
  if(!mat){
   var texture=new Texture2D(32,32,TextureFormat.RGBA32,false);texture.name="Poeira suave";
   for(int y=0;y<32;y++)for(int x=0;x<32;x++){
    float radius=new Vector2((x-15.5f)/15.5f,(y-15.5f)/15.5f).magnitude;
    texture.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-radius),1.3f)));
   }
   texture.Apply();AssetDatabase.CreateAsset(texture,Root+"LowPoly/PoeiraTornado.asset");
   mat=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
   mat.SetTexture("_BaseMap",texture);mat.SetFloat("_Surface",1);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);mat.SetFloat("_ZWrite",0);
   mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;AssetDatabase.CreateAsset(mat,Root+"LowPoly/PoeiraTornado.mat");
  }
  var r=g.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=mat;r.renderMode=ParticleSystemRenderMode.Billboard;
  g.AddComponent<SertaoDustVortex>();
 }
}
}
