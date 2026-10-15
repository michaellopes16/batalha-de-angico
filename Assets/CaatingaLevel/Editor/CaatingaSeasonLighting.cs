using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class CaatingaSeasonLighting {
 const string Marker="Assets/CaatingaLevel/Editor/SeasonsLightingRequested.txt";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Arm;EditorApplication.update+=Arm;}
 static void Arm(){if(!File.Exists(Marker)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlaying)return;EditorSceneManager.OpenScene(CaatingaSeasonChapter.Rain);foreach(var map in Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))if(map.GetComponent<TilemapRenderer>().enabled)map.color=new Color(.55f,.62f,.69f);EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());File.Delete(Marker);Debug.Log("RAIN_DIFFUSE_LIGHT_SAVED");}
}
