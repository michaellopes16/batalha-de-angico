using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace SertaoExploravelV2.Ecos {
[InitializeOnLoad] public static class EchoScenePolish {
 const string Root="Assets/SertaoExploravelV2/DoisMundos/";
 static EchoScenePolish(){EditorApplication.update+=Tick;}
 static void Tick(){if(!File.Exists(Root+"Editor/Polir.txt")||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(Root+"Editor/Polir.txt");var s=SceneManager.GetSceneByPath(EchoWorldSetup.ScenePath);if(!s.isLoaded)s=EditorSceneManager.OpenScene(EchoWorldSetup.ScenePath,OpenSceneMode.Additive);var old=SceneManager.GetActiveScene();SceneManager.SetActiveScene(s);
  try {var world=s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EchoWorld>(true)).Single();var p=world.player;Physics.SyncTransforms();if(!SertaoLowPolySetup.Ground(s,new Vector3(25,0,35),out var floor))throw new System.Exception("Sem chão no novo início");p.spawn=floor+Vector3.up*.2f;p.transform.position=p.spawn;p.transform.rotation=Quaternion.identity;
   if(!world.dreamGlow){var g=new GameObject("Luz do elo • Tareco");g.transform.SetParent(p.transform,false);g.transform.localPosition=Vector3.up*1.2f;world.dreamGlow=g.AddComponent<Light>();world.dreamGlow.color=new Color(.25f,.65f,1);world.dreamGlow.intensity=2;world.dreamGlow.range=6;world.dreamGlow.enabled=false;}
   if(!world.fantasyScenery.transform.Find("Ilhas do sonho")){
    var group=new GameObject("Ilhas do sonho").transform;group.SetParent(world.fantasyScenery.transform,false);
    string mp=Root+"Models/RochaSonho.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(mp);if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.color=new Color(.32f,.14f,.55f);mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",new Color(.14f,.05f,.27f));AssetDatabase.CreateAsset(mat,mp);}
    foreach(var at in new[]{new Vector3(22,3,40),new Vector3(34,4,44),new Vector3(38,3,30),new Vector3(16,5,49)}){
     var rock=SertaoLowPolySetup.Place(s,group,"Desert_Boulder",at,2.5f);foreach(var renderer in rock.GetComponentsInChildren<Renderer>())renderer.sharedMaterials=renderer.sharedMaterials.Select(_=>mat).ToArray();rock.gameObject.AddComponent<EchoDreamFloat>();var l=rock.gameObject.AddComponent<Light>();l.color=Color.cyan;l.intensity=3;l.range=8;
    }
   }
   foreach(var floating in world.fantasyScenery.GetComponentsInChildren<EchoDreamFloat>(true)){var rs=floating.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var rr in rs)b.Encapsulate(rr.bounds);float max=Mathf.Max(b.size.x,b.size.y,b.size.z);if(max>4.5f)floating.transform.localScale*=4.5f/max;}world.dreamGlow.intensity=.9f;
   EditorSceneManager.MarkSceneDirty(s);EditorSceneManager.SaveScene(s);AssetDatabase.SaveAssets();File.WriteAllText(Root+"PolishReport.txt","PASS entrada reposicionada na área da missão; iluminação do elo e quatro ilhas flutuantes no mundo encantado.");
  }finally{if(old.IsValid()&&old.isLoaded)SceneManager.SetActiveScene(old);}
 }
}
}
