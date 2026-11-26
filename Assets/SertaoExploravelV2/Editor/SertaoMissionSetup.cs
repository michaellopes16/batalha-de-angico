using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;
namespace SertaoExploravelV2 {
[InitializeOnLoad] public static class SertaoMissionSetup {
 const string Root="Assets/SertaoExploravelV2/", Marker=Root+"Editor/MissoesRequested.txt";
 static readonly string[] Worlds={"TrilhasDoSertao","CavernaDoEco","NoiteDosEncantos","ChuvaNoSertao"};
 static readonly string[][] Landmarks={
  new[]{"Praca e poco","Capela do povoado","Arco de pedra"},
  new[]{"Sala das Estalactites","Altar dos simbolos","Bifurcacao"},
  new[]{"Praca e poco","Ruinas dos encantos","Torre lunar"},
  new[]{"Praca e poco","Casa do vaqueiro","Curral e jumentos"}};
 static readonly string[][] Objectives={
  new[]{"Recolha a água no poço","Entregue a água na capela","Encontre a saída no arco de pedra"},
  new[]{"Encontre a primeira marca nas estalactites","Registre os símbolos no altar","Leve o registro à bifurcação"},
  new[]{"Recolha o recado no poço","Investigue o sinal nas ruínas","Leve o recado à torre lunar"},
  new[]{"Recolha o aviso no povoado","Passe o aviso à casa do vaqueiro","Confirme que o curral está seguro"}};
 static readonly string[] Titles={"Água para a vila","Os sinais do Eco","O recado da lua","Aviso de temporal"};
 static readonly string[] Briefings={
  "A vila precisa de água. Passe pelo poço, leve a água à capela e siga até o arco de pedra. Desvie dos ferrões e do veneno nas trilhas.",
  "O eco esconde marcas antigas. Visite as estalactites, leia o altar e leve o registro à bifurcação. Evite o círculo do fantasma e os rasantes dos morcegos.",
  "Há um recado no poço. Investigue as ruínas e leve o recado à torre lunar. Afaste-se dos redemoinhos e da maldição que enfraquece o lampião.",
  "Avise o vaqueiro sobre a chuva. Recolha o aviso no povoado, passe pela casa e confirme que o curral está seguro. Desvie das investidas pelo caminho."};
 static SertaoMissionSetup(){EditorApplication.update+=Poll;}
 static void Poll(){
  if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||
     Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
  File.Delete(Marker);
  try{Apply();}catch(Exception e){File.WriteAllText(Root+"MissoesReport.txt","FAIL "+e);Debug.LogException(e);}
 }
 static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static Material Glow(string name,Color color){
  var path=Root+"LowPoly/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;
  m=new Material(Shader.Find("Universal Render Pipeline/Lit")){color=color};m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*.7f);AssetDatabase.CreateAsset(m,path);return m;
 }
 static void Apply(){
  var previous=SceneManager.GetActiveScene();
  string backup=Path.Combine("BuildReports","SertaoV2AntesMissoes-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
  var log=new List<string>();
  var gold=Glow("Missao_Marcador",new Color(1,.63f,.12f));var venom=Glow("Veneno_Cobra",new Color(.29f,.88f,.12f));
  for(int w=0;w<Worlds.Length;w++){
   string path="Assets/Angico/Scenes/3D/"+Worlds[w]+".unity";File.Copy(path,Path.Combine(backup,Worlds[w]+".unity"));
   var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
   try{
    SceneManager.SetActiveScene(scene);
    var player=All<SertaoV2Explorer>(scene).Single();
    var old=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Missão • "+Titles[w]);if(old)Object.DestroyImmediate(old);
    var mission=new GameObject("Missão • "+Titles[w]).AddComponent<SertaoMission>();mission.player=player;mission.missionTitle=Titles[w];mission.briefing=Briefings[w];mission.objectives=Objectives[w];mission.reward=120+w*20;
    mission.markers=new Transform[3];Physics.SyncTransforms();
    var anchors=new Vector3[3];
    for(int i=0;i<3;i++){
     var landmark=All<Transform>(scene).FirstOrDefault(t=>t.name==Landmarks[w][i]);
     if(!landmark)throw new Exception("Ponto ausente: "+Worlds[w]+" / "+Landmarks[w][i]);
     if(!TryPoint(scene,landmark.position,0,6,0,out anchors[i])&&!TryPoint(scene,landmark.position,7,25,i*45,out anchors[i]))throw new Exception("Ponto de missão sem piso: "+landmark.name);
     mission.markers[i]=MarkerAt(mission.transform,anchors[i],gold,Objectives[w][i]);
    }
    var foes=All<SertaoLowPolyEnemy>(scene).OrderBy(e=>e.name).ThenBy(e=>e.transform.GetSiblingIndex()).ToArray();
    var assigned=new List<Vector3>();
    for(int i=0;i<foes.Length;i++){
     var foe=foes[i];int zone=i%3;
     if(!TryPoint(scene,anchors[zone],7+i/3*4,17+i/3*4,i*71,out var point,assigned,player.spawn))
      throw new Exception("Encontro sem piso: "+Worlds[w]+" / "+foe.name);
     foe.transform.position=point;assigned.Add(point);
     string n=foe.name;
     foe.attack=n.Replace('_',' ').Contains("Buzz Bee")?SertaoLowPolyEnemy.AttackKind.Sting:n.StartsWith("Cobra")?SertaoLowPolyEnemy.AttackKind.Venom:
      n.Contains("Sandstorm")?SertaoLowPolyEnemy.AttackKind.Vortex:foe.specter?SertaoLowPolyEnemy.AttackKind.Curse:SertaoLowPolyEnemy.AttackKind.Dash;
     foe.venomMaterial=foe.attack==SertaoLowPolyEnemy.AttackKind.Venom?venom:null;
    }
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    log.Add($"PASS {Worlds[w]}: {mission.missionTitle}, três objetivos, {foes.Length} inimigos em três áreas. "+string.Join(", ",foes.GroupBy(f=>f.attack).Select(g=>g.Key+"="+g.Count())));
   }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
  }
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
  AssetDatabase.SaveAssets();log.Add("Backup: "+backup);File.WriteAllLines(Root+"MissoesReport.txt",log);
 }
 static bool TryPoint(Scene scene,Vector3 center,float min,float max,float seed,out Vector3 point,List<Vector3> occupied=null,Vector3 spawn=default){
  for(int j=0;j<45;j++){
   float a=(seed+j*137.508f)*Mathf.Deg2Rad;
   float r=Mathf.Lerp(min,max,(j%9)/8f);
   var at=center+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*r;
   if(!SertaoLowPolySetup.Ground(scene,at,out var floor))continue;
   if(occupied!=null&&(Vector3.Distance(floor,spawn)<9||occupied.Any(p=>Vector3.Distance(p,floor)<4)))continue;
   if(Physics.CheckSphere(floor+Vector3.up*.8f,.44f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
   point=floor;return true;
  }
  point=default;return false;
 }
 static Transform MarkerAt(Transform parent,Vector3 position,Material material,string name){
  var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.position=position;
  var art=GameObject.CreatePrimitive(PrimitiveType.Cube);Object.DestroyImmediate(art.GetComponent<Collider>());art.name="Sinal dourado";
  art.transform.SetParent(g.transform,false);art.transform.localPosition=Vector3.up*1.7f;art.transform.localScale=Vector3.one*.48f;art.transform.localRotation=Quaternion.Euler(40,45,40);
  art.GetComponent<Renderer>().sharedMaterial=material;
  var ring=g.AddComponent<LineRenderer>();ring.useWorldSpace=false;ring.loop=true;ring.positionCount=36;ring.widthMultiplier=.055f;ring.sharedMaterial=material;
  for(int i=0;i<36;i++){float a=i*Mathf.PI*2/36;ring.SetPosition(i,new Vector3(Mathf.Cos(a)*1.2f,.12f,Mathf.Sin(a)*1.2f));}
  return g.transform;
 }
}
}
