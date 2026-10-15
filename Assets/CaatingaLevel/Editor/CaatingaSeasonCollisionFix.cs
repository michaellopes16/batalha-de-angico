using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class CaatingaSeasonCollisionFix {
 const string Marker="Assets/CaatingaLevel/Editor/SeasonsCollisionsRequested.txt";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Arm;EditorApplication.update+=Arm;}
 static void Arm(){if(!File.Exists(Marker)||EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.isUpdating)return;foreach(string scene in new[]{CaatingaSeasonChapter.Rain,CaatingaSeasonChapter.Green}){EditorSceneManager.OpenScene(scene);Physics2D.SyncTransforms();foreach(var map in Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None)){var effector=map.GetComponent<PlatformEffector2D>();var composite=map.GetComponent<CompositeCollider2D>();if(!effector||!composite)continue;var bounds=composite.bounds;Object.DestroyImmediate(map.GetComponent<TilemapCollider2D>());Object.DestroyImmediate(composite);var box=map.gameObject.AddComponent<BoxCollider2D>();box.size=new Vector2(bounds.size.x,.28f);box.offset=map.transform.InverseTransformPoint(new Vector3(bounds.center.x,bounds.max.y-.14f,0));box.usedByEffector=true;
   var visible=GameObject.Find(map.transform.parent.name.Replace("Colisão","Terreno"));if(visible){var v=visible.GetComponentInChildren<Tilemap>();var rule=AssetDatabase.LoadAssetAtPath<RuleTile>("Assets/CaatingaLevel/Generated/Caatinga_Fina_RuleTile.asset");foreach(var pos in v.cellBounds.allPositionsWithin)if(v.GetTile(pos))v.SetTile(pos,rule);}
   if(scene==CaatingaSeasonChapter.Green){var parts=map.transform.parent.name.Split(' ');var grass=GameObject.Find("Gramado • camada visual "+parts[3]);if(grass){var rule=ThinGrass();var v=grass.GetComponentInChildren<Tilemap>();foreach(var pos in v.cellBounds.allPositionsWithin)if(v.GetTile(pos))v.SetTile(pos,rule);}}
  }
  EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());}File.Delete(Marker);EditorSceneManager.OpenScene(CaatingaSeasonChapter.Rain);Debug.Log("SEASONS_THIN_PLATFORMS_SAVED");}
 static RuleTile ThinGrass(){const string root="Assets/CaatingaLevel/Generated/";var r=AssetDatabase.LoadAssetAtPath<RuleTile>(root+"VerdeFino_RuleTile.asset");if(r)return r;var source=AssetDatabase.LoadAssetAtPath<Sprite>(root+"SoloVerde.asset");var rect=source.rect;float height=Mathf.Min(rect.height,rect.width*.15f);rect=new Rect(rect.x,rect.yMax-height,rect.width,height);var sprite=Sprite.Create(source.texture,rect,new Vector2(.5f,1),source.pixelsPerUnit,0,SpriteMeshType.FullRect);AssetDatabase.CreateAsset(sprite,root+"SoloVerdeFino.asset");r=ScriptableObject.CreateInstance<RuleTile>();r.m_DefaultSprite=sprite;r.m_DefaultColliderType=Tile.ColliderType.None;AssetDatabase.CreateAsset(r,root+"VerdeFino_RuleTile.asset");return r;}
}
