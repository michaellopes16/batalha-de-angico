using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using Anjico.Caatinga;
public static class CaatingaSceneAudit
{
 [InitializeOnLoadMethod]static void Load(){if(File.Exists("Assets/CaatingaLevel/Editor/AuditRequested.txt"))EditorApplication.delayCall+=Run;}
 [MenuItem("Tools/Caatinga/Auditar colisões atuais")]
 public static void Run()
 {
  if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Run;return;}
  var lines=new List<string>();Physics2D.SyncTransforms();
  foreach(var c in Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
  {
   if(!c.enabled||c.isTrigger)continue;
   var sr=c.GetComponent<SpriteRenderer>();var map=c.GetComponent<Tilemap>();
   lines.Add(c.name+" parent="+(c.transform.parent?c.transform.parent.name:"root")+" type="+c.GetType().Name+" bounds="+c.bounds+" effector="+c.GetComponent<PlatformEffector2D>()+" sprite="+(sr?sr.bounds.ToString():"none")+" tilemap="+(map?map.cellBounds.ToString():"none"));
  }
  foreach(var s in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))if(s.name.Contains("Casa")||s.name.Contains("Capela")||s.name.Contains("Painel"))lines.Add("VISUAL "+s.name+" bounds="+s.bounds+" pos="+s.transform.position);
  File.WriteAllLines("Assets/CaatingaLevel/Generated/CollisionAudit.txt",lines);File.Delete("Assets/CaatingaLevel/Editor/AuditRequested.txt");Debug.Log("CAATINGA_COLLISION_AUDIT_DONE");
 }
}
