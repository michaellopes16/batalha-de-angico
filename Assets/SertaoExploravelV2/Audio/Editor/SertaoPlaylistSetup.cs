using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace SertaoExploravelV2 {
[InitializeOnLoad] public static class SertaoPlaylistSetup {
 const string Audio="Assets/SertaoExploravelV2/Audio/", ScenePath="Assets/Angico/Scenes/3D/TrilhasDoSertao.unity", Marker=Audio+"Editor/PlaylistRequested.txt";
 static SertaoPlaylistSetup(){EditorApplication.update+=Poll;}
 static void Poll(){
  if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
  var clips=new[]{"trilha","trilha2","trilha3"}.Select(n=>AssetDatabase.LoadAssetAtPath<AudioClip>(Audio+n+".mp3")).ToArray();
  if(clips.Any(c=>!c))return;
  var scene=SceneManager.GetSceneByPath(ScenePath);
  if(scene.isLoaded&&scene.isDirty)return;
  File.Delete(Marker);
  try{
   bool opened=!scene.isLoaded;if(opened)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
   try{
    var player=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<SertaoV2Explorer>(true)).Single();
    var source=player.GetComponent<AudioSource>();if(!source)throw new Exception("Fonte de música ausente");
    var playlist=player.GetComponent<SertaoMainPlaylist>()??player.gameObject.AddComponent<SertaoMainPlaylist>();
    playlist.tracks=clips;source.clip=clips[0];source.loop=false;source.playOnAwake=false;
    EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Cena não foi salva");
    File.WriteAllLines(Audio+"PlaylistReport.txt",new[]{"PASS: playlist vinculada apenas à cena Trilhas do Sertão."}.Concat(clips.Select(c=>c.name+" • "+c.length.ToString("F1")+" s")));
   }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
  }catch(Exception e){File.WriteAllText(Audio+"PlaylistReport.txt","FAIL "+e);Debug.LogException(e);}
 }
}
}
