using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace SertaoExploravel {
public static class SertaoSceneBuilder {
 const string Root="Assets/SertaoExploravel/";
 [MenuItem("Tools/Sertao Exploravel/Criar cena de teste")]
 public static void Build(){
  if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  AssetDatabase.Refresh();
  var importer=(ModelImporter)AssetImporter.GetAtPath(Root+"Models/SertaoExploravel.fbx");
  importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;importer.isReadable=true;importer.SaveAndReimport();
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var source=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Models/SertaoExploravel.fbx");
  if(!source)throw new Exception("FBX nao importado");
  var world=(GameObject)PrefabUtility.InstantiatePrefab(source);world.name="Sertao • geometria editavel";
  // Unpack once in the editor. No generator runs when the game starts.
  PrefabUtility.UnpackPrefabInstance(world,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
  Directory.CreateDirectory(Root+"Materials");var renderers=world.GetComponentsInChildren<MeshRenderer>();
  var mats=new System.Collections.Generic.Dictionary<string,Material>();
  foreach(var r in renderers){var slots=r.sharedMaterials;
   for(int i=0;i<slots.Length;i++){var old=slots[i];if(!old)continue;string n=old.name;
    if(!mats.TryGetValue(n,out var material)){
     string p=Root+"Materials/"+n+".mat";material=AssetDatabase.LoadAssetAtPath<Material>(p);
     if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.name=n;AssetDatabase.CreateAsset(material,p);}
     material.color=old.HasProperty("_Color")?old.color:Color.gray;material.SetFloat("_Smoothness",.08f);material.SetFloat("_Cull",0);mats[n]=material;
    }slots[i]=material;
   }r.sharedMaterials=slots;
   if(r.name.StartsWith("COL_")){var c=r.gameObject.AddComponent<MeshCollider>();c.sharedMesh=r.GetComponent<MeshFilter>().sharedMesh;}
   GameObjectUtility.SetStaticEditorFlags(r.gameObject,StaticEditorFlags.BatchingStatic|StaticEditorFlags.OccluderStatic|StaticEditorFlags.OccludeeStatic);
  }
  var sun=new GameObject("Sol do sertao").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=2.2f;sun.color=new Color(1,.88f,.70f);sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(43,-35,0);
  RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.61f,.70f,.78f);RenderSettings.ambientEquatorColor=new Color(.50f,.40f,.28f);RenderSettings.ambientGroundColor=new Color(.25f,.20f,.14f);RenderSettings.sun=sun;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=new Color(.71f,.70f,.59f);RenderSettings.fogStartDistance=70;RenderSettings.fogEndDistance=190;
  var player=new GameObject("Explorador de teste");player.transform.position=new Vector3(-4,2,39);player.transform.rotation=Quaternion.Euler(0,180,0);
  var cc=player.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.3f;cc.center=new Vector3(0,.9f,0);cc.stepOffset=.4f;cc.slopeLimit=48;
  var cam=new GameObject("Main Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.SetParent(player.transform,false);cam.transform.localPosition=new Vector3(0,1.6f,0);cam.fieldOfView=68;cam.farClipPlane=300;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.58f,.73f,.82f);cam.gameObject.AddComponent<AudioListener>();
  var data=cam.GetUniversalAdditionalCameraData();data.SetRenderer(1);data.renderShadows=true;
  var explorer=player.AddComponent<SertaoExplorer>();explorer.view=cam;
  var landmarks=new GameObject("Pontos de referencia");
  string[] names={"Vila","Capela","Acude","Curral","Mirante"};Vector3[] points={new Vector3(-4,2,8),new Vector3(-26,2,-20),new Vector3(19,2,-25),new Vector3(15,2,20),new Vector3(38,4,-34)};
  for(int i=0;i<points.Length;i++){var g=new GameObject(names[i]);g.transform.SetParent(landmarks.transform);g.transform.position=points[i];}
  Directory.CreateDirectory("Assets/Angico/Scenes/3D/Prototipos");EditorSceneManager.SaveScene(scene,"Assets/Angico/Scenes/3D/Prototipos/SertaoExploravel_Teste.unity");AssetDatabase.SaveAssets();Physics.SyncTransforms();
  int hits=0;foreach(var p in points)if(Physics.Raycast(p+Vector3.up*30,Vector3.down,100))hits++;
  if(hits!=points.Length)throw new Exception("Falha de solo nos pontos: "+hits);
  long triangles=world.GetComponentsInChildren<MeshFilter>().Sum(m=>(long)m.sharedMesh.triangles.Length/3);
  string report="PASS: FBX importado; "+renderers.Length+" meshes; "+triangles+" triangulos; "+mats.Count+" materiais URP; "+world.GetComponentsInChildren<MeshCollider>().Length+" colisores; solo validado em "+hits+" pontos.\nCena salva sem gerador em runtime.\n";
  File.WriteAllText(Root+"Validation.txt",report);Debug.Log("SERTAO_VALIDATION "+report);
 }
 public static void BuildAndTest(){Build();SessionState.SetBool("SertaoPlayTest",true);EditorApplication.EnterPlaymode();}
}
[InitializeOnLoad]public static class SertaoPlayValidation {
 static int frames;static SertaoPlayValidation(){EditorApplication.update+=Tick;}
 static void Tick(){if(!SessionState.GetBool("SertaoPlayTest",false)||!EditorApplication.isPlaying)return;if(++frames<180)return;
  var player=UnityEngine.Object.FindFirstObjectByType<SertaoExplorer>();var controller=player?player.GetComponent<CharacterController>():null;
  bool ok=player&&controller&&controller.isGrounded&&player.transform.position.y>-.8f&&player.transform.position.y<1;
  File.AppendAllText("Assets/SertaoExploravel/Validation.txt","Play Mode 180 frames: "+(ok?"PASS":"FAIL")+"; player="+(player?player.transform.position.ToString():"missing")+"; grounded="+(controller&&controller.isGrounded)+"\n");
  SessionState.SetBool("SertaoPlayTest",false);EditorApplication.Exit(ok?0:2);
 }
}
}
