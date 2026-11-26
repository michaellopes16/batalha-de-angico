using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
[InitializeOnLoad]public static class SpriteAssetAudit {
 static SpriteAssetAudit(){EditorApplication.update+=()=>{const string marker="Assets/AngicoShared/AuditSprites.txt";if(!File.Exists(marker)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;File.Delete(marker);string report="";int total=0,bad=0;foreach(var guid in AssetDatabase.FindAssets("t:Sprite",new[]{"Assets/SertaoPixel","Assets/CaatingaLevel"})){string path=AssetDatabase.GUIDToAssetPath(guid);foreach(var sprite in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()){total++;var uv=sprite.uv;bool valid=sprite.texture&&uv.Length>=3&&uv.Max(v=>v.x)-uv.Min(v=>v.x)>.00001f&&uv.Max(v=>v.y)-uv.Min(v=>v.y)>.00001f;if(!valid){bad++;report+="INVALID UV "+path+" "+sprite.name+"\n";}}}Directory.CreateDirectory("Documentation/Verification/Mariola");File.WriteAllText("Documentation/Verification/Mariola/SpriteAudit.txt","Sprites="+total+" invalid="+bad+"\n"+report);};}
}
