using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SertaoExploravelV2.Ecos;
using Object=UnityEngine.Object;
using UnityEngine.Rendering.Universal;
[InitializeOnLoad]public static class MariolaAnimationCheck {
 const string Marker="Assets/AngicoShared/CheckMariolaAnimation.txt";
 static MariolaAnimationCheck(){EditorApplication.update+=Tick;}
 static void Tick(){if(!File.Exists(Marker)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;File.Delete(Marker);Run();}
 static void Run(){
  string folder="Documentation/Verification/Mariola";Directory.CreateDirectory(folder);
  var setup=EditorSceneManager.GetSceneManagerSetup();
  string scenePath="Assets/AngicoShared/MariolaAnimationTest.unity";
  try {
   if(Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))throw new Exception("Save open scene before check");
   var source=EditorSceneManager.OpenScene("Assets/Angico/Scenes/3D/TrilhasDoSertao.unity");
   var a=Object.FindFirstObjectByType<EchoAvatarVariants>();
   var original=a.femaleHuman.transform.parent.gameObject;
   var avatar=Object.Instantiate(original);avatar.transform.SetParent(null);avatar.SetActive(true);
   var model=avatar.GetComponentsInChildren<Transform>(true).First(t=>t.name==a.femaleHuman.name).gameObject;model.SetActive(true);
   var clips=new[]{a.femaleIdle,a.femaleWalk,a.femaleRun,a.femaleJump,a.femaleOwnHurt,a.femaleKnife,a.femaleSling,a.femaleDeath};
   
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
   SceneManager.MoveGameObjectToScene(avatar,scene); EditorSceneManager.CloseScene(source,true); SceneManager.SetActiveScene(scene);
   avatar.transform.position=Vector3.zero;
   var probe=new GameObject("Finite runtime animation test").AddComponent<MariolaAnimationProbe>();probe.model=model;probe.clips=clips;
   var camera=new GameObject("Camera").AddComponent<Camera>();camera.GetUniversalAdditionalCameraData().SetRenderer(1);camera.transform.position=new Vector3(3,1.7f,3);camera.transform.LookAt(new Vector3(0,.9f,0));camera.backgroundColor=new Color(.18f,.21f,.25f);
   var light=new GameObject("Light").AddComponent<Light>();light.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(40,-30,0);light.intensity=2;
   EditorSceneManager.SaveScene(scene,scenePath);
   var build=BuildPipeline.BuildPlayer(new[]{scenePath},Path.GetFullPath("BuildReports/MariolaPlayer/Mariola.exe"),BuildTarget.StandaloneWindows64,BuildOptions.Development);
   File.WriteAllText(folder+"/Build.txt",build.summary.result+" errors="+build.summary.totalErrors);
  }catch(Exception e){File.WriteAllText(folder+"/Build.txt","FAIL "+e);Debug.LogException(e);}
  finally{EditorSceneManager.RestoreSceneManagerSetup(setup);AssetDatabase.DeleteAsset(scenePath);}
 }
}


