using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace SertaoExploravelV2 {
[InitializeOnLoad] public static class SertaoPassageSetup {
 const string Root="Assets/SertaoExploravelV2/",Marker=Root+"Editor/PassagensRequested.txt";
 static readonly string[] Worlds={"TrilhasDoSertao","CavernaDoEco","ChuvaNoSertao","NoiteDosEncantos"};
 static readonly string[] Titles={"Trilhas do Sertão","Caverna do Eco","Chuva no Sertão","Noite dos Encantos"};
 static SertaoPassageSetup(){EditorApplication.update+=Poll;}
 static void Poll(){
  if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
  string action=File.ReadAllText(Marker).Trim();File.Delete(Marker); try{if(action=="pele")ApplySkin();else Apply();}catch(Exception e){File.WriteAllText(Root+"PassagensReport.txt","FAIL "+e);Debug.LogException(e);}
 }
 static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static Material PortalMaterial(){
  var path=Root+"LowPoly/Portal_Interior.mat";
  var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat)return mat;
  mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.SetColor("_BaseColor",new Color(.23f,.72f,.89f,.58f));
  mat.SetFloat("_Surface",1);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);mat.SetFloat("_ZWrite",0);mat.SetFloat("_Cull",0);
  mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;AssetDatabase.CreateAsset(mat,path);return mat;
 }
 static Mesh PortalDisc(){
  const string path=Root+"LowPoly/Portal_Disco.asset";
  var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(mesh)return mesh;
  var v=new Vector3[49];var uv=new Vector2[49];var triangles=new int[144];uv[0]=Vector2.one*.5f;
  for(int i=0;i<48;i++){
   float a=i*Mathf.PI*2/48;
   v[i+1]=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*.5f;uv[i+1]=(Vector2)v[i+1]+Vector2.one*.5f;
   triangles[i*3]=0;triangles[i*3+1]=i+1;triangles[i*3+2]=(i+1)%48+1;
  }
  mesh=new Mesh{name="Véu oval da passagem",vertices=v,uv=uv,triangles=triangles};mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);return mesh;
 }
 static void Apply(){
  var previous=SceneManager.GetActiveScene();var log=new List<string>();
  string backup=Path.Combine("BuildReports","SertaoV2AntesPassagens-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
  var paths=Worlds.Select(w=>"Assets/Angico/Scenes/3D/"+w+".unity").ToArray();
  for(int i=0;i<paths.Length;i++)File.Copy(paths[i],Path.Combine(backup,Worlds[i]+".unity"));
  for(int i=0;i<paths.Length;i++){
   var scene=SceneManager.GetSceneByPath(paths[i]);bool opened=!scene.isLoaded;
   if(opened)scene=EditorSceneManager.OpenScene(paths[i],OpenSceneMode.Additive);
   try{
    SceneManager.SetActiveScene(scene);var mission=All<SertaoMission>(scene).Single();
    mission.regionLabel=Titles[i];mission.player.mission=mission;Skin(mission);
    var previousGate=scene.GetRootGameObjects().FirstOrDefault(g=>g.name.StartsWith("Passagem da rota"));
    if(previousGate)Object.DestroyImmediate(previousGate);
    if(i<paths.Length-1){
     Physics.SyncTransforms();var last=mission.markers.Last().position;var before=mission.markers[mission.markers.Length-2].position;
     var direction=Vector3.ProjectOnPlane(last-before,Vector3.up).normalized;
     if(direction.sqrMagnitude<.01f)direction=Vector3.forward;
     Vector3 floor=default;bool found=false;
     for(int j=0;j<24&&!found;j++){
      var at=last+Quaternion.Euler(0,j*137.508f,0)*direction*(5.5f+j/8f);
      found=SertaoLowPolySetup.Ground(scene,at,out floor)&&!Physics.CheckSphere(floor+Vector3.up*.85f,.42f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
     }
     if(!found)throw new Exception("Sem local seguro para o portal de "+Titles[i]);
     var gate=new GameObject("Passagem da rota • "+Titles[i+1]);gate.transform.position=floor;
     var stone=SertaoLowPolySetup.Place(scene,gate.transform,"Stone_Arch",floor,3.25f);
     gate.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(last-floor,Vector3.up).normalized);
     var passage=gate.AddComponent<SertaoPassage>();passage.mission=mission;passage.destination=paths[i+1];passage.destinationLabel=Titles[i+1];mission.passage=passage;
     var glow=new GameObject("Portal aberto").transform;glow.SetParent(gate.transform,false);glow.localPosition=new Vector3(0,1.36f,.32f);
     var portal=GameObject.CreatePrimitive(PrimitiveType.Quad);Object.DestroyImmediate(portal.GetComponent<Collider>());portal.name="Véu da passagem";
     portal.transform.SetParent(glow,false);portal.transform.localScale=new Vector3(1.46f,2.42f,1);
     portal.GetComponent<MeshFilter>().sharedMesh=PortalDisc();portal.GetComponent<MeshRenderer>().sharedMaterial=PortalMaterial();
     var rim=glow.gameObject.AddComponent<LineRenderer>();rim.useWorldSpace=false;rim.loop=true;rim.positionCount=48;rim.widthMultiplier=.1f;rim.sharedMaterial=PortalMaterial();
     for(int j=0;j<48;j++){float a=j*2*Mathf.PI/48;rim.SetPosition(j,new Vector3(Mathf.Cos(a)*.76f,Mathf.Sin(a)*1.22f,.02f));}
     var light=gate.AddComponent<Light>();light.type=LightType.Point;light.range=6;light.color=new Color(.25f,.74f,1);light.intensity=0;
     passage.gateGlow=glow;passage.gateLight=light;glow.gameObject.SetActive(false);
    }else mission.passage=null;
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    log.Add("PASS "+Titles[i]+" → "+(i<paths.Length-1?Titles[i+1]:"fim da rota")+"; HUD ligado");
   }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
  }
  Register(paths);
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
  AssetDatabase.SaveAssets();
  log.Add("PASS quatro destinos habilitados para carregar no jogo; backup "+backup);File.WriteAllLines(Root+"PassagensReport.txt",log);
 }
 static void Skin(SertaoMission mission){
  const string art="Assets/CaatingaLevel/Generated/";
  mission.leather=AssetDatabase.LoadAssetAtPath<Texture2D>(art+"CouroCosturado.png");
  mission.heart=AssetDatabase.LoadAssetAtPath<Sprite>(art+"Coração.asset");
  mission.coin=AssetDatabase.LoadAssetAtPath<Sprite>(art+"MoedaSertao.png");
  mission.titleFont=AssetDatabase.LoadAssetAtPath<Font>(art+"Sertao.ttf");
  if(!mission.leather||!mission.heart||!mission.coin)throw new Exception("Arte compartilhada do HUD incompleta");
 }
 static void ApplySkin(){
  var previous=SceneManager.GetActiveScene();
  var report=new List<string>();
  foreach(var world in Worlds){
   var path="Assets/Angico/Scenes/3D/"+world+".unity";var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;
   if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
   try{
    var mission=All<SertaoMission>(scene).Single();Skin(mission);
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    report.Add("PASS "+world+": couro costurado, corações, moeda e tipografia compartilhados com o 2D.");
   }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
  }
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
  File.WriteAllLines(Root+"HudCouroReport.txt",report);
 }
 static void Register(string[] paths){
  EditorBuildSettingsScene[] Merge(EditorBuildSettingsScene[] old) =>
   (old??Array.Empty<EditorBuildSettingsScene>()).Where(s=>!paths.Contains(s.path)).Concat(paths.Select(p=>new EditorBuildSettingsScene(p,true))).ToArray();
  var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static;
  var global=typeof(EditorBuildSettings).GetProperty("globalScenes",flags);
  if(global!=null&&global.CanWrite)global.SetValue(null,Merge(global.GetValue(null) as EditorBuildSettingsScene[]));
  var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor.Build.Profile.BuildProfile")).FirstOrDefault(t=>t!=null);
  var active=type?.GetMethod("GetActiveBuildProfile",flags)?.Invoke(null,null) as Object;
  if(active){
   var property=type.GetProperty("scenes",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance);
   if(property!=null&&property.CanWrite){property.SetValue(active,Merge(property.GetValue(active) as EditorBuildSettingsScene[]));EditorUtility.SetDirty(active);}
  }
  EditorBuildSettings.scenes=Merge(EditorBuildSettings.scenes);
  if(paths.Any(p=>!EditorBuildSettings.scenes.Any(s=>s.path==p&&s.enabled)))throw new Exception("Perfil de build sem todas as cenas");
 }
}
}
