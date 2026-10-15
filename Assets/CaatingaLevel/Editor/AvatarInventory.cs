using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;
public static class AvatarInventory {
const string M="Assets/CaatingaLevel/Editor/AvatarInventoryRequested.txt";
[InitializeOnLoadMethod]static void Init(){EditorApplication.update+=Run;}
static void Run(){if(!File.Exists(M)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlaying)return;File.Delete(M);var lines=new System.Collections.Generic.List<string>();foreach(var path in new[]{"Assets/CajuUnity6/Generated/Caju.controller","Assets/CaatingaLevel/Generated/JumentoMontaria.controller"}){var a=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(path);lines.Add(path);foreach(var c in a.animationClips){var b=AnimationUtility.GetObjectReferenceCurveBindings(c).FirstOrDefault(x=>x.type==typeof(SpriteRenderer));var k=AnimationUtility.GetObjectReferenceCurve(c,b);lines.Add(c.name+"|"+AssetDatabase.GetAssetPath(c)+"|"+c.length+"|"+k.Length+"|"+b.path+"|"+((Sprite)k[0].value).pixelsPerUnit+"|"+((Sprite)k[0].value).bounds);}}File.WriteAllLines("C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/work/AvatarInventory.txt",lines);}
}
