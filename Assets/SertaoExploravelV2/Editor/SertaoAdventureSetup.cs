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
[InitializeOnLoad] public static class SertaoAdventureSetup {
 const string Root="Assets/SertaoExploravelV2/", Marker=Root+"Editor/AcabamentoRequested.txt";
 static readonly string[] Worlds={"TrilhasDoSertao","CavernaDoEco","NoiteDosEncantos","ChuvaNoSertao"};
 static SertaoAdventureSetup(){EditorApplication.update+=Poll;}
 static void Poll(){
  if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
  if(Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
  File.Delete(Marker);
  try{Apply();}catch(Exception e){File.WriteAllText(Root+"AcabamentoReport.txt",e.ToString());Debug.LogException(e);}
 }
 static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static Material Mat(string name,Color color,bool glow=false){
  var p=Root+"LowPoly/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,p);}
  m.color=color;m.SetFloat("_Smoothness",.08f);
  if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*1.3f);}
  EditorUtility.SetDirty(m);return m;
 }
 [MenuItem("Tools/Sertao Exploravel V2/Aplicar acabamento e pacotes importados")]
 public static void Apply(){
  if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  var log=new List<string>();var previous=SceneManager.GetActiveScene();
  string backup=Path.Combine("BuildReports","SertaoV2AntesAcabamento-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
  var fence=FindPack("roadside","fence");
  const string props="Assets/LowPolyMedievalPropsLite/Prefabs/";
  var fenceFallback=AssetDatabase.LoadAssetAtPath<GameObject>(props+"Fence_01.prefab");
  var coinModel=AssetDatabase.LoadAssetAtPath<GameObject>(props+"Coin_01.prefab");
  var furnishings=new[]{"Barrel_01","Box_01","Bucket_01"}.Select(n=>AssetDatabase.LoadAssetAtPath<GameObject>(props+n+".prefab")).ToArray();
  const string herd="Assets/UrsaAnimation/LOW POLY CUBIC - Goat and Sheep Pack/Prefabs_URP/";
  var goats=new[]{"SK_Goat_white","SK_Goat_dark"}.Select(n=>AssetDatabase.LoadAssetAtPath<GameObject>(herd+n+".prefab")).ToArray();
  var sheep=AssetDatabase.LoadAssetAtPath<GameObject>(herd+"SK_Sheep_cream.prefab");
  foreach(var world in Worlds){
   string path="Assets/Angico/Scenes/3D/"+world+".unity";File.Copy(path,Path.Combine(backup,world+".unity"));
   var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;
   if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
   try{
    SceneManager.SetActiveScene(scene);var player=All<SertaoV2Explorer>(scene).Single();
    var old=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Aventura • coletáveis e detalhes");
    if(old)Object.DestroyImmediate(old);
    var group=new GameObject("Aventura • coletáveis e detalhes").transform;
    bool night=world=="NoiteDosEncantos",cave=world=="CavernaDoEco",rain=world=="ChuvaNoSertao";
    var road=Mat("Trilha_"+world,cave?new Color(.38f,.26f,.24f):rain?new Color(.45f,.30f,.20f):new Color(.68f,.43f,.23f));
    int roads=0;
    foreach(var r in All<MeshRenderer>(scene).Where(x=>x.name.StartsWith("Trilha_"))){
     r.sharedMaterials=r.sharedMaterials.Select(_=>road).ToArray();
     var mesh=r.GetComponent<MeshFilter>();if(mesh&&mesh.sharedMesh&&!r.GetComponent<Collider>()){
      var c=r.gameObject.AddComponent<MeshCollider>();c.sharedMesh=mesh.sharedMesh;
     }
     roads++;
    }
    if(night){
     foreach(var light in player.view.GetComponentsInChildren<Light>(true).Where(l=>l.name=="Lampiao do explorador"))light.enabled=false;
     if(player.lantern)Object.DestroyImmediate(player.lantern.gameObject);
     player.lantern=Lantern(player.transform);
    }
    Physics.SyncTransforms();
    int pickups=0,details=0;
    var gold=Mat("Ouro_Coletavel",new Color(1,.57f,.09f),true);
    var gem=Mat("Cristal_Coletavel",new Color(.24f,.75f,1),true);
    Vector3 forward=player.transform.forward,right=player.transform.right;
    var landmarks=All<Transform>(scene).FirstOrDefault(t=>t.name=="Pontos de exploracao");
    for(int i=0;i<15;i++){
     Vector3 anchor=i<8?player.spawn+forward*(4+i*2.6f)+right*(i%2==0?1.3f:-1.3f):
       landmarks&&landmarks.childCount>0?landmarks.GetChild((i-8)%landmarks.childCount).position+right*2:player.spawn+right*(i-4);
     if(!FindGround(scene,anchor,out var point))continue;
     var pickup=new GameObject(i%5==4?"Cristal do sertão":"Moeda do sertão");pickup.transform.SetParent(group,false);
     pickup.transform.position=point+Vector3.up*.72f;
     var collect=pickup.AddComponent<SertaoPickup>();collect.player=player;collect.points=i%5==4?30:10;
     if(collect.points==10&&coinModel)Place(coinModel,scene,pickup.transform,pickup.transform.position,.35f,0,gold);
     else Part(pickup.transform,collect.points==30?PrimitiveType.Cube:PrimitiveType.Cylinder,"Brilho",Vector3.zero,
       collect.points==30?Vector3.one*.27f:new Vector3(.42f,.05f,.42f),collect.points==30?gem:gold,
       Quaternion.Euler(collect.points==30?45:90,0,collect.points==30?45:0));
     pickups++;
    }
    string[] nature=cave?new[]{"Rock_01","Rock_03","Mushroom_01"}:rain?new[]{"Grass_01","Bush_02","Rock_03","Flowers_01"}:new[]{"Rock_01","Bush_01","Stump_01","Grass_02"};
    var packMat=Mat("Nature_Rocha",new Color(.46f,.33f,.24f));var leaf=Mat("Nature_Vegetacao",new Color(.38f,.46f,.19f));
    for(int i=0;i<9;i++){
     var where=player.spawn+forward*(6+i*3f)+right*(i%2==0?4:-4);
     if(!FindGround(scene,where,out var point))continue;
     var name=nature[i%nature.Length];var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SimpleNaturePack/Prefabs/"+name+".prefab");
     if(source){Place(source,scene,group,point,name.StartsWith("Rock")?.65f:.48f,i*55,name.StartsWith("Rock")||name.StartsWith("Stump")?packMat:leaf);details++;}
    }
    int animals=0;
    if(!cave){
     var herdActors=All<SertaoV2NPC>(scene).Where(n=>n.species=="Cabra").ToArray();
     for(int j=0;j<herdActors.Length;j++){
      var npc=herdActors[j];var asset=goats[j%goats.Length];if(!asset)continue;
      var previousModel=npc.transform.Find("Cabra • modelo URP");
      if(previousModel)Object.DestroyImmediate(previousModel.gameObject);
      foreach(var r in npc.GetComponentsInChildren<Renderer>(true))r.enabled=false;
      var animal=Place(asset,scene,npc.transform,npc.transform.position,.9f,0,null);animal.name="Cabra • modelo URP";animal.localRotation=Quaternion.identity;
      npc.animalAnimator=animal.GetComponentInChildren<Animator>();animals++;
     }
     if(sheep&&herdActors.Length>0){
      for(int j=0;j<2;j++){
       var at=herdActors[0].transform.position+new Vector3(2.4f+j*1.5f,0,-1.7f);
       if(!FindGround(scene,at,out var point))continue;
       var animal=new GameObject("Ovelha do sertão");animal.layer=2;animal.transform.SetParent(group,false);animal.transform.position=point;
       var model=Place(sheep,scene,animal.transform,point,.85f,0,null);
       var npc=animal.AddComponent<SertaoV2NPC>();npc.species="Ovelha";npc.patrol=.85f+j*.25f;npc.animalAnimator=model.GetComponentInChildren<Animator>();animals++;
      }
     }
     var selectedFence=fence?fence:fenceFallback;
     for(int i=0;i<3;i++){
      if(selectedFence&&FindGround(scene,player.spawn+forward*(8+i*2)+right*6,out var point)){Place(selectedFence,scene,group,point,1f,90,Mat("Madeira_Cerca",new Color(.40f,.24f,.12f)));details++;}
      var prop=furnishings[i];if(prop&&FindGround(scene,player.spawn+forward*(6+i*2)+right*7,out point)){Place(prop,scene,group,point,.82f,i*30,Mat("Madeira_Adereco",new Color(.48f,.28f,.14f)));details++;}
     }
    }
    int corrected=0;
    foreach(var renderer in All<Renderer>(scene).Where(r=>r.enabled&&r.gameObject.activeInHierarchy)){
     var materials=renderer.sharedMaterials;bool changed=false;
     for(int k=0;k<materials.Length;k++){
      var original=materials[k];
      if(!original||Compatible(original))continue;
      materials[k]=ConvertMaterial(original,null);changed=true;corrected++;
      log.Add("URP "+world+" / "+renderer.name+": "+original.name+" ("+original.shader?.name+")");
     }
     if(changed)renderer.sharedMaterials=materials;
    }
    if(pickups<1)throw new Exception(world+": sem coletáveis posicionados");
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    log.Add($"{world}: {roads} caminhos; {pickups} coletáveis; {details} adereços; {animals} animais URP; {corrected} materiais corrigidos na cena; lampião de mão: {night}");
   }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
  }
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
  AssetDatabase.SaveAssets();log.Add("Roadside: "+(fence?AssetDatabase.GetAssetPath(fence):"não importado"));log.Add("Medieval: "+string.Join(", ",furnishings.Where(x=>x).Select(AssetDatabase.GetAssetPath)));log.Add("Backup: "+backup);File.WriteAllLines(Root+"AcabamentoReport.txt",log);
 }
 static GameObject FindPack(string folder,string item){
  return AssetDatabase.FindAssets("t:Prefab").Select(AssetDatabase.GUIDToAssetPath)
   .Where(p=>p.IndexOf(folder,StringComparison.OrdinalIgnoreCase)>=0&&Path.GetFileNameWithoutExtension(p).IndexOf(item,StringComparison.OrdinalIgnoreCase)>=0)
   .Select(AssetDatabase.LoadAssetAtPath<GameObject>).FirstOrDefault(x=>x&&x.GetComponentInChildren<MeshRenderer>());
 }
 static bool FindGround(Scene scene,Vector3 p,out Vector3 ground){
  foreach(var h in Physics.RaycastAll(p+Vector3.up*3,Vector3.down,8,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).OrderBy(h=>h.distance)){
   if(h.transform.gameObject.scene!=scene||h.normal.y<.65f||!(h.collider is MeshCollider)||Mathf.Abs(h.point.y-p.y)>3.4f)continue;
   ground=h.point;return true;
  }
  ground=default;return false;
 }
 static Transform Place(GameObject asset,Scene scene,Transform parent,Vector3 point,float height,float yaw,Material replacement){
  var wrapper=new GameObject(asset.name+" • detalhe").transform;wrapper.SetParent(parent,false);wrapper.position=point;
  var g=(GameObject)PrefabUtility.InstantiatePrefab(asset,scene);g.transform.SetParent(wrapper,false);
  foreach(var c in g.GetComponentsInChildren<Collider>())c.enabled=false;
  var rs=g.GetComponentsInChildren<Renderer>();if(rs.Length==0)return wrapper;
  var bounds=rs[0].bounds;foreach(var r in rs){bounds.Encapsulate(r.bounds);
   r.sharedMaterials=r.sharedMaterials.Select(m=>m&&Compatible(m)?m:ConvertMaterial(m,replacement)).ToArray();}
  float scale=height/Mathf.Max(.001f,bounds.size.y);wrapper.localScale*=scale;
  g.transform.position-=new Vector3(bounds.center.x-point.x,bounds.min.y-point.y,bounds.center.z-point.z)*scale;
  wrapper.rotation=Quaternion.Euler(0,yaw,0);return wrapper;
 }
 static bool Compatible(Material m){
  if(!m||!m.shader||!m.shader.isSupported||m.shader.name.StartsWith("Hidden/InternalError"))return false;
  var pipeline=m.GetTag("RenderPipeline",false,"");
  return pipeline.StartsWith("Universal",StringComparison.Ordinal)||m.shader.name.StartsWith("Universal Render Pipeline/",StringComparison.Ordinal);
 }
 static Material ConvertMaterial(Material original,Material fallback){
  if(!original)return fallback?fallback:Mat("URP_Ausente",new Color(.52f,.39f,.27f));
  AssetDatabase.TryGetGUIDAndLocalFileIdentifier(original,out string guid,out long fileId);
  if(string.IsNullOrEmpty(guid))return fallback?fallback:Mat("URP_Ausente",new Color(.52f,.39f,.27f));
  var output=Root+"LowPoly/URP_"+guid+"_"+fileId+".mat";
  var result=AssetDatabase.LoadAssetAtPath<Material>(output);
  if(result)return result;
  result=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=original.name+" URP"};
  var texture=original.HasProperty("_BaseMap")?original.GetTexture("_BaseMap"):original.HasProperty("_MainTex")?original.GetTexture("_MainTex"):null;
  result.SetTexture("_BaseMap",texture);
  result.color=original.HasProperty("_BaseColor")?original.GetColor("_BaseColor"):original.HasProperty("_Color")?original.GetColor("_Color"):fallback?fallback.color:Color.white;
  if(original.HasProperty("_MainTex")){result.SetTextureScale("_BaseMap",original.GetTextureScale("_MainTex"));result.SetTextureOffset("_BaseMap",original.GetTextureOffset("_MainTex"));}
  if(original.HasProperty("_Mode")&&Mathf.RoundToInt(original.GetFloat("_Mode"))==1){
   result.SetFloat("_AlphaClip",1);result.SetFloat("_Cutoff",original.HasProperty("_Cutoff")?original.GetFloat("_Cutoff"):.5f);
   result.EnableKeyword("_ALPHATEST_ON");result.renderQueue=(int)UnityEngine.Rendering.RenderQueue.AlphaTest;
  }
  result.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(result,output);return result;
 }
 internal static Transform Lantern(Transform parent){
  var g=new GameObject("Lampião de mão").transform;g.SetParent(parent,false);
  var iron=Mat("Lampiao_Ferro",new Color(.16f,.11f,.07f));
  var flame=Mat("Lampiao_Chama",new Color(1,.56f,.13f),true);
  Part(g,PrimitiveType.Cylinder,"Base",Vector3.down*.09f,new Vector3(.24f,.026f,.24f),iron,Quaternion.identity);
  Part(g,PrimitiveType.Cylinder,"Tampa",Vector3.up*.09f,new Vector3(.25f,.027f,.25f),iron,Quaternion.identity);
  Part(g,PrimitiveType.Sphere,"Chama",Vector3.zero,new Vector3(.095f,.15f,.095f),flame,Quaternion.identity);
  foreach(float x in new[]{-.085f,.085f})foreach(float z in new[]{-.085f,.085f})
   Part(g,PrimitiveType.Cube,"Grade",new Vector3(x,0,z),new Vector3(.023f,.18f,.023f),iron,Quaternion.identity);
  Part(g,PrimitiveType.Cube,"Alça",Vector3.up*.127f,new Vector3(.035f,.11f,.035f),iron,Quaternion.identity);
  var source=new GameObject("Luz do lampião");source.transform.SetParent(g,false);source.transform.localPosition=new Vector3(0,.28f,.65f);var light=source.AddComponent<Light>();light.type=LightType.Point;light.color=new Color(1,.75f,.45f);light.intensity=1.8f;light.range=13;light.renderMode=LightRenderMode.ForcePixel;
  return g;
 }
 static void Part(Transform parent,PrimitiveType type,string name,Vector3 p,Vector3 scale,Material m,Quaternion rotation){
  var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=scale;g.transform.localRotation=rotation;
  Object.DestroyImmediate(g.GetComponent<Collider>());g.GetComponent<Renderer>().sharedMaterial=m;
 }
}
}
