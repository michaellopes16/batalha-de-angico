using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace SertaoExploravelV2.Ecos {
[InitializeOnLoad]public static class MariolaSetup {
 const string Root="Assets/SertaoExploravelV2/DoisMundos/Upgrade/",ScenePath="Assets/Angico/Scenes/3D/Prototipos/EcosDoUmbuzeiro.unity";
 static MariolaSetup(){EditorApplication.update+=Poll;}
 static void Poll(){if(!File.Exists(Root+"Mariola.txt")||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;try{string action=File.ReadAllText(Root+"Mariola.txt").Trim();File.Delete(Root+"Mariola.txt");if(action=="open"){if(!Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))EditorSceneManager.OpenScene(ScenePath);return;}Apply();}catch(Exception e){File.WriteAllText(Root+"MariolaReport.txt","FAIL "+e);Debug.LogException(e);}}
 static void Apply(){var path=Directory.GetFiles(Root+"Models/MariolaCompleta","*All_animation.fbx").Single().Replace('\\','/');var importer=AssetImporter.GetAtPath(path)as ModelImporter;if(importer.animationType!=ModelImporterAnimationType.Generic){importer.animationType=ModelImporterAnimationType.Generic;importer.importAnimation=true;importer.SaveAndReimport();}
  var clips=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview")).ToArray();File.WriteAllLines(Root+"MariolaClipInventory.txt",clips.Select(c=>c.name+" | "+c.length));
  var scene=SceneManager.GetSceneByPath(ScenePath);if(!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);var previous=SceneManager.GetActiveScene();SceneManager.SetActiveScene(scene);
  try{var w=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EchoWorld>(true)).Single();var a=w.GetComponent<EchoAvatarVariants>();
   if(!a.femaleHuman.name.Contains("All_animation")){
    EditorSceneManager.SaveScene(scene,Root+"AntesMariola.unity",true);Object.DestroyImmediate(a.femaleHuman);var wrapper=new GameObject("Mariola • escala e apoio").transform;wrapper.SetParent(w.player.characters.humanoid,false);var model=PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path),scene)as GameObject;model.transform.SetParent(wrapper,false);a.femaleHuman=model;
    var rs=model.GetComponentsInChildren<Renderer>();var bounds=rs[0].bounds;foreach(var renderer in rs)bounds.Encapsulate(renderer.bounds);float scale=1.7f/bounds.size.y;wrapper.localScale=Vector3.one*scale;wrapper.position-=new Vector3(bounds.center.x-wrapper.position.x,bounds.min.y-wrapper.position.y,bounds.center.z-wrapper.position.z)*scale;
    var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Path.ChangeExtension(path,".png"));mat.SetFloat("_Smoothness",.12f);string mp=Root+"Models/MariolaCompleta/Mariola.mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(mp);if(existing){Object.DestroyImmediate(mat);mat=existing;}else AssetDatabase.CreateAsset(mat,mp);foreach(var renderer in rs)renderer.sharedMaterials=renderer.sharedMaterials.Select(_=>mat).ToArray();foreach(var animator in model.GetComponentsInChildren<Animator>())animator.enabled=false;
   }
   AnimationClip Find(params string[] keys)=>clips.FirstOrDefault(c=>keys.Any(k=>c.name.Equals(k,StringComparison.OrdinalIgnoreCase)))??clips.FirstOrDefault(c=>keys.Any(k=>c.name.IndexOf(k,StringComparison.OrdinalIgnoreCase)>=0));
   a.femaleWalk=Copy(Find("Walking","Walk"),"Mariola_Walking");a.femaleRun=Copy(Find("Running","Run"),"Mariola_Running");a.femaleIdle=Copy(Find("Idle","Breathing"),"Mariola_Idle");
   a.femaleOwnHurt=Copy(Find("Hit_Reaction","Hit Reaction","Hurt"),"Mariola_Hit_Reaction");a.femaleHurt=a.femaleOwnHurt;
   a.femaleJump=Copy(Find("Jump","Jumping","_01a1b7ce"),"Mariola_Jump");a.femaleDeath=Copy(Find("Dying","Death","Stand_To_Side_Lying"),"Mariola_Death");
   a.femaleKnife=Copy(Find("Melee","Slash","Attack"),"Mariola_Faca");a.femaleSling=Copy(Find("Slingshot","Ranged","Shoot","_01a1b7f2"),"Mariola_Baladeira");
   if(!a.femaleWalk||!a.femaleRun)throw new Exception("Clipes de caminhada/corrida não encontrados; veja inventário.");
   if(!a.femaleIdle){a.femaleIdle=Still(a.femaleOwnHurt??a.femaleWalk);}
   a.femaleHand=a.femaleHuman.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name.EndsWith("RightHand"));a.femaleHuman.SetActive(false);a.femaleSphere.SetActive(false);
   var lessons=w.GetComponent<EchoWorldLessons>();if(!lessons)lessons=w.gameObject.AddComponent<EchoWorldLessons>();lessons.world=w;lessons.puzzles=w.GetComponentsInChildren<EchoLogicPuzzle>(true).OrderBy(p=>p.kind).ToArray();lessons.cyan=Mat("Luz da demonstração",new Color(.1f,.75f,.85f));lessons.gold=Mat("Toque da demonstração",new Color(1,.65f,.15f));lessons.red=Mat("Alvo da demonstração",new Color(.85f,.1f,.12f));
   w.player.ResetVisualGrounding();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllText(Root+"MariolaReport.txt","PASS pacote All_animation instalado. Walk="+a.femaleWalk.name+", Run="+a.femaleRun.name+", Hurt="+(a.femaleOwnHurt?a.femaleOwnHurt.name:"fallback")+". Seleção vinculada e cinco demonstrações no cenário configuradas.");
  }finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
 }
 static Material Mat(string name,Color color){var path=Root+"Models/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;m=new Material(Shader.Find("Universal Render Pipeline/Unlit"));m.color=color;AssetDatabase.CreateAsset(m,path);return m;}
 static AnimationClip Copy(AnimationClip original,string name){if(!original)return null;var c=Object.Instantiate(original);c.name=name;foreach(var binding in AnimationUtility.GetCurveBindings(c)){if(binding.type!=typeof(Transform))continue;if(binding.path==""){AnimationUtility.SetEditorCurve(c,binding,null);continue;}if(binding.path.EndsWith("Hips")&&(binding.propertyName.EndsWith("LocalPosition.x")||binding.propertyName.EndsWith("LocalPosition.z"))){var curve=AnimationUtility.GetEditorCurve(c,binding);AnimationUtility.SetEditorCurve(c,binding,AnimationCurve.Constant(0,c.length,curve.keys[0].value));}}
  string path=Root+"Models/MariolaCompleta/"+name+".anim";var old=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);if(old){EditorUtility.CopySerialized(c,old);Object.DestroyImmediate(c);return old;}AssetDatabase.CreateAsset(c,path);return c;
 }
 static AnimationClip Still(AnimationClip source){var c=Copy(source,"Mariola_Idle");foreach(var b in AnimationUtility.GetCurveBindings(c)){var curve=AnimationUtility.GetEditorCurve(c,b);AnimationUtility.SetEditorCurve(c,b,AnimationCurve.Constant(0,1,curve.Evaluate(0)));}return c;}
}
}
