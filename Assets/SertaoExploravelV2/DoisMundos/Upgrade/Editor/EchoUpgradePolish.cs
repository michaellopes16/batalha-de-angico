using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace SertaoExploravelV2.Ecos {
[InitializeOnLoad]public static class EchoUpgradePolish {
 const string Root="Assets/SertaoExploravelV2/DoisMundos/Upgrade/";
 static EchoUpgradePolish(){EditorApplication.update+=Poll;}
 static void Poll(){if(!File.Exists(Root+"Polish.txt")||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;try{var action=File.ReadAllText(Root+"Polish.txt").Trim();File.Delete(Root+"Polish.txt");if(action=="open"){string path="Assets/Angico/Scenes/3D/Prototipos/EcosDoUmbuzeiro.unity";bool dirty=Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty);if(!dirty)EditorSceneManager.OpenScene(path,OpenSceneMode.Single);return;}Apply();}catch(System.Exception e){File.WriteAllText(Root+"PolishReport.txt","FAIL "+e);Debug.LogException(e);}}
 static Bounds Bounds(Transform g){var rs=g.GetComponentsInChildren<Renderer>(true);var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return b;}
 static void Apply(){string path="Assets/Angico/Scenes/3D/Prototipos/EcosDoUmbuzeiro.unity";var scene=SceneManager.GetSceneByPath(path);if(!scene.isLoaded)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);var w=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EchoWorld>(true)).Single();
  var dagger=w.knife.GetChild(0);w.knife.gameObject.SetActive(true);var b=Bounds(dagger);float before=Mathf.Max(b.size.x,b.size.y,b.size.z);dagger.localScale*=.32f/Mathf.Max(.001f,before);dagger.localPosition=Vector3.zero;dagger.localRotation=Quaternion.identity;b=Bounds(dagger);if(b.size.z>b.size.y&&b.size.z>b.size.x)dagger.localRotation=Quaternion.Euler(-90,0,0);else if(b.size.x>b.size.y)dagger.localRotation=Quaternion.Euler(0,0,90);b=Bounds(dagger);var local=w.knife.InverseTransformPoint(b.center);dagger.localPosition+=new Vector3(-local.x,.11f-local.y,-local.z);b=Bounds(dagger);float after=Mathf.Max(b.size.x,b.size.y,b.size.z);w.knife.gameObject.SetActive(false);
  var points=w.GetComponentsInChildren<EchoLogicPuzzle>(true).Select(p=>p.transform.position).Concat(new[]{w.player.spawn,w.well.position}).ToArray();int cleared=0;
  foreach(var renderer in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Renderer>(true)).ToArray()){
   if(!renderer.gameObject.activeInHierarchy||renderer.transform.IsChildOf(w.transform)||renderer.transform.IsChildOf(w.player.transform)||renderer.transform.IsChildOf(w.fantasyScenery.transform))continue;var rb=renderer.bounds;if(Mathf.Max(rb.size.x,rb.size.z)>9||rb.size.y>9||rb.size.y<.18f)continue;
   if(points.Any(p=>rb.Intersects(new Bounds(p+Vector3.up*1.5f,new Vector3(8,4,8))))){renderer.gameObject.SetActive(false);cleared++;}
  }
  foreach(var collider in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Collider>(true)).ToArray()){
   if(!collider.gameObject.activeInHierarchy||collider.transform.IsChildOf(w.transform)||collider.transform.IsChildOf(w.player.transform)||collider.transform.IsChildOf(w.fantasyScenery.transform))continue;var cb=collider.bounds;if(Mathf.Max(cb.size.x,cb.size.z)>9||cb.size.y>9||cb.size.y<.2f)continue;if(points.Any(p=>cb.Intersects(new Bounds(p+Vector3.up*1.4f,new Vector3(8,3,8))))){collider.gameObject.SetActive(false);cleared++;}
  }
  foreach(var puzzle in w.GetComponentsInChildren<EchoLogicPuzzle>(true).Where(p=>p.kind==2))foreach(Transform wall in puzzle.transform){if(wall.name!="Borda do tabuleiro")continue;var at=wall.localPosition;if((Mathf.Abs(at.x+2.6f)<.1f&&Mathf.Abs(at.z)<.1f)||(Mathf.Abs(at.z+2.6f)<.1f&&Mathf.Abs(at.x)<.1f))wall.gameObject.SetActive(false);}
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);File.WriteAllText(Root+"PolishReport.txt","PASS Dagger: maior dimensão "+before.ToString("F3")+" → "+after.ToString("F3")+" m; encaixe na mão ajustado. Objetos antigos removidos das áreas de puzzle e início: "+cleared);
 }
}
}
