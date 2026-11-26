using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Angico.PixelWorld;
using SertaoExploravelV2.Ecos;
using Object=UnityEngine.Object;
[InitializeOnLoad] public static class JourneyRefinementSetup {
 const string Marker="Assets/AngicoShared/ApplyJourneyRefinement.txt";
 static readonly List<string> log=new List<string>();
 static JourneyRefinementSetup(){EditorApplication.update+=Tick;}
 [MenuItem("Angico/Melhorias/Aplicar portal, música e colisões")]static void Request(){File.WriteAllText(Marker,"apply");}
 static void Tick(){if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
  File.Delete(Marker);var saved=EditorSceneManager.GetSceneManagerSetup();
  try{EditorSceneManager.SaveOpenScenes();log.Clear();CleanFoxSprites();
   var opening=EditorSceneManager.OpenScene("Assets/Angico/Scenes/Comum/Angico_Abertura.unity");
   var menu=All<AngicoOpening>(opening).Single();menu.music=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SertaoExploravelV2/Audio/trilha2.mp3");if(!menu.music)throw new Exception("Trilha de abertura ausente");EditorSceneManager.MarkSceneDirty(opening);EditorSceneManager.SaveScene(opening);log.Add("PASS abertura usa forró da biblioteca do mundo 3D");
   string prior=File.Exists("Documentation/Verification/JourneyRefinementSetup.txt")?File.ReadAllText("Documentation/Verification/JourneyRefinementSetup.txt"):"";
   foreach(var path in Directory.GetFiles("Assets/Angico/Scenes/3D","*.unity",SearchOption.TopDirectoryOnly)){
    var scene=EditorSceneManager.OpenScene(path);int count=0;var world=All<EchoWorld>(scene).FirstOrDefault();if(!world)continue;
    foreach(var mesh in All<MeshFilter>(scene)){
     if(!mesh.sharedMesh||!mesh.GetComponent<MeshRenderer>()||mesh.GetComponentInParent<CharacterController>()||mesh.GetComponentInParent<EchoBandit>()||mesh.GetComponentInParent<EchoPickup>()||mesh.GetComponentInParent<EchoRegionalPuzzle>())continue;
     var parents=new List<string>();for(var t=mesh.transform;t;t=t.parent)parents.Add(t.name.ToLowerInvariant());string name=string.Join("/",parents);
     string[] solid={"casa","house","church","igreja","rock","stone","rocha","pedra","fence","cerca","wall","muro","bridge","ponte","rampa","ramp","tree","árvore","arvore","cact","barrel","barril","crate","caixote","well","poço","poco","gruta","cave","cabana"};
     string[] effect={"portal","partícula","particle","sinal","luz","light","folha","leaves","grass","grama","lanterna","water","água","agua","reserva","carga","puzzle","mecanismo","círculo","circulo","aviso","efeito","fx"};
     if(!solid.Any(name.Contains)||effect.Any(string.Join("/",parents.Take(2)).Contains))continue;
     var lod=mesh.GetComponentInParent<LODGroup>();
     if(lod){var levels=lod.GetLODs();if(levels.Length>0&&!levels[0].renderers.Contains(mesh.GetComponent<Renderer>())&&levels[0].renderers.Any(r=>r&&r.GetComponents<Collider>().Any(c=>c.enabled&&!c.isTrigger))){foreach(var extra in mesh.GetComponents<MeshCollider>())Object.DestroyImmediate(extra);log.Add("  LOD colisão duplicada removida: "+mesh.name);}}
     if(lod&&lod.GetComponentsInChildren<Collider>(true).Any(c=>c.enabled&&!c.isTrigger&&c.gameObject!=mesh.gameObject))continue;
     if(mesh.GetComponentsInParent<Collider>(true).Any(c=>c.enabled&&!c.isTrigger))continue;
     var r=mesh.GetComponent<Renderer>();if(r.bounds.size.magnitude<.5f||r.bounds.size.magnitude>90)continue;
     var col=mesh.gameObject.AddComponent<MeshCollider>();col.sharedMesh=mesh.sharedMesh;col.convex=false;count++;log.Add("  COLISÃO "+scene.name+" / "+string.Join("/",parents.AsEnumerable().Reverse()));
    }
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);log.Add("PASS "+scene.name+": "+count+" novas colisões; "+All<MeshCollider>(scene).Count(c=>!c.isTrigger&&c.enabled)+" colisores de malha sólidos no cenário");
   }
   AssetDatabase.SaveAssets();Directory.CreateDirectory("Documentation/Verification");File.WriteAllLines("Documentation/Verification/JourneyRefinementSetup.txt",log);Debug.Log("JOURNEY_REFINEMENT_READY");
  }catch(Exception e){Directory.CreateDirectory("Documentation/Verification");File.WriteAllText("Documentation/Verification/JourneyRefinementSetup.txt",string.Join("\n",log)+"\nFAIL "+e);Debug.LogException(e);}
  finally{EditorSceneManager.RestoreSceneManagerSetup(saved);}
 }
 static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 static void CleanFoxSprites(){
  var paths=AssetDatabase.FindAssets("t:Sprite",new[]{"Assets/SertaoPixel/Resources/PixelFoes","Assets/CaatingaLevel/Generated"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>Path.GetFileName(p).StartsWith("Fauna_6_")||Path.GetFileName(p).StartsWith("RaposaRecorteLimpo_")).ToArray();int cropped=0;
  foreach(var path in paths){var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(!sprite||!sprite.texture.isReadable)continue;
   var t=sprite.texture;var rect=sprite.rect;int ox=(int)rect.x,oy=(int)rect.y,w=(int)rect.width,h=(int)rect.height;var pixels=t.GetPixels32();var seen=new bool[w*h];var queue=new Queue<int>();int best=0,minx=0,miny=0,maxx=w-1,maxy=h-1;
   for(int i=0;i<seen.Length;i++){if(seen[i]||pixels[(oy+i/w)*t.width+ox+i%w].a<64)continue;int count=0,l=w,r=0,b=h,u=0;queue.Enqueue(i);seen[i]=true;
    while(queue.Count>0){int p=queue.Dequeue(),x=p%w,y=p/w;count++;l=Mathf.Min(l,x);r=Mathf.Max(r,x);b=Mathf.Min(b,y);u=Mathf.Max(u,y);
     foreach(var d in new[]{-1,1,-w,w}){int n=p+d;if(n<0||n>=seen.Length||Mathf.Abs(n%w-x)>1||seen[n]||pixels[(oy+n/w)*t.width+ox+n%w].a<64)continue;seen[n]=true;queue.Enqueue(n);}
    }if(count>best){best=count;minx=l;maxx=r;miny=b;maxy=u;}
   }
   if(best<50)continue;minx=Mathf.Max(0,minx-1);miny=Mathf.Max(0,miny-1);maxx=Mathf.Min(w-1,maxx+1);maxy=Mathf.Min(h-1,maxy+1);
   var clean=new Rect(ox+minx,oy+miny,maxx-minx+1,maxy-miny+1);
   if(clean==rect)continue;
   var replacement=Sprite.Create(t,clean,new Vector2(.5f,0),sprite.pixelsPerUnit,0,SpriteMeshType.FullRect);replacement.name=sprite.name;EditorUtility.CopySerialized(replacement,sprite);EditorUtility.SetDirty(sprite);Object.DestroyImmediate(replacement);cropped++;log.Add("  FRAME "+path+" "+rect+" → "+clean);
  }log.Add("PASS "+cropped+" recortes da raposa revisados sem alterar a folha original");
 }
}
