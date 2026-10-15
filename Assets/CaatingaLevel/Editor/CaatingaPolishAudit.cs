using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using Anjico.Caatinga;
public static class CaatingaPolishAudit {
 const string Marker="Assets/CaatingaLevel/Editor/PolishAuditRequested.txt";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Run;EditorApplication.update+=Run;}
 static IEnumerable<string> Tiles(Tilemap m){var n=new HashSet<string>();foreach(var p in m.cellBounds.allPositionsWithin)if(m.GetTile(p))n.Add(m.GetTile(p).name);return n;} static void Run(){if(!File.Exists(Marker)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlaying)return;File.Delete(Marker);var lines=new List<string>();EditorSceneManager.SaveOpenScenes();foreach(var name in CaatingaCampaign.Scenes){EditorSceneManager.OpenScene("Assets/CaatingaLevel/Scenes/"+name+".unity");lines.Add("SCENE "+name);foreach(var p in Object.FindObjectsByType<CaatingaParallax>(FindObjectsInactive.Include,FindObjectsSortMode.None))lines.Add("BG "+p.name+" active="+p.gameObject.activeInHierarchy+" "+string.Join(" | ",p.GetComponentsInChildren<SpriteRenderer>(true).Select(s=>s.name+":"+(s.sprite?s.sprite.name:"NULL")+" enabled="+s.enabled+" mat="+(s.sharedMaterial?s.sharedMaterial.name:"NULL"))));foreach(var m in Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))if(m.GetComponent<TilemapRenderer>().enabled)lines.Add("MAP "+m.transform.parent.name+"/"+m.name+" grid="+m.layoutGrid.cellSize+" count="+m.GetUsedTilesCount()+" tiles="+string.Join(",",m.GetUsedTilesCount()>0?Tiles(m):new string[0]));foreach(var s in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))if(s.GetComponent<Collider2D>()||s.transform.parent&&s.transform.parent.GetComponent<PlatformEffector2D>())lines.Add("SOLID "+s.name+" parent="+(s.transform.parent?s.transform.parent.name:"")+" sprite="+(s.sprite?s.sprite.name:"")+" mode="+s.drawMode+" size="+s.size);}
 File.WriteAllLines("C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/work/PolishAudit.txt",lines);EditorSceneManager.OpenScene("Assets/CaatingaLevel/Scenes/Caatinga_TrilhaDoAnjico.unity");Debug.Log("POLISH_AUDIT_COMPLETE");}
}

