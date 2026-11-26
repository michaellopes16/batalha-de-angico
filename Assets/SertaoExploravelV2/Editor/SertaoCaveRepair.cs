using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace SertaoExploravelV2 {
public static class SertaoCaveRepair {
 const string Root="Assets/SertaoExploravelV2/",Path="Assets/Angico/Scenes/3D/CavernaDoEco.unity",Request=Root+"Editor/CaveRepairRequested.txt";
 [InitializeOnLoadMethod] static void Init(){EditorApplication.update+=Tick;}
 static void Tick(){if(!File.Exists(Request)||!File.Exists(Path)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;File.Delete(Request);Repair();}
 [MenuItem("Tools/Sertao Exploravel V2/Corrigir piso e candeeiros da caverna")]
 public static void Repair(){
  var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(Path);bool opened=!scene.isLoaded;if(opened)scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);
  try{SceneManager.SetActiveScene(scene);Apply(scene);EditorSceneManager.SaveScene(scene);File.WriteAllText(Root+"CaveRepairReport.txt","PASS: coordenadas FBX corrigidas; piso em setores com colisao para cima; inicio sobre o solo; candeeiro pessoal e trilha iluminada.\n");Debug.Log("CAVE_REPAIR_PASS");}
  catch(Exception e){File.WriteAllText(Root+"CaveRepairReport.txt",e.ToString());Debug.LogException(e);}
  finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);if(opened)EditorSceneManager.CloseScene(scene,true);}
 }
 static T[] All<T>(Scene scene) where T:Component{return scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();}
 static Material Material(string name,Color color,bool emission=false){string path=Root+"Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}m.color=color;if(emission){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*3);}return m;}
 static GameObject Part(Transform parent,string name,Vector3 p,Vector3 scale,Material material){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=scale;UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());g.GetComponent<MeshRenderer>().sharedMaterial=material;return g;}
 static Light Flame(Transform root,float intensity,float range){var g=new GameObject("Luz quente do candeeiro");g.transform.SetParent(root,false);g.transform.localPosition=Vector3.up*.12f;var l=g.AddComponent<Light>();l.type=LightType.Point;l.intensity=intensity;l.range=range;l.color=new Color(1,.68f,.30f);l.renderMode=LightRenderMode.ForcePixel;l.shadows=LightShadows.None;return l;}
 static void Lantern(Transform parent,string name,Vector3 p,bool handheld){
  var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=p;
  var metal=Material("Candeeiro_Ferro",new Color(.12f,.085f,.045f));var glow=Material("Candeeiro_Chama",new Color(1,.63f,.16f),true);
  Part(g.transform,"Base",new Vector3(0,-.15f,0),new Vector3(.25f,.07f,.25f),metal);Part(g.transform,"Chama",Vector3.zero,new Vector3(.10f,.22f,.10f),glow);Part(g.transform,"Tampa",new Vector3(0,.20f,0),new Vector3(.28f,.06f,.28f),metal);
  foreach(float x in new[]{-.10f,.10f})foreach(float z in new[]{-.10f,.10f})Part(g.transform,"Haste",new Vector3(x,.025f,z),new Vector3(.025f,.33f,.025f),metal);
  Part(g.transform,"Alca",new Vector3(0,.29f,0),new Vector3(.12f,.12f,.025f),metal);Flame(g.transform,handheld?5:4,handheld?19:15);
  if(handheld){var f=new GameObject("Luz para o caminho").AddComponent<Light>();f.transform.SetParent(g.transform,false);f.type=LightType.Spot;f.range=27;f.spotAngle=95;f.innerSpotAngle=65;f.intensity=7;f.color=new Color(1,.78f,.50f);f.shadows=LightShadows.None;f.renderMode=LightRenderMode.ForcePixel;}
 }
 public static void Apply(Scene scene){
  Directory.CreateDirectory(Root+"Materials");Directory.CreateDirectory(Root+"Generated/CaveFloor");
  AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
  var floor=All<MeshFilter>(scene).First(m=>m.name=="COL_Caverna_solo");var existing=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Piso seguro da caverna");
  if(!existing){
   var parent=new GameObject("Piso seguro da caverna");var source=floor.sharedMesh;var verts=source.vertices;var materials=floor.GetComponent<MeshRenderer>().sharedMaterials;var buckets=new Dictionary<string,List<Vector3>>();
   for(int sub=0;sub<source.subMeshCount;sub++){var indices=source.GetTriangles(sub);for(int i=0;i<indices.Length;i+=3){var a=floor.transform.TransformPoint(verts[indices[i]]);var b=floor.transform.TransformPoint(verts[indices[i+1]]);var c=floor.transform.TransformPoint(verts[indices[i+2]]);if(Vector3.Cross(b-a,c-a).y<0){var t=b;b=c;c=t;}var center=(a+b+c)/3;string key=Mathf.FloorToInt(center.x/12)+"_"+Mathf.FloorToInt(center.z/12)+"_"+sub;if(!buckets.TryGetValue(key,out var list)){list=new List<Vector3>();buckets[key]=list;}list.Add(a);list.Add(b);list.Add(c);}}
   foreach(var pair in buckets){var mesh=new Mesh();mesh.name="SoloSeguro_"+pair.Key;mesh.SetVertices(pair.Value);mesh.SetTriangles(Enumerable.Range(0,pair.Value.Count).ToArray(),0);mesh.RecalculateNormals();mesh.RecalculateBounds();string path=Root+"Generated/CaveFloor/"+mesh.name+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old){EditorUtility.CopySerialized(mesh,old);UnityEngine.Object.DestroyImmediate(mesh);mesh=old;}else AssetDatabase.CreateAsset(mesh,path);
    var g=new GameObject(mesh.name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));g.transform.SetParent(parent.transform,false);g.GetComponent<MeshFilter>().sharedMesh=mesh;g.GetComponent<MeshCollider>().sharedMesh=mesh;int sub=int.Parse(pair.Key.Split('_').Last());g.GetComponent<MeshRenderer>().sharedMaterial=materials[Mathf.Min(sub,materials.Length-1)];}
  }
  floor.GetComponent<MeshRenderer>().enabled=false;foreach(var c in floor.GetComponents<Collider>())c.enabled=false;Physics.SyncTransforms();
  var def=JsonUtility.FromJson<V2World>(File.ReadAllText(Root+"Models/CavernaDoEco/CavernaDoEco.json"));var lights=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Luzes do ambiente");if(lights){var all=lights.GetComponentsInChildren<Light>();for(int i=0;i<Mathf.Min(all.Length,def.lights.Length);i++){var d=def.lights[i];all[i].transform.position=new Vector3(d.x,d.y,d.z);all[i].intensity=d.range>20?3.5f:4;all[i].renderMode=LightRenderMode.ForcePixel;}}
  var rp=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;int rendererIndex=-1;if(rp){var so=new SerializedObject(rp);var list=so.FindProperty("m_RendererDataList");for(int i=0;i<list.arraySize;i++){var r=list.GetArrayElementAtIndex(i).objectReferenceValue as UniversalRendererData;if(!r)continue;var settings=new SerializedObject(r);settings.FindProperty("m_RenderingMode").intValue=2;settings.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(r);rendererIndex=i;break;}}
  var player=All<SertaoV2Explorer>(scene).Single();var cc=player.GetComponent<CharacterController>();var start=def.spawn.Position;var colliders=All<MeshCollider>(scene).Where(c=>c.name.StartsWith("SoloSeguro_")).ToArray();RaycastHit best=new RaycastHit();bool found=false;
  foreach(var c in colliders)if(c.Raycast(new Ray(start+Vector3.up,Vector3.down),out var hit,15)&&(!found||hit.point.y>best.point.y)){best=hit;found=true;}
  if(!found)throw new Exception("Ponto inicial sem piso seguro: "+start);start.y=best.point.y+.08f;cc.enabled=false;player.transform.position=start;player.spawn=start;cc.enabled=true;player.transform.rotation=Quaternion.LookRotation(new Vector3(-39,0,-16));
  var camera=player.view;if(rendererIndex>=0)camera.GetUniversalAdditionalCameraData().SetRenderer(rendererIndex);
  foreach(var t in camera.transform.Cast<Transform>().ToArray())if(t.name=="Candeeiro pessoal"||t.name=="Lampiao do explorador")UnityEngine.Object.DestroyImmediate(t.gameObject);
  Lantern(camera.transform,"Candeeiro pessoal",new Vector3(.38f,-.34f,.70f),true);
  var oldRoute=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Candeeiros do caminho");if(oldRoute)UnityEngine.Object.DestroyImmediate(oldRoute);var route=new GameObject("Candeeiros do caminho");
  Vector3[] nodes={new Vector3(82,0,45),new Vector3(43,0,29),new Vector3(26,0,-20),new Vector3(-20,0,-35),new Vector3(-65,0,-31),new Vector3(-82,0,15),new Vector3(-25,0,44),new Vector3(16,0,47),new Vector3(43,0,29)};
  var segments=new List<(Vector3,Vector3)>();for(int i=0;i<nodes.Length-1;i++)segments.Add((nodes[i],nodes[i+1]));segments.Add((nodes[2],new Vector3(73,0,-31)));segments.Add((nodes[6],new Vector3(-40,0,65)));int number=0;
  foreach(var segment in segments){var d=segment.Item2-segment.Item1;int count=Mathf.CeilToInt(d.magnitude/9);var side=Vector3.Cross(Vector3.up,d.normalized)*2.5f;for(int i=0;i<count;i++){var pos=Vector3.Lerp(segment.Item1,segment.Item2,(i+.4f)/count)+side;bool grounded=false;foreach(var c in colliders)if(c.Raycast(new Ray(pos+Vector3.up*3,Vector3.down),out var hit,12)){pos.y=hit.point.y;grounded=true;break;}if(!grounded)continue;var post=new GameObject("Poste "+(++number));post.transform.SetParent(route.transform);post.transform.position=pos;Part(post.transform,"Suporte",new Vector3(0,.7f,0),new Vector3(.07f,1.4f,.07f),Material("Candeeiro_Ferro",new Color(.12f,.085f,.045f)));Lantern(post.transform,"Candeeiro",Vector3.up*1.55f,false);}}
  RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.22f,.19f,.27f);RenderSettings.ambientEquatorColor=new Color(.15f,.12f,.17f);RenderSettings.ambientGroundColor=new Color(.10f,.08f,.11f);RenderSettings.fogStartDistance=55;RenderSettings.fogEndDistance=135;
  AssetDatabase.SaveAssets();Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(scene);
 }
}
}
