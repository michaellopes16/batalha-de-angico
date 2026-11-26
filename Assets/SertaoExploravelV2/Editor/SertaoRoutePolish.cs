using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace SertaoExploravelV2 {
[InitializeOnLoad] public static class SertaoRoutePolish {
 const string Root="Assets/SertaoExploravelV2/",Marker=Root+"Editor/PolirRotaRequested.txt";
 static SertaoRoutePolish(){EditorApplication.update+=Poll;}
 static void Poll(){
  if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isUpdating||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
  File.Delete(Marker);
  try{Apply();}catch(Exception e){File.WriteAllText(Root+"PolirRotaReport.txt","FAIL "+e);Debug.LogException(e);}
 }
 static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static void Apply(){
  var previous=SceneManager.GetActiveScene();var log=new List<string>();
  string backup=Path.Combine("BuildReports","SertaoV2AntesRota-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
  Directory.CreateDirectory(backup);
  var music=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/Baiao_das_Trilhas.wav");
  if(!music)throw new Exception("Baião não importado");
  var stone=AssetDatabase.LoadAssetAtPath<Material>(Root+"LowPoly/Pedra_Arremesso.mat");
  if(!stone){
   stone=new Material(Shader.Find("Universal Render Pipeline/Lit")){color=new Color(.47f,.32f,.24f)};
   AssetDatabase.CreateAsset(stone,Root+"LowPoly/Pedra_Arremesso.mat");
  }
  foreach(string world in new[]{"TrilhasDoSertao","CavernaDoEco","NoiteDosEncantos","ChuvaNoSertao"}){
   string path="Assets/Angico/Scenes/3D/"+world+".unity";File.Copy(path,Path.Combine(backup,world+".unity"));
   var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
   try{
    SceneManager.SetActiveScene(scene);
    var player=All<SertaoV2Explorer>(scene).Single();bool dark=world=="CavernaDoEco"||world=="NoiteDosEncantos";
    if(dark){
     foreach(var t in player.view.GetComponentsInChildren<Transform>(true))
      if(t.name=="Candeeiro pessoal"||t.name=="Lampiao do explorador")t.gameObject.SetActive(false);
     if(!player.lantern)player.lantern=SertaoAdventureSetup.Lantern(player.transform);
     if(!player.lantern.GetComponentInChildren<Light>())throw new Exception(world+": candeeiro sem luz");
    }
    if(world=="TrilhasDoSertao"){
     var musicPlayer=player.GetComponent<AudioSource>()??player.gameObject.AddComponent<AudioSource>();
     musicPlayer.clip=music;musicPlayer.loop=true;musicPlayer.playOnAwake=true;musicPlayer.volume=.36f;
    }
    int removed=0,animals=0,scaled=0,throwers=0,ghosts=0;
    foreach(var npc in All<SertaoV2NPC>(scene)){
     if(npc.species=="Morador")continue;
     if(npc.animalAnimator){animals++;continue;}
     if(npc.gameObject.activeSelf){npc.gameObject.SetActive(false);removed++;}
    }
    foreach(var enemy in All<SertaoLowPolyEnemy>(scene)){
     if(!enemy.visual)continue;
     string kind=enemy.name.ToLowerInvariant();
     float height=kind.Contains("buzz")?.59f:kind.Contains("morcego")?.66f:kind.Contains("urubu")?.73f:kind.Contains("cobra")?.72f:kind.Contains("tatu")?.66f:kind.Contains("sandstorm")?1.35f:enemy.specter?1.19f:1.08f;
     float width=kind.Contains("urubu")?1.65f:kind.Contains("morcego")?1.34f:kind.Contains("sandstorm")?1.72f:1.38f;
     var rs=enemy.visual.GetComponentsInChildren<Renderer>();if(rs.Length>0){
      enemy.visual.localScale=Vector3.one;var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
      enemy.visualScale=Mathf.Clamp(Mathf.Min(height/Mathf.Max(b.size.y,.001f),width/Mathf.Max(.001f,Mathf.Max(b.size.x,b.size.z))),.35f,1f);
      enemy.visual.localScale=Vector3.one*enemy.visualScale;if(enemy.visualScale<.99f)scaled++;
     }
     if(kind.Contains("boulder")&&!enemy.specter){
      enemy.attack=SertaoLowPolyEnemy.AttackKind.RockThrow;enemy.stoneMaterial=stone;throwers++;
     }
     if(enemy.specter){BlueGhost(enemy);ghosts++;}
    }
    if(!All<SertaoMission>(scene).Any())throw new Exception(world+": missão ausente");
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    log.Add($"PASS {world}: {removed} fauna antiga desativada, {animals} animais do pacote, {scaled} inimigos redimensionados, {throwers} lançadores, {ghosts} fantasmas azuis, candeeiro de mão={dark}");
   }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
  }
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
  AssetDatabase.SaveAssets();log.Add("Baiao das Trilhas: "+music.length.ToString("F1")+"s, loop da fase principal");log.Add("Backup: "+backup);File.WriteAllLines(Root+"PolirRotaReport.txt",log);
 }
 static void BlueGhost(SertaoLowPolyEnemy ghost){
  var old=ghost.transform.Find("Aura azul do fantasma");if(old)Object.DestroyImmediate(old.gameObject);
  var aura=new GameObject("Aura azul do fantasma");aura.transform.SetParent(ghost.transform,false);aura.transform.localPosition=Vector3.up*1.05f;
  var l=aura.AddComponent<Light>();l.type=LightType.Point;l.color=new Color(.14f,.51f,1);l.intensity=1.5f;l.range=3.2f;l.renderMode=LightRenderMode.ForcePixel;
  foreach(var r in ghost.visual.GetComponentsInChildren<MeshRenderer>()){
   r.sharedMaterials=r.sharedMaterials.Select(m=>{
    if(!m)return m;
    var path=Root+"LowPoly/Fantasma_Azul_"+m.name.Replace('/','_').Replace('\\','_')+".mat";
    if(m.name.StartsWith("Fantasma_Azul"))return m;
    var copy=AssetDatabase.LoadAssetAtPath<Material>(path);
    if(!copy){
     copy=new Material(m);copy.color=Color.Lerp(m.color,new Color(.34f,.70f,1),.55f);
     copy.SetTexture("_EmissionMap",m.mainTexture);copy.SetColor("_EmissionColor",new Color(.13f,.47f,1.1f));copy.EnableKeyword("_EMISSION");
     AssetDatabase.CreateAsset(copy,path);
    }
    return copy;
   }).ToArray();
  }
 }
}
}
